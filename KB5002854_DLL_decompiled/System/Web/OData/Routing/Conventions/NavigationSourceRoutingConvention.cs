using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Routing.Conventions;

public abstract class NavigationSourceRoutingConvention : IODataRoutingConvention
{
	public virtual string SelectController(ODataPath odataPath, HttpRequestMessage request)
	{
		if (odataPath == null)
		{
			throw Error.ArgumentNull("odataPath");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		ODataPathSegment obj = odataPath.Segments.FirstOrDefault();
		EntitySetSegment val = (EntitySetSegment)(object)((obj is EntitySetSegment) ? obj : null);
		if (val != null)
		{
			return ((IEdmNamedElement)val.EntitySet).Name;
		}
		ODataPathSegment obj2 = odataPath.Segments.FirstOrDefault();
		SingletonSegment val2 = (SingletonSegment)(object)((obj2 is SingletonSegment) ? obj2 : null);
		if (val2 != null)
		{
			return ((IEdmNamedElement)val2.Singleton).Name;
		}
		return null;
	}

	public abstract string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap);
}
