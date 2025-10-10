
namespace SoundBoard.Repository;

public class PlaylistItemRepository : Repository<PlaylistItem>, IPlaylistItemRepository
{
    public PlaylistItemRepository(DataContext context) : base(context)
    {
    }
}
