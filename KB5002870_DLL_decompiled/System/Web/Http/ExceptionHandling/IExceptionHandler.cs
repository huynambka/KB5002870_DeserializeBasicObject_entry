using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

public interface IExceptionHandler
{
	Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken);
}
