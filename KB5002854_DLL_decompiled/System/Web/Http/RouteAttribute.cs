using System.Web.Http.Routing;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
public sealed class RouteAttribute : Attribute, IDirectRouteFactory, IHttpRouteInfoProvider
{
	public string Name { get; set; }

	public int Order { get; set; }

	public string Template { get; private set; }

	public RouteAttribute()
	{
		Template = string.Empty;
	}

	public RouteAttribute(string template)
	{
		if (template == null)
		{
			throw Error.ArgumentNull("template");
		}
		Template = template;
	}

	RouteEntry IDirectRouteFactory.CreateRoute(DirectRouteFactoryContext context)
	{
		IDirectRouteBuilder directRouteBuilder = context.CreateBuilder(Template);
		directRouteBuilder.Name = Name;
		directRouteBuilder.Order = Order;
		return directRouteBuilder.Build();
	}
}
