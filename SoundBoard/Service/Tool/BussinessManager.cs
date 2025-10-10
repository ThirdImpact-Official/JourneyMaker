using Azure;
using SoundBoard.BussinessObject.DataType;
using System.Net.Sockets;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SoundBoard.Service.Tool
{
    public static class BussinessManager 
    {
     
        private static ErrorType GetErrorType(Exception ex)
        {
            return ex switch
            {
                ArgumentOutOfRangeException => ErrorType.OutOfBound,
                SocketException => ErrorType.Forbbiden,
                IOException => ErrorType.UnAuthorised,
                NullReferenceException => ErrorType.Null,
                ArgumentNullException => ErrorType.ArgumentBad,
                ArgumentException => ErrorType.Bad,
                _ => ErrorType.Bad
            };
        }

        /// <summary>
        ///  can Generate of a Service Reponse inside the business Service
        ///  if
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static ServiceResponse<TEntity> Success<TEntity>(TEntity entity)
            where TEntity : TGetDto
        {
           
            return new ServiceResponse<TEntity>
            {
                Success = true,
                Data = entity,
                Message = "Success operation ",
                Error = ErrorType.Good,
            };
          
        }
        /// <summary>
        /// generate
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="entities"></param>
        /// <returns></returns>
        public static ServiceResponseList<TEntity> SuccessList<TEntity>(List<TEntity> entities) 
            where TEntity : TGetDto
        {
            return new ServiceResponseList<TEntity>
            {
                Success = true,
                Data = entities,
                Message = "Success operation ",
                ErrorType = ErrorType.Good,
            };
         
        }
      
        public static ServiceResponse<TEntity> Failure<TEntity>(Exception ex, string message = null)
            where TEntity : TGetDto
        {
            return  new ServiceResponse<TEntity>
            {
                Success = false,
                Data = null,
                Message = "UnSuccess operation ",
                Error = GetErrorType(ex),
            };
          
        }
        public static ServiceResponse<TEntity> Failure<TEntity>(ErrorType errorType, string message = null)
           where TEntity : TGetDto
        {
           return new ServiceResponse<TEntity>
            {
                Success = false,
                Data = null,
                Error = errorType,
                Message = message
            };
          
        }
        public static ServiceResponseList<TEntity> FailureList<TEntity>(ErrorType errorType, string message = null)
           where TEntity : TGetDto
        {
            return new ServiceResponseList<TEntity>
            {
                Success = false,
                Data = null,
                ErrorType = errorType,
                Message = message
            };
           
        }
        public static ServiceResponseList<TEntity> FailureList<TEntity>(Exception ex, string message = null)
          where TEntity : TGetDto
        {
            return new ServiceResponseList<TEntity>
            {
                Success = false,
                Data = null,
                ErrorType = GetErrorType(ex),
                Message = message
            };
          
        }
        public static PaginationResponse<TEntity> FailurePage<TEntity>(int page=0, string message = null)
            where TEntity : TGetDto
        {
            
            return  new PaginationResponse<TEntity>
            {
                Success = false,
                Data = null,
                Message = "UnSuccess operation ",
                ErrorType = ErrorType.Good,
                         
            };
          ;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="ex"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static PaginationResponse<TEntity> FailurePage<TEntity>(Exception ex, string message = null)
          where TEntity : TGetDto
        {

            return new PaginationResponse<TEntity>
            {
                Success = false,
                Data = null,
                Message = "UnSuccess operation ",
                ErrorType = GetErrorType(ex),

            };
           
        }


    }
}
