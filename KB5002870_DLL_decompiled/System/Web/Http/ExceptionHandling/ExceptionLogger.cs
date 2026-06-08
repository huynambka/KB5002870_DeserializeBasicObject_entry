using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling;

public abstract class ExceptionLogger : IExceptionLogger
{
	internal const string LoggedByKey = "MS_LoggedBy";

	Task IExceptionLogger.LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		_ = context.ExceptionContext;
		if (!ShouldLog(context))
		{
			return TaskHelpers.Completed();
		}
		return LogAsync(context, cancellationToken);
	}

	public virtual Task LogAsync(ExceptionLoggerContext context, CancellationToken cancellationToken)
	{
		Log(context);
		return TaskHelpers.Completed();
	}

	public virtual void Log(ExceptionLoggerContext context)
	{
	}

	public virtual bool ShouldLog(ExceptionLoggerContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		ExceptionContext exceptionContext = context.ExceptionContext;
		IDictionary data = exceptionContext.Exception.Data;
		if (data == null || data.IsReadOnly)
		{
			return true;
		}
		ICollection<object> collection;
		if (data.Contains("MS_LoggedBy"))
		{
			object obj = data["MS_LoggedBy"];
			collection = obj as ICollection<object>;
			if (collection == null)
			{
				return true;
			}
			if (collection.Contains(this))
			{
				return false;
			}
		}
		else
		{
			collection = new List<object>();
			data.Add("MS_LoggedBy", collection);
		}
		collection.Add(this);
		return true;
	}
}
