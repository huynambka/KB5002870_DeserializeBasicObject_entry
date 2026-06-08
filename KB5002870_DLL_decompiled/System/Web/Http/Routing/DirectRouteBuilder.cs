using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Routing;

internal class DirectRouteBuilder : IDirectRouteBuilder
{
	private readonly HttpActionDescriptor[] _actions;

	private readonly bool _targetIsAction;

	private string _template;

	public string Name { get; set; }

	public string Template
	{
		get
		{
			return _template;
		}
		set
		{
			ParsedRoute = null;
			_template = value;
		}
	}

	public IDictionary<string, object> Defaults { get; set; }

	public IDictionary<string, object> Constraints { get; set; }

	public IDictionary<string, object> DataTokens { get; set; }

	internal HttpParsedRoute ParsedRoute { get; set; }

	public int Order { get; set; }

	public decimal Precedence { get; set; }

	public IReadOnlyCollection<HttpActionDescriptor> Actions => (IReadOnlyCollection<HttpActionDescriptor>)(object)_actions;

	public bool TargetIsAction => _targetIsAction;

	public DirectRouteBuilder(IReadOnlyCollection<HttpActionDescriptor> actions, bool targetIsAction)
	{
		if (actions == null)
		{
			throw new ArgumentNullException("actions");
		}
		_actions = actions.ToArray();
		_targetIsAction = targetIsAction;
	}

	public virtual RouteEntry Build()
	{
		if (ParsedRoute == null)
		{
			ParsedRoute = RouteParser.Parse(Template);
		}
		ValidateParameters(ParsedRoute);
		HttpRouteValueDictionary defaults = Copy(Defaults);
		HttpRouteValueDictionary httpRouteValueDictionary = Copy(Constraints);
		HttpRouteValueDictionary httpRouteValueDictionary2 = Copy(DataTokens) ?? new HttpRouteValueDictionary();
		httpRouteValueDictionary2["actions"] = _actions;
		if (!TargetIsAction)
		{
			httpRouteValueDictionary2["controller"] = _actions[0].ControllerDescriptor;
		}
		int order = Order;
		if (order != 0)
		{
			httpRouteValueDictionary2["order"] = order;
		}
		decimal precedence = Precedence;
		if (precedence != 0m)
		{
			httpRouteValueDictionary2["precedence"] = precedence;
		}
		if (httpRouteValueDictionary != null)
		{
			foreach (KeyValuePair<string, object> item in httpRouteValueDictionary)
			{
				HttpRoute.ValidateConstraint(Template, item.Key, item.Value);
			}
		}
		HttpMessageHandler handler = null;
		IHttpRoute route = new HttpRoute(Template, defaults, httpRouteValueDictionary, httpRouteValueDictionary2, handler, ParsedRoute);
		return new RouteEntry(Name, route);
	}

	internal virtual void ValidateParameters(HttpParsedRoute parsedRoute)
	{
		if (parsedRoute.PathSegments == null)
		{
			return;
		}
		foreach (PathContentSegment item in parsedRoute.PathSegments.OfType<PathContentSegment>())
		{
			if (item == null || item.Subsegments == null)
			{
				continue;
			}
			foreach (PathParameterSubsegment item2 in item.Subsegments.OfType<PathParameterSubsegment>())
			{
				if (item2 != null)
				{
					if (string.Equals(item2.ParameterName, "controller", StringComparison.OrdinalIgnoreCase))
					{
						throw Error.InvalidOperation(SRResources.DirectRoute_InvalidParameter_Controller);
					}
					if (TargetIsAction && string.Equals(item2.ParameterName, "action", StringComparison.OrdinalIgnoreCase))
					{
						throw Error.InvalidOperation(SRResources.DirectRoute_InvalidParameter_Action);
					}
				}
			}
		}
	}

	internal static void ValidateRouteEntry(RouteEntry entry)
	{
		IHttpRoute route = entry.Route;
		HttpActionDescriptor[] targetActionDescriptors = route.GetTargetActionDescriptors();
		if (targetActionDescriptors == null || targetActionDescriptors.Length == 0)
		{
			throw new InvalidOperationException(SRResources.DirectRoute_MissingActionDescriptors);
		}
		if (route.Handler != null)
		{
			throw new InvalidOperationException(SRResources.DirectRoute_HandlerNotSupported);
		}
	}

	private static HttpRouteValueDictionary Copy(IDictionary<string, object> routeDictionary)
	{
		if (routeDictionary == null)
		{
			return null;
		}
		return new HttpRouteValueDictionary(routeDictionary);
	}
}
