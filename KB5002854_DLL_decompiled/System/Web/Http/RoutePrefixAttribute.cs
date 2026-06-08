using System.Web.Http.Routing;

namespace System.Web.Http;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
public class RoutePrefixAttribute : Attribute, IRoutePrefix
{
	public virtual string Prefix { get; private set; }

	protected RoutePrefixAttribute()
	{
	}

	public RoutePrefixAttribute(string prefix)
	{
		if (prefix == null)
		{
			throw Error.ArgumentNull("prefix");
		}
		Prefix = prefix;
	}
}
