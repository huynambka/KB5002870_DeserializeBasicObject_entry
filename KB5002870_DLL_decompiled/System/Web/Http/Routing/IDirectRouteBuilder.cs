using System.Collections.Generic;
using System.Web.Http.Controllers;

namespace System.Web.Http.Routing;

public interface IDirectRouteBuilder
{
	string Name { get; set; }

	string Template { get; set; }

	IDictionary<string, object> Defaults { get; set; }

	IDictionary<string, object> Constraints { get; set; }

	IDictionary<string, object> DataTokens { get; set; }

	int Order { get; set; }

	decimal Precedence { get; set; }

	IReadOnlyCollection<HttpActionDescriptor> Actions { get; }

	bool TargetIsAction { get; }

	RouteEntry Build();
}
