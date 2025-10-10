
namespace SoundBoard.Repository.Tag;

public class MusicTagRepository : Repository<MusicTag>, IMusicTagRepository
{
    public MusicTagRepository(DataContext context) : base(context)
    {
    }
}
