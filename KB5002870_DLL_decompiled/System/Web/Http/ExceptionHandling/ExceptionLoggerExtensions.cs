using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

public static class ExceptionLoggerExtensions
{
	public static Task LogAsync(this IExceptionLogger logger, ExceptionContext context, CancellationToken cancellationToken)
	{
		if (logger == null)
		{
			throw new ArgumentNullException("logger");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionLoggerContext context2 = new ExceptionLoggerContext(context);
		return logger.LogAsync(context2, cancellationToken);
	}
}
