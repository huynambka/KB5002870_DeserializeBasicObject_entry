using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Infrastructure;

internal sealed class AppFuncTransition : OwinMiddleware
{
	private readonly Func<IDictionary<string, object>, Task> _next;

	public AppFuncTransition(Func<IDictionary<string, object>, Task> next)
		: base(null)
	{
		_next = next;
	}

	public override Task Invoke(IOwinContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return _next(context.Environment);
	}
}
