using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

bool demo = args.Contains("--demo");
var builder = WebApplication.CreateBuilder(demo ? Array.Empty<string>() : args);
if (demo) builder.Logging.ClearProviders();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.PropertyNamingPolicy = null);
var app = builder.Build();
var file = demo ? Path.GetTempFileName() : "users.db";
var store = new UserStore(file);

app.UseStatusCodePages(async context =>
{
    var response = context.HttpContext.Response;
    await response.WriteAsJsonAsync(new { Error = "Некорректный запрос" });
});

app.MapPost("/user", (UserInput input) => Save(null, input));
app.MapPut("/user/{id:long}", (long id, UserInput input) => Save(id, input));
app.MapGet("/user/{id:long}", (long id) =>
    store.Get(id) is PublicUser user ? Results.Ok(user) : Missing());
app.MapDelete("/user/{id:long}", (long id) =>
    store.Delete(id) ? Results.Ok(new { Deleted = id }) : Missing());

if (!demo)
{
    await app.RunAsync("http://127.0.0.1:5082");
    return;
}

try
{
    app.Urls.Add("http://127.0.0.1:0");
    await app.StartAsync();
    await ApiDemo.RunAsync(app.Urls.Single());
}
finally
{
    await app.StopAsync();
    await app.DisposeAsync();
    File.Delete(file);
}

static IResult Missing() =>
    Results.NotFound(new { Error = "Пользователь не найден" });

IResult Save(long? id, UserInput input)
{
    var login = input.Login?.Trim() ?? "";
    if (!Regex.IsMatch(login, @"^[A-Za-z0-9._-]{3,32}$"))
        return Results.BadRequest(new { Error = "Неверный логин" });
    if (input.PassHash is null || !ValidHash(input.PassHash))
        return Results.BadRequest(new { Error = "Неверный формат PassHash" });

    try
    {
        var key = store.Save(id, login, input.PassHash);
        if (key is null) return Missing();
        var user = new PublicUser(key.Value, login);
        return id is null
            ? Results.Created($"/user/{key}", user)
            : Results.Ok(user);
    }
    catch (SqliteException e) when (e.SqliteExtendedErrorCode == 2067)
    {
        return Results.Conflict(new { Error = "Логин занят" });
    }
}

static bool ValidHash(string value)
{
    if (value.Length > 120) return false;
    var parts = value.Split('$');
    return parts.Length == 4 && parts[0] == "pbkdf2-sha256"
        && parts[1] == "600000" && IsBase64(parts[2], 16)
        && IsBase64(parts[3], 32);
}

static bool IsBase64(string text, int length)
{
    var bytes = new byte[length];
    return Convert.TryFromBase64String(text, bytes, out int size)
        && size == length && Convert.ToBase64String(bytes) == text;
}
