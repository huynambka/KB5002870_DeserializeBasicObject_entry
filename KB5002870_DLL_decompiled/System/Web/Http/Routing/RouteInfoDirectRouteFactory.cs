namespace System.Web.Http.Routing;

internal class RouteInfoDirectRouteFactory : IDirectRouteFactory
{
	private readonly IHttpRouteInfoProvider _infoProvider;

	public RouteInfoDirectRouteFactory(IHttpRouteInfoProvider infoProvider)
	{
		if (infoProvider == null)
		{
			throw new ArgumentNullException("infoProvider");
		}
		_infoProvider = infoProvider;
	}

	public RouteEntry CreateRoute(DirectRouteFactoryContext context)
	{
		IDirectRouteBuilder directRouteBuilder = context.CreateBuilder(_infoProvider.Template);
		directRouteBuilder.Name = _infoProvider.Name;
		directRouteBuilder.Order = _infoProvider.Order;
		return directRouteBuilder.Build();
	}
}
