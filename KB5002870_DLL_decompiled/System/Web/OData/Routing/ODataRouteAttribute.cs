namespace System.Web.OData.Routing;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ODataRouteAttribute : Attribute
{
	public string PathTemplate { get; private set; }

	public ODataRouteAttribute()
		: this(null)
	{
	}

	public ODataRouteAttribute(string pathTemplate)
	{
		PathTemplate = pathTemplate ?? string.Empty;
	}
}
