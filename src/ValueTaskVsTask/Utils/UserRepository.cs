using System.Threading.Tasks;
using ValueTaskVsTask.Dependencies;

namespace ValueTaskVsTask.Utils;

public sealed class UserRepository
{
    public async Task<User> GetByIdAsync(int id)
    {
        // simula I/O
        await Task.Delay(1);
        return new User { Id = id, Name = "Enzo" };
    }
}