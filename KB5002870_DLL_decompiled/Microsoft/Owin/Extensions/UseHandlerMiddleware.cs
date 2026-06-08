using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Extensions;

public class UseHandlerMiddleware
{
	private readonly Func<IDictionary<string, object>, Task> _next;

	private readonly Func<IOwinContext, Task> _handler;

	public UseHandlerMiddleware(Func<IDictionary<string, object>, Task> next, Func<IOwinContext, Task> handler)
	{
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		_next = next;
		_handler = handler;
	}

	public UseHandlerMiddleware(Func<IDictionary<string, object>, Task> next, Func<IOwinContext, Func<Task>, Task> handler)
	{
		UseHandlerMiddleware useHandlerMiddleware = this;
		if (handler == null)
		{
			throw new ArgumentNullException("handler");
		}
		_next = next;
		_handler = (IOwinContext context) => handler(context, () => useHandlerMiddleware._next(context.Environment));
	}

	public Task Invoke(IDictionary<string, object> environment)
	{
		IOwinContext arg = new OwinContext(environment);
		return _handler(arg);
	}
}
