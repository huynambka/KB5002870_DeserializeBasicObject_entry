namespace System.Web.Http;

public sealed class RouteParameter
{
	public static readonly RouteParameter Optional = new RouteParameter();

	private RouteParameter()
	{
	}

	public override string ToString()
	{
		return string.Empty;
	}
}
