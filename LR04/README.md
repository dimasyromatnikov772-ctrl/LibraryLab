# ЛР № 4. Оптимизация проекта и разработка модульных тестов

Работа продолжает модуль выдачи книг из [LibraryLab](../README.md). [Исходная копия до рефакторинга](https://github.com/dimasyromatnikov772-ctrl/LibraryLab/tree/d137b961dab5873aad1a91483b0b30bd5bcfa1cd/LR04) позволяет сравнить версии. В корне репозитория сохранён проект первой работы.

## Что изменилось

* [LoanService](Library.BLL/LoanService.cs) принимает [ILoanStore](Library.BLL/ILoanStore.cs) через конструктор. Если операции чтения или записи завершаются ошибкой базы, служба возвращает StorageError.
* [LibraryStore](Library.DAL/LibraryStore.cs) за один запрос различает отсутствующий, занятый и свободный экземпляр. Для каждой демонстрации используется собственная база SQLite в памяти.
* [Консольное приложение](Library.UI/Program.cs) создаёт зависимости, показывает результат и выполняет пять прежних примеров.
* [Отдельный проект тестов](Library.Tests) проверяет правила с помощью NUnit и NSubstitute, взаимодействие с SQLite и вывод сообщений.

## Запуск

Нужны .NET 10 SDK и доступ к NuGet для восстановления пакетов. Откройте решение в папке LR04 или выполните из неё следующие команды.

```sh
dotnet build LibraryLab.sln -c Release
dotnet run --project Library.UI -c Release --no-build
dotnet test Library.Tests -c Release --no-build --settings coverage.runsettings --collect:"XPlat Code Coverage"
```

Для исходного замера добавьте к последней команде параметр `--filter TestCategory=Baseline`. Он оставляет один тест успешной выдачи. Полный запуск включает этот тест. В обоих случаях Coverlet измеряет все три сборки приложения в папке LR04. Настройки находятся в [coverage.runsettings](coverage.runsettings).

## Результаты GitHub Actions

[Процесс LR04](../.github/workflows/lr04.yml) запускается при push и pull request, а также вручную. В [списке запусков](https://github.com/dimasyromatnikov772-ctrl/LibraryLab/actions/workflows/lr04.yml) выберите нужный запуск и откройте задание loan-tests. Падение теста или неполное итоговое покрытие строк либо ветвей завершает проверку с ошибкой. Для закрытого репозитория на GitHub Free автоматическая блокировка слияния через [защиту ветки](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches) недоступна.

Архив LR04-reports содержит исходный и итоговый отчёты в каталогах before и after. Откройте report/index.html для детализации по классам. В каждой папке также есть снимок coverage.png и протокол tests.trx.

## Сравнение SQL-запросов

Выполните `python3 tools/query_profile.py` из папки LR04. После прогрева скрипт попеременно выполняет два варианта проверки, по девять серий из 4000 обращений к Б-101 и Б-102. Время в миллисекундах, план запроса и замеры серий сохраняются в artifacts/profile.json. Сравнение относится к запросам SQLite и не измеряет время запуска .NET или работу пользователя.
