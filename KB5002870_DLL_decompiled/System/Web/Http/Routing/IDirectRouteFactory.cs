namespace System.Web.Http.Routing;

public interface IDirectRouteFactory
{
	RouteEntry CreateRoute(DirectRouteFactoryContext context);
}
