using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SoundBoard.BussinessObject.DataType;

namespace SoundBoard.Service.Tool
{
    public static class HttpManager
    {
        /// <summary>
        /// return a bad error For the controller in order to propluy handle the error
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Exception"></param>
        /// <returns></returns>
        public static Task<ActionResult<ServiceResponse<T>>> BadError<T>(Exception Exception)
            where T : class
        {
            try
            {
                ServiceResponse<T> response = new ServiceResponse<T>();
                response.Success = false;
                response.Message = Exception.Message;
                return Task.FromResult<ActionResult<ServiceResponse<T>>>(
                    new BadRequestObjectResult(response)
                );
            }
            catch (Exception)
            {
                return Task.FromResult<ActionResult<ServiceResponse<T>>>(
                    new BadRequestObjectResult(
                        new ServiceResponse<T> { Success = false, Message = "Bad request" }
                    )
                );
            }
        }

        /// <summary>
        /// return a bad error For the controller in order to propluy handle the error
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="Exception"></param>
        /// <returns></returns>
        public static Task<ActionResult<PaginationResponse<T>>> BadPageError<T>(Exception Exception)
            where T : class
        {
            try
            {
                PaginationResponse<T> response = new PaginationResponse<T>();
                response.Success = false;
                response.Message = Exception.Message;
                return Task.FromResult<ActionResult<PaginationResponse<T>>>(
                    new BadRequestObjectResult(response)
                );
            }
            catch (Exception)
            {
                return Task.FromResult<ActionResult<PaginationResponse<T>>>(
                    new BadRequestObjectResult(
                        new ServiceResponse<T> { Success = false, Message = "Bad request" }
                    )
                );
            }
        }

        /// <summary>
        /// Return a bad error for the controller in order to properly handle the error.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serviceResponse">The service response.</param>
        /// <returns>The action result.</returns>
        public static ActionResult<ServiceResponse<T>> HandleRequest<T>(
            ServiceResponse<T> serviceResponse
        ) where T : class
        {
            return serviceResponse.Error switch
            {
                ErrorType.Good => new OkObjectResult(serviceResponse),
                ErrorType.Bad => new BadRequestObjectResult(serviceResponse),
                ErrorType.Null => new NotFoundObjectResult(serviceResponse),
                ErrorType.Other => new BadRequestObjectResult(serviceResponse),
                _ => new BadRequestObjectResult(serviceResponse),
            };
        }

        /// <summary>
        /// Return a bad error for the controller in order to properly handle the error.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="serviceResponse">The service response.</param>
        /// <returns>The action result.</returns>
        public static ActionResult<PaginationResponse<T>> HandleRequest<T>(
            PaginationResponse<T> serviceResponse) 
            where T : class
        {
            return serviceResponse.ErrorType switch
            {
                ErrorType.Good => new OkObjectResult(serviceResponse),
                ErrorType.Bad => new BadRequestObjectResult(serviceResponse),
                ErrorType.Null => new NotFoundObjectResult(serviceResponse),
                ErrorType.Other => new BadRequestObjectResult(serviceResponse),
                _ => new BadRequestObjectResult(serviceResponse),
            };
        }
    }
}
