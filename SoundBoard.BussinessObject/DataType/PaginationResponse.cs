using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.DataType
{
    public class PaginationResponse<T> :ServiceResponseList<T>
        where T : class
    {
        public int Page { get; set; } = 0;
        public int Total { get; set; } = 0;
        public int PageSize { get; set; } = 0;

        public int Item { get; set; }
        
        public static PaginationResponse<T> Paginate(int page,int pageSize,List<T> data)
        {
            return new PaginationResponse<T> {
                Page = page,
                PageSize = pageSize,
                Data = data
            };
        }
    }
}
