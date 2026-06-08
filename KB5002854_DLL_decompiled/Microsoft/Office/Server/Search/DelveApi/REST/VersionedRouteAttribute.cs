using System.Collections.Generic;
using System.Web.Http.Routing;

namespace Microsoft.Office.Server.Search.DelveApi.REST;

public class VersionedRouteAttribute : RouteFactoryAttribute
{
	public string Version { get; private set; }

	public override IDictionary<string, object> Constraints
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("version", new VersionedRouteConstraint());
			return dictionary;
		}
	}

	public override IDictionary<string, object> Defaults
	{
		get
		{
			string value = "v" + 1;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("version", value);
			return dictionary;
		}
	}

	public VersionedRouteAttribute(string template)
		: base(template)
	{
	}
}
