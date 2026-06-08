namespace System.Web.Http.Routing;

public class HttpVirtualPathData : IHttpVirtualPathData
{
	private string _virtualPath;

	public IHttpRoute Route { get; private set; }

	public string VirtualPath
	{
		get
		{
			return _virtualPath;
		}
		set
		{
			if (value == null)
			{
				throw Error.PropertyNull();
			}
			_virtualPath = value;
		}
	}

	public HttpVirtualPathData(IHttpRoute route, string virtualPath)
	{
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		if (virtualPath == null)
		{
			throw Error.ArgumentNull("virtualPath");
		}
		Route = route;
		VirtualPath = virtualPath;
	}
}
