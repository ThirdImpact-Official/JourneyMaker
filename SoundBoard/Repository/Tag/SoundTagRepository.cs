
namespace SoundBoard.Repository.Tag;

public class SoundTagRepository : Repository<SoundEffectTag>,ISoundTagRepository 
{
    public SoundTagRepository(DataContext context) : base(context)
    {
    }
}
