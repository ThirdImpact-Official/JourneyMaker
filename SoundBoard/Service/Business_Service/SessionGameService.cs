using SoundBoard.BussinessObject.Dto.SessionGame;

namespace SoundBoard.Service.Business_Service
{
    public class SessionGameService : 
        BusinessService<SessionGame, GetSessionGameDto, AddSessionGameDto, UpdateSessionGameDto>
        ,ISessionGameService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionGameService(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        protected override IRepository<SessionGame> GetRepository()
        {
            return _unitOfWork.GetRepository<SessionGame>();
        }
    }
}
