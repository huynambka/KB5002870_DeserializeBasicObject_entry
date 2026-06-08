namespace System.Web.Http.Routing;

public interface IHttpRouteInfoProvider
{
	string Name { get; }

	string Template { get; }

	int Order { get; }
}
