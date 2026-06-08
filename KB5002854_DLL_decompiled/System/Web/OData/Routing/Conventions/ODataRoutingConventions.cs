using System.Collections.Generic;
using System.Web.Http;

namespace System.Web.OData.Routing.Conventions;

public static class ODataRoutingConventions
{
	public static IList<IODataRoutingConvention> CreateDefaultWithAttributeRouting(string routeName, HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (routeName == null)
		{
			throw Error.ArgumentNull("routeName");
		}
		IList<IODataRoutingConvention> list = CreateDefault();
		AttributeRoutingConvention item = new AttributeRoutingConvention(routeName, configuration);
		list.Insert(0, item);
		return list;
	}

	public static IList<IODataRoutingConvention> CreateDefault()
	{
		List<IODataRoutingConvention> list = new List<IODataRoutingConvention>();
		list.Add(new MetadataRoutingConvention());
		list.Add(new EntitySetRoutingConvention());
		list.Add(new SingletonRoutingConvention());
		list.Add(new EntityRoutingConvention());
		list.Add(new NavigationRoutingConvention());
		list.Add(new PropertyRoutingConvention());
		list.Add(new DynamicPropertyRoutingConvention());
		list.Add(new RefRoutingConvention());
		list.Add(new ActionRoutingConvention());
		list.Add(new FunctionRoutingConvention());
		list.Add(new UnmappedRequestRoutingConvention());
		return list;
	}
}
