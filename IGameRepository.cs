public interface IGameRepository
{
    Task<int> CreateAsync(Game game);
    Task<IEnumerable<Game>> GetAllAsync();
    Task<Game?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Game game);
    Task<bool> DeleteAsync(int id);
}
