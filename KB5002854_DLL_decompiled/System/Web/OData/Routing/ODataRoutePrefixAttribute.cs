using System.Web.Http;

namespace System.Web.OData.Routing;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ODataRoutePrefixAttribute : Attribute
{
	public string Prefix { get; private set; }

	public ODataRoutePrefixAttribute(string prefix)
	{
		if (string.IsNullOrEmpty(prefix))
		{
			throw Error.ArgumentNullOrEmpty("prefix");
		}
		Prefix = prefix;
	}
}
