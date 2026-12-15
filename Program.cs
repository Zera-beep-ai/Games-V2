using Dapper;
using Microsoft.Data.Sqlite;

const string connectionString = "Data Source=games.db";

using var connection = new SqliteConnection(connectionString);
await connection.OpenAsync();

string initSql = await File.ReadAllTextAsync("games_init.sql");

await connection.ExecuteAsync(initSql);
var count1 = await connection.ExecuteScalarAsync<int>("SELECT count(*) FROM table_games;");

await connection.ExecuteAsync(initSql);
var count2 = await connection.ExecuteScalarAsync<int>("SELECT count(*) FROM table_games;");

Console.WriteLine($"Проверка инициализации: 1-й запуск = {count1} записей, 2-й запуск = {count2} записей.\n");

IGameRepository repo = new GameRepository(connection);

while (true)
{
    Console.WriteLine("=== СПРАВОЧНИК ИГР ===");
    Console.WriteLine("1. Показать все игры");
    Console.WriteLine("2. Найти игру по ID");
    Console.WriteLine("3. Добавить игру");
    Console.WriteLine("4. Редактировать игру");
    Console.WriteLine("5. Удалить игру");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    var choice = Console.ReadLine();
    Console.WriteLine();

    switch (choice)
    {
        case "1":
            var games = await repo.GetAllAsync();
            foreach (var g in games)
            {
                Console.WriteLine($"[{g.Id}] {g.Title} | {g.Genre} | {g.ReleaseYear} | {g.Developer}");
            }
            break;

        case "2":
            Console.Write("Введите ID игры: ");
            if (int.TryParse(Console.ReadLine(), out int searchId))
            {
                var found = await repo.GetByIdAsync(searchId);
                Console.WriteLine(found != null
                    ? $"Найдено: [{found.Id}] {found.Title} ({found.Genre}, {found.ReleaseYear}, {found.Developer})"
                    : "Игра не найдена.");
            }
            break;

        case "3":
            try
            {
                Console.Write("Название: ");
                string title = Console.ReadLine() ?? "";
                Console.Write("Жанр: ");
                string genre = Console.ReadLine() ?? "";
                Console.Write("Год выхода: ");
                int year = int.Parse(Console.ReadLine() ?? "2024");
                Console.Write("Разработчик: ");
                string dev = Console.ReadLine() ?? "";

                int newId = await repo.CreateAsync(new Game
                {
                    Title = title,
                    Genre = genre,
                    ReleaseYear = year,
                    Developer = dev
                });
                Console.WriteLine($"Игра добавлена с ID = {newId}");
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                Console.WriteLine("Ошибка: игра с таким названием уже существует (ограничение UNIQUE).");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }
            break;

        case "4":
            Console.Write("Введите ID игры для редактирования: ");
            if (int.TryParse(Console.ReadLine(), out int editId))
            {
                var existing = await repo.GetByIdAsync(editId);
                if (existing == null)
                {
                    Console.WriteLine("Игра не найдена.");
                    break;
                }

                Console.Write($"Новое название ({existing.Title}): ");
                var newTitle = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newTitle)) existing.Title = newTitle;

                Console.Write($"Новый жанр ({existing.Genre}): ");
                var newGenre = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newGenre)) existing.Genre = newGenre;

                Console.Write($"Новый год ({existing.ReleaseYear}): ");
                if (int.TryParse(Console.ReadLine(), out int newYear)) existing.ReleaseYear = newYear;

                Console.Write($"Новый разработчик ({existing.Developer}): ");
                var newDev = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(newDev)) existing.Developer = newDev;

                bool updated = await repo.UpdateAsync(existing);
                Console.WriteLine(updated ? "Данные обновлены." : "Не удалось обновить.");
            }
            break;

        case "5":
            Console.Write("Введите ID игры для удаления (ID 1 привязан к пользователю для теста): ");
            if (int.TryParse(Console.ReadLine(), out int delId))
            {
                try
                {
                    bool deleted = await repo.DeleteAsync(delId);
                    Console.WriteLine(deleted ? "Игра удалена." : "Игра с таким ID не найдена.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Отказ: {ex.Message}");
                }
            }
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неизвестная команда.");
            break;
    }

    Console.WriteLine();
}
