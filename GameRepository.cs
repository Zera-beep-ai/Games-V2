using System.Data;
using Dapper;

public class GameRepository : IGameRepository
{
    private readonly IDbConnection _db;

    public GameRepository(IDbConnection db)
    {
        _db = db;
    }

    public async Task<int> CreateAsync(Game game)
    {
        const string sql = """
            INSERT INTO table_games (title, genre, release_year, developer)
            VALUES (@Title, @Genre, @ReleaseYear, @Developer);
            SELECT last_insert_rowid();
            """;
        return await _db.ExecuteScalarAsync<int>(sql, game);
    }

    public async Task<IEnumerable<Game>> GetAllAsync()
    {
        const string sql = """
            SELECT id AS Id, title AS Title, genre AS Genre, 
                   release_year AS ReleaseYear, developer AS Developer
            FROM table_games
            ORDER BY id;
            """;
        return await _db.QueryAsync<Game>(sql);
    }

    public async Task<Game?> GetByIdAsync(int id)
    {
        const string sql = """
            SELECT id AS Id, title AS Title, genre AS Genre, 
                   release_year AS ReleaseYear, developer AS Developer
            FROM table_games
            WHERE id = @Id;
            """;
        return await _db.QuerySingleOrDefaultAsync<Game>(sql, new { Id = id });
    }

    public async Task<bool> UpdateAsync(Game game)
    {
        const string sql = """
            UPDATE table_games
            SET title = @Title,
                genre = @Genre,
                release_year = @ReleaseYear,
                developer = @Developer
            WHERE id = @Id;
            """;
        var rows = await _db.ExecuteAsync(sql, game);
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {

        var isLinked = await _db.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM user_games WHERE game_id = @Id;",
            new { Id = id }) > 0;

        if (isLinked)
        {
            throw new InvalidOperationException("Нельзя удалить игру: она уже привязана к пользователю.");
        }

        var rows = await _db.ExecuteAsync("DELETE FROM table_games WHERE id = @Id;", new { Id = id });
        return rows > 0;
    }
}
