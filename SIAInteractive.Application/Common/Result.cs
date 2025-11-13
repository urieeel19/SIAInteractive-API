using SIAInteractive.Application.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIAInteractive.Application.Common
{
    public class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Data { get; }
        public List<string> Errors { get; }
        public ResultErrorCode ErrorCode { get; }

        private Result(T data)
        {
            IsSuccess = true;
            Data = data;
            Errors = [];
            ErrorCode = ResultErrorCode.None;
        }

        private Result(List<string> errors, ResultErrorCode errorCode = ResultErrorCode.Unknown)
        {
            IsSuccess = false;
            Errors = errors;
            Data = default;
            ErrorCode = errorCode;
        }
        public static Result<T> Success(T data) => new(data);
        public static Result<T> Failure(string error, ResultErrorCode code = ResultErrorCode.Unknown)
            => new(new List<string> { error }, code);
        public static Result<T> Failure(List<string> errors, ResultErrorCode code = ResultErrorCode.Unknown)
            => new(errors, code);
    }
}
