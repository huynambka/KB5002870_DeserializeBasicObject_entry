using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Routing;

public interface IDirectRouteProvider
{
	IReadOnlyList<RouteEntry> GetDirectRoutes(HttpControllerDescriptor controllerDescriptor, IReadOnlyList<HttpActionDescriptor> actionDescriptors, IInlineConstraintResolver constraintResolver);
}
