using Application.UseCase.Expense;
using Communication.Request;
using Communication.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseRegisterController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] RequestRegisterExpenseJson request)
        {
            try
            {
                var useCase = new ExpenseRegisterUseCase();
                var response = useCase.Execute(request);
                Console.WriteLine("iu");
                return Ok(response);
            }
            catch (ArgumentException ex)
            {
                var errorJson = new ResponseErrorJson<object>(400, ex.Message, new {});
                return BadRequest(errorJson);
            }
            catch
            {
               
                return StatusCode(500, "internal server error");
            }
           
        }
    }
}
