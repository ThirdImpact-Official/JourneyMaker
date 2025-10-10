using SoundBoard.BussinessObject.Dto.MusicLibrary;

namespace SoundBoard.Service.Business_Service
{
    public class MusicLibraryService : BusinessService<MusicLibrairies,
        GetMusicLibrariesDto,
        AddMusicLibrariesDto,
        UpdateMusicLibrariesDto>, IMusicLibraryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public MusicLibraryService(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        /// <summary>
        /// Get Repository 
        /// </summary>
        /// <returns></returns>
        protected override IRepository<MusicLibrairies> GetRepository()
        {
            return this._unitOfWork.GetRepository<MusicLibrairies>();
        }
    }
}
