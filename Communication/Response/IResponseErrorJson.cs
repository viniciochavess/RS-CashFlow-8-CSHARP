using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Communication.Response
{
     public interface IResponseErrorJson<T>
    {
        int StatusCode { get; set; }
        string? Error { get; set; }
        T? Body { get; set; }

    }
}
