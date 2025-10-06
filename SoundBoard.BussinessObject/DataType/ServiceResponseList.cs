using SoundBoard.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.BussinessObject.DataType
{
    public class ServiceResponseList<T> where T : class
    {
        public List<T>? Data { get; set; }
        public string Message { get; set; }= string.Empty;
        public bool Success { get; set; }

        public ErrorType Errortype { get; set; }=ErrorType.Good;
        
    }
}
