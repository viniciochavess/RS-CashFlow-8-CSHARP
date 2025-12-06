using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Communication.Response
{
    public class ResponseErrorJson<T> : IResponseErrorJson<T>
    {
        public int StatusCode { get; set; }
        public string? Error { get; set; }
        public T? Body { get; set; }

        public ResponseErrorJson(int StatusCode, string? Error, T? Body)
        {
            this.StatusCode = StatusCode;
            this.Error = Error;
            this.Body = Body;
        }
    }
}
