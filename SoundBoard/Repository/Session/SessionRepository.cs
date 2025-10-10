
namespace SoundBoard.Repository.Session;

/// <summary>
/// repository pour la gestion des sessions utilisateur
/// </summary>
public class SessionRepository : Repository<SessionGame>, ISessionRepository
{
    public SessionRepository(DataContext context) : base(context)
    {
    }
}
