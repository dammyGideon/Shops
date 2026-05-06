using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JompShop.Application.Common
{
    public class BaseResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
 

        public static BaseResponse<T> Success(T data, string message)
        {
           return new BaseResponse<T>
            {
                IsSuccess = true,
                Data = data,
                Message = message, 
                Errors = new List<string>()
           };
        }

        public static BaseResponse<T> Failure(List<string> errors, string message)
        {
            return new BaseResponse<T>
            {
                IsSuccess = false,
                Message = message,
                Errors = errors ?? new List<string>()
            };
        }
    }
}
