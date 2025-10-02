using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.UI.WPF.Exceptions
{
    public class HttpClientManagerException : Exception
    {
        public HttpClientManagerException() { }


        public HttpClientManagerException(string message) : base(message) { }

        public HttpClientManagerException(string message, Exception innerException):base(message, innerException) 
        {
            
        }
    }
}
