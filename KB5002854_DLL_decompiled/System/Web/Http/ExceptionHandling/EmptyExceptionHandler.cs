using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

internal class EmptyExceptionHandler : IExceptionHandler
{
	public Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
	{
		return TaskHelpers.Completed();
	}
}
