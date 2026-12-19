using System.Security.Cryptography;
using System.Text.Json;

public static class ApiDemo
{
    // Только для учебного клиента. Исходная строка не покидает клиент.
    private static string MakeHash()
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var secret = RandomNumberGenerator.GetBytes(32);
        var key = Rfc2898DeriveBytes.Pbkdf2(
            secret, salt, 600000, HashAlgorithmName.SHA256, 32);
        return "pbkdf2-sha256$600000$" + Convert.ToBase64String(salt)
            + "$" + Convert.ToBase64String(key);
    }

    public static async Task RunAsync(string address)
    {
        using var client = new HttpClient { BaseAddress = new Uri(address) };
        string hash = MakeHash();
        UserInput Input(string login) => new(login, hash);
        await Check("POST", "/user", 201, Input("reader"), "reader");
        await Check("GET", "/user/1", 200, null, "reader");
        await Check("POST", "/user", 409, Input("READER"));
        await Check("POST", "/user", 400, Input(" "));
        await Check("POST", "/user", 400, new("guest", "invalid"));
        await Check("POST", "/user", 201, Input("guest"), "guest");
        await Check("PUT", "/user/1", 409, Input("guest"));
        await Check("PUT", "/user/1", 200, new("reader2", MakeHash()), "reader2");
        await Check("GET", "/user/1", 200, null, "reader2");
        await Check("DELETE", "/user/1", 200);
        await Check("GET", "/user/1", 404);
        await Check("PUT", "/user/1", 404, Input("reader3"));
        await Check("DELETE", "/user/1", 404);

        async Task Check(string verb, string path, int code,
            UserInput? input = null, string? login = null)
        {
            using var request = new HttpRequestMessage(new HttpMethod(verb), path);
            if (input != null)
                request.Content = JsonContent.Create(input, options: new JsonSerializerOptions());
            using var response = await client.SendAsync(request);
            string text = await response.Content.ReadAsStringAsync();
            using var json = JsonDocument.Parse(text);
            var row = json.RootElement;
            int actual = (int)response.StatusCode;
            if (actual != code || row.TryGetProperty("PassHash", out _)
                || response.Content.Headers.ContentType?.MediaType != "application/json"
                || (login != null && row.GetProperty("Login").GetString() != login)
                || (code >= 400 && !row.TryGetProperty("Error", out _)))
                throw new Exception($"Неверный ответ на {verb} {path}, код {actual}");
            string details = code >= 400 ? row.GetProperty("Error").GetString()!
                : verb == "DELETE" ? $"Удалён {row.GetProperty("Deleted")}"
                : $"Id={row.GetProperty("Id")}, Login={login}";
            Console.WriteLine($"{verb} {path} → {actual}  {details}");
        }
    }
}
