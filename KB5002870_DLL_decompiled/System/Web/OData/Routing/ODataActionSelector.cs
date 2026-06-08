using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Conventions;

namespace System.Web.OData.Routing;

public class ODataActionSelector : IHttpActionSelector
{
	private const string MessageDetailKey = "MessageDetail";

	private readonly IHttpActionSelector _innerSelector;

	public ODataActionSelector(IHttpActionSelector innerSelector)
	{
		if (innerSelector == null)
		{
			throw Error.ArgumentNull("innerSelector");
		}
		_innerSelector = innerSelector;
	}

	public ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor)
	{
		return _innerSelector.GetActionMapping(controllerDescriptor);
	}

	public HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		HttpRequestMessage request = controllerContext.Request;
		ODataPath path = request.ODataProperties().Path;
		IEnumerable<IODataRoutingConvention> routingConventions = request.GetRoutingConventions();
		IHttpRouteData routeData = controllerContext.RouteData;
		if (path == null || routingConventions == null || routeData.Values.ContainsKey(ODataRouteConstants.Action))
		{
			return _innerSelector.SelectAction(controllerContext);
		}
		ILookup<string, HttpActionDescriptor> actionMapping = _innerSelector.GetActionMapping(controllerContext.ControllerDescriptor);
		foreach (IODataRoutingConvention item in routingConventions)
		{
			string text = item.SelectAction(path, controllerContext, actionMapping);
			if (text != null)
			{
				routeData.Values[ODataRouteConstants.Action] = text;
				return _innerSelector.SelectAction(controllerContext);
			}
		}
		throw new HttpResponseException(CreateErrorResponse(request, HttpStatusCode.NotFound, Error.Format(SRResources.NoMatchingResource, controllerContext.Request.RequestUri), Error.Format(SRResources.NoRoutingHandlerToSelectAction, path.PathTemplate)));
	}

	private static HttpResponseMessage CreateErrorResponse(HttpRequestMessage request, HttpStatusCode statusCode, string message, string messageDetail)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		HttpError val = new HttpError(message);
		if (HttpRequestMessageExtensions.ShouldIncludeErrorDetail(request))
		{
			((Dictionary<string, object>)(object)val).Add("MessageDetail", (object)messageDetail);
		}
		return HttpRequestMessageExtensions.CreateErrorResponse(request, statusCode, val);
	}
}
