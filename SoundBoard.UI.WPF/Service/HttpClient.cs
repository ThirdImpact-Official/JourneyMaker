using Newtonsoft.Json;

using SoundBoard.UI.WPF.Exceptions;
using SoundBoard.UI.WPF.Models;
using SoundBoard.UI.WPF.Service.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SoundBoard.UI.WPF.Service
{

    public class HttpClientManager<T> : IHttpClientManager<T> where T : class
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private string baseUrl = string.Empty;
        private string url = string.Empty;
        private MediaTypeWithQualityHeaderValue SetDefaultheaders;
        private T? _httpobjct;
        public HttpEnum HttpEnum { get; set; } = HttpEnum.Get;
        public async Task<T> Call()
        {
            try
            {
                if (string.IsNullOrEmpty(baseUrl))
                {

                    throw new HttpClientManagerException("the baseUrl has not been set up poperly inside your request ");
                }

                if (SetDefaultheaders != null)
                {
                    _httpClient.DefaultRequestHeaders.Accept.Add(SetDefaultheaders);
                }

                StringContent stringContent;
                HttpResponseMessage response;
                switch (HttpEnum)
                {
                    case HttpEnum.Get:
                        response = await _httpClient.GetAsync(baseUrl + url);
                        return await HandleMessage(response);

                    case HttpEnum.Post:
                        if (_httpobjct == null) { throw new HttpClientManagerException("the object you are trying to add to your request isn't declared "); }

                        stringContent = Serializing(_httpobjct);
                        response = await _httpClient.PostAsync(baseUrl + url, stringContent);
                        return await HandleMessage(response);
                    case HttpEnum.Put:
                        if (_httpobjct == null) { throw new HttpClientManagerException("the object you are trying to add to your request isn't declared "); }

                        stringContent = Serializing(_httpobjct);
                        response = await _httpClient.PutAsync(baseUrl + url, stringContent);
                        return await HandleMessage(response);
                    case HttpEnum.Delete:
                        if (string.IsNullOrEmpty(url)) { throw new HttpClientManagerException("the url is not set up properly "); }

                        response = await _httpClient.DeleteAsync(baseUrl + url);
                        return await HandleMessage(response);
                    default:
                        throw new NotImplementedException();
                }

            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<T> HandleMessage(HttpResponseMessage response)
        {
            try
            {
                if (response == null)
                {
                    throw new HttpClientManagerException($"an error occured during the operation, yout {typeof(HttpResponseMessage)} is empty");
                }


                if (!response.IsSuccessStatusCode)
                {
                    throw new HttpClientManagerException($"your  http called was not successfull response : {response} , statusCode : {response.StatusCode} ");
                }
                string content = await response.Content.ReadAsStringAsync();
                T? dataresponse = JsonConvert.DeserializeObject<T>(content);
                return dataresponse;



            }
            catch (Exception)
            {

                throw;
            }
        }

        public IHttpClientManager<T> Delete(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                this.url = url;
            }
            HttpEnum = HttpEnum.Delete;
            return this;
        }

        public IHttpClientManager<T> Get(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                this.url = url;
            }
            HttpEnum = HttpEnum.Get;
            return this;
        }

        public IHttpClientManager<T> Post(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                this.url = url;
            }
            HttpEnum = HttpEnum.Post;
            return this;
        }

        public IHttpClientManager<T> Put(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                this.url = url;
            }
            HttpEnum = HttpEnum.Put;
            return this;
        }

        public StringContent Serializing(T data)
        {
            if (data == null) { throw new ArgumentNullException("the data you trying to serialize is null"); }
            string SerializeProcess = JsonConvert.SerializeObject(data);
            StringContent datacontent = new StringContent(SerializeProcess, UnicodeEncoding.UTF8, "application/json");
            return datacontent;
        }
        public IHttpClientManager<T> SetDefautHeaders(MediaTypeWithQualityHeaderValue defautHeaders)
        {

            this.SetDefaultheaders = defautHeaders;
            return this;
        }

        public IHttpClientManager<T> SetUrl(string url)
        {
            if (string.IsNullOrEmpty(url)) { throw new ArgumentNullException("bad string passed as url"); }
            this.baseUrl = url;
            return this;
        }

        public IHttpClientManager<T> PostObject(T obj)
        {
            if (obj == null) { throw new ArgumentNullException("bad argument"); }
            this._httpobjct = obj;
            return this;
        }
        public IHttpClientManager<T> SetTimeOut(TimeSpan timeout)
        {
            _httpClient.Timeout = timeout;
            return this;
        }
    }

}
