using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

public interface IExceptionLogger
{
	Task LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken);
}
