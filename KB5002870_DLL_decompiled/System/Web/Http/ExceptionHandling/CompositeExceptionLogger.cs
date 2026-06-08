using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.ExceptionHandling;

internal class CompositeExceptionLogger : IExceptionLogger
{
	private readonly IExceptionLogger[] _loggers;

	public IEnumerable<IExceptionLogger> Loggers => _loggers;

	public CompositeExceptionLogger(params IExceptionLogger[] loggers)
		: this((IEnumerable<IExceptionLogger>)loggers)
	{
	}

	public CompositeExceptionLogger(IEnumerable<IExceptionLogger> loggers)
	{
		if (loggers == null)
		{
			throw new ArgumentNullException("loggers");
		}
		_loggers = loggers.ToArray();
	}

	public Task LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken)
	{
		List<Task> list = new List<Task>();
		IExceptionLogger[] loggers = _loggers;
		foreach (IExceptionLogger exceptionLogger in loggers)
		{
			if (exceptionLogger == null)
			{
				throw new InvalidOperationException(Error.Format(SRResources.TypeInstanceMustNotBeNull, typeof(IExceptionLogger).Name));
			}
			Task item = exceptionLogger.LogAsync(context, cancellationToken);
			list.Add(item);
		}
		return Task.WhenAll(list);
	}
}
