
using SoundBoard.Models;

namespace SoundBoard.Repository;

public class UserSettingsRepository : Repository<UserSettings>, IUserSettingsRepository
{
    public UserSettingsRepository(DataContext context) : base(context)
    {
    }
}
