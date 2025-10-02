using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.UI.WPF.Service.Interface
{
    public interface IHttpClientManager<T> where T : class
    {

        /// <summary>
        /// set the base url for the application
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        IHttpClientManager<T> SetUrl(string url);
        /// <summary>
        /// set headers to incluide inside de request
        /// </summary>
        /// <param name="defautHeaders"></param>
        /// <returns></returns>
        IHttpClientManager<T> SetDefautHeaders(MediaTypeWithQualityHeaderValue defautHeaders);
        /// <summary>
        /// add the object to the http request
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        IHttpClientManager<T> PostObject(T obj);
        /// <summary>
        /// allows you to spécify what king of request you want to perform
        /// </summary>
        /// <param name="url">Specific endpoint you want to reach</param>
        /// <returns></returns>
        IHttpClientManager<T> Get(string url);
        /// <summary>
        /// allows you to spécify what king of request you want to perform
        /// </summary>
        /// <param name="url">Specific endpoint you want to reach</param>
        /// <returns></returns>
        IHttpClientManager<T> Post(string url);
        /// <summary>
        /// allows you to spécify what king of request you want to perform
        /// </summary>
        /// <param name="url">Specific endpoint you want to reach</param>
        /// <returns></returns>
        IHttpClientManager<T> Put(string url);
        /// <summary>
        /// allows you to spécify what king of request you want to perform
        /// </summary>
        /// <param name="url">Specific endpoint you want to reach</param>
        /// <returns></returns>
        IHttpClientManager<T> Delete(string url);
        /// <summary>
        /// allow tou to perform the httpcall with the parameter you have set up
        /// </summary>
        /// <returns></returns>
        Task<T> Call();
        /// <summary>
        /// alows you to set a time out
        /// </summary>
        /// <param name="timeout"></param>
        /// <returns></returns>
        IHttpClientManager<T> SetTimeOut(TimeSpan timeout);
    }
}
