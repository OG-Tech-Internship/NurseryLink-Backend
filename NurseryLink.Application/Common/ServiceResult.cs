using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NurseryLink.Application.Common
{
    public class ServiceResult<T>
    {
        public bool Succeeded { get; private set; }
        public T? Data { get; private set; }
        public IReadOnlyList<string> Errors { get; private set; }= Array.Empty<string>();

        public static ServiceResult<T> Success(T data) => new()
        {
            Succeeded = true,
            Data = data
        };
        public static ServiceResult<T> Failure(params string[] errors) => new()
        {
            Succeeded = false,
            Errors = errors
        };

    }
}
