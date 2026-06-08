using System.Collections.Generic;

namespace System.Web.Http.Routing;

internal class RoutingContext
{
	private static readonly RoutingContext CachedInvalid = new RoutingContext
	{
		IsValid = false
	};

	public bool IsValid { get; private set; }

	public List<string> PathSegments { get; private set; }

	public static RoutingContext Invalid()
	{
		return CachedInvalid;
	}

	public static RoutingContext Valid(List<string> pathSegments)
	{
		RoutingContext routingContext = new RoutingContext();
		routingContext.PathSegments = pathSegments;
		routingContext.IsValid = true;
		return routingContext;
	}

	private RoutingContext()
	{
	}
}
