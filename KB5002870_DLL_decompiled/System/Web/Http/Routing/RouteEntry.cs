namespace System.Web.Http.Routing;

public class RouteEntry
{
	private readonly string _name;

	private readonly IHttpRoute _route;

	public string Name => _name;

	public IHttpRoute Route => _route;

	public RouteEntry(string name, IHttpRoute route)
	{
		if (route == null)
		{
			throw new ArgumentNullException("route");
		}
		_name = name;
		_route = route;
	}
}
