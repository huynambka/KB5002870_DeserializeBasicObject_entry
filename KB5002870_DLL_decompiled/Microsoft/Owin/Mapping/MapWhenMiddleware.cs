using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Mapping;

public class MapWhenMiddleware
{
	private readonly Func<IDictionary<string, object>, Task> _next;

	private readonly MapWhenOptions _options;

	public MapWhenMiddleware(Func<IDictionary<string, object>, Task> next, MapWhenOptions options)
	{
		if (next == null)
		{
			throw new ArgumentNullException("next");
		}
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		_next = next;
		_options = options;
	}

	public async Task Invoke(IDictionary<string, object> environment)
	{
		IOwinContext context = new OwinContext(environment);
		if (_options.Predicate != null)
		{
			if (_options.Predicate(context))
			{
				await _options.Branch(environment);
			}
			else
			{
				await _next(environment);
			}
		}
		else if (await _options.PredicateAsync(context))
		{
			await _options.Branch(environment);
		}
		else
		{
			await _next(environment);
		}
	}
}
