using Communication.Request.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Communication.Request
{
    public class RequestRegisterExpenseJson
    {
        public string? Title { get; set; }
        public decimal Amount { get; set; }
        public string? description { get; set; }
        public EnumPaymentType paymentType { get; set; }
        public DateTime date { get; set; }
    }
}
