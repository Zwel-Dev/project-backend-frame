using EpicWorld.Domain.Enums;
using EpicWorld.Domain.Extensions;

namespace EpicWorld.Domain.Models
{
  public class ServiceActionResult
  {
        public ReturnStatus Status { get; set; }
        public string StatusTerm { get; set; }
        public string Message { get; set; }
        public object? ResultObject { get; set; }

        public ServiceActionResult()
        {
        }

        public ServiceActionResult(ReturnStatus status, string message)
        {
            Status = status;
            StatusTerm = status.ToString();
            Message = string.IsNullOrEmpty(message) ? status.GetEnumDescription() : message;
            ResultObject = null;
        }

        public ServiceActionResult(ReturnStatus status)
        {
          Status = status;
          StatusTerm = status.ToString();
          Message = status.GetEnumDescription();
          ResultObject = null;
        }

        public ServiceActionResult(ReturnStatus status, string message, object? resultObject)
        {
          Status = status;
          StatusTerm = status.ToString();
          Message = string.IsNullOrEmpty(message) ? status.GetEnumDescription() : message;
          ResultObject = resultObject;
        }
    }
}
