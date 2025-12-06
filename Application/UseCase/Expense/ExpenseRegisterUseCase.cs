using Communication.Request;
using Communication.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.UseCase.Expense
{
    public class ExpenseRegisterUseCase
    {
        public ResponseCreateExpenseJson Execute(RequestRegisterExpenseJson request)
        {
            try 
            { 
                validated(request);
               
                var response = new ResponseCreateExpenseJson
                {
                   Title = request.Title
                };
                return response;

            }
           
            catch (ArgumentException ex)
           
            {
                throw new ArgumentException("Error registering expense: " + ex.Message);
            }

        }

        private void validated(RequestRegisterExpenseJson request) 
        
        {
           var title = string.IsNullOrEmpty(request.Title);
           var amount = request.Amount <= 0;
           var dateTimeIsCurrentValid = DateTime.Compare(request.date, DateTime.Now) <= 0;
           var typePaymentIsValid = Enum.IsDefined(typeof(Communication.Request.Enum.EnumPaymentType), request.paymentType);
            if (title)
                {
                throw new ArgumentException("Title is required");
                }
                if (amount)
                {
                    throw new ArgumentException("Amount must be greater than zero");
                }
                if (!dateTimeIsCurrentValid)
                {
                    throw new ArgumentException("Date cannot be in the future");
                }
                if (!typePaymentIsValid)
                {
                    throw new ArgumentException("Payment type is invalid");
                }

        }
    }
    
}
