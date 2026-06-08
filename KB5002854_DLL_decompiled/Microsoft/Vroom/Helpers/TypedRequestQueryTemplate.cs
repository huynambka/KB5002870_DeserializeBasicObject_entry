using System;

namespace Microsoft.Vroom.Helpers;

public class TypedRequestQueryTemplate<T> : IRequestQueryTemplate where T : struct
{
	private readonly Func<T, string> formatQuery;

	public string QueryName { get; private set; }

	public string QueryTemplate { get; private set; }

	public TypedRequestQueryTemplate(string queryName, Func<T, string> formatQuery)
	{
		QueryName = queryName;
		this.formatQuery = formatQuery;
		QueryTemplate = formatQuery(default(T));
	}

	public string FormatQuery(T args)
	{
		return formatQuery(args);
	}
}
