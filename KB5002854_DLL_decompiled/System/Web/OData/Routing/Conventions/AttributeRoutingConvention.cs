using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Routing;
using System.Web.OData.Extensions;
using System.Web.OData.Properties;
using System.Web.OData.Routing.Template;
using Microsoft.OData;

namespace System.Web.OData.Routing.Conventions;

public class AttributeRoutingConvention : IODataRoutingConvention
{
	private static readonly DefaultODataPathHandler _defaultPathHandler = new DefaultODataPathHandler();

	private readonly string _routeName;

	private IDictionary<ODataPathTemplate, HttpActionDescriptor> _attributeMappings;

	public IODataPathTemplateHandler ODataPathTemplateHandler { get; private set; }

	internal IDictionary<ODataPathTemplate, HttpActionDescriptor> AttributeMappings
	{
		get
		{
			if (_attributeMappings == null)
			{
				throw Error.InvalidOperation(SRResources.Object_NotYetInitialized);
			}
			return _attributeMappings;
		}
	}

	public AttributeRoutingConvention(string routeName, HttpConfiguration configuration)
		: this(routeName, configuration, _defaultPathHandler)
	{
	}

	public AttributeRoutingConvention(string routeName, HttpConfiguration configuration, IODataPathTemplateHandler pathTemplateHandler)
		: this(routeName, pathTemplateHandler)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		if (pathTemplateHandler is IODataPathHandler { UrlKeyDelimiter: null } iODataPathHandler)
		{
			ODataUrlKeyDelimiter urlKeyDelimiter = configuration.GetUrlKeyDelimiter();
			iODataPathHandler.UrlKeyDelimiter = urlKeyDelimiter;
		}
		Action<HttpConfiguration> oldInitializer = configuration.Initializer;
		bool initialized = false;
		configuration.Initializer = delegate(HttpConfiguration config)
		{
			if (!initialized)
			{
				initialized = true;
				oldInitializer(config);
				IHttpControllerSelector httpControllerSelector = ServicesExtensions.GetHttpControllerSelector(config.Services);
				_attributeMappings = BuildAttributeMappings(httpControllerSelector.GetControllerMapping().Values);
			}
		};
	}

	public AttributeRoutingConvention(string routeName, IEnumerable<HttpControllerDescriptor> controllers)
		: this(routeName, controllers, _defaultPathHandler)
	{
	}

	public AttributeRoutingConvention(string routeName, IEnumerable<HttpControllerDescriptor> controllers, IODataPathTemplateHandler pathTemplateHandler)
		: this(routeName, pathTemplateHandler)
	{
		if (controllers == null)
		{
			throw Error.ArgumentNull("controllers");
		}
		_attributeMappings = BuildAttributeMappings(controllers);
	}

	private AttributeRoutingConvention(string routeName, IODataPathTemplateHandler pathTemplateHandler)
	{
		if (routeName == null)
		{
			throw Error.ArgumentNull("routeName");
		}
		if (pathTemplateHandler == null)
		{
			throw Error.ArgumentNull("pathTemplateHandler");
		}
		_routeName = routeName;
		ODataPathTemplateHandler = pathTemplateHandler;
	}

	public virtual bool ShouldMapController(HttpControllerDescriptor controller)
	{
		return true;
	}

	public string SelectController(ODataPath odataPath, HttpRequestMessage request)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<ODataPathTemplate, HttpActionDescriptor> attributeMapping in AttributeMappings)
		{
			ODataPathTemplate key = attributeMapping.Key;
			HttpActionDescriptor value = attributeMapping.Value;
			if (value.SupportedHttpMethods.Contains(request.Method) && key.TryMatch(odataPath, dictionary))
			{
				dictionary["action"] = value.ActionName;
				request.Properties["AttributeRouteData"] = dictionary;
				return value.ControllerDescriptor.ControllerName;
			}
		}
		return null;
	}

	public string SelectAction(ODataPath odataPath, HttpControllerContext controllerContext, ILookup<string, HttpActionDescriptor> actionMap)
	{
		IHttpRouteData routeData = HttpRequestMessageExtensions.GetRouteData(controllerContext.Request);
		IDictionary<string, object> routingConventionsStore = controllerContext.Request.ODataProperties().RoutingConventionsStore;
		if (controllerContext.Request.Properties.TryGetValue("AttributeRouteData", out var value) && value is IDictionary<string, object> dictionary)
		{
			foreach (KeyValuePair<string, object> item in dictionary)
			{
				if (item.Key.StartsWith("DF908045-6922-46A0-82F2-2F6E7F43D1B1_", StringComparison.Ordinal) && item.Value is ODataParameterValue)
				{
					routingConventionsStore.Add(item);
				}
				else
				{
					routeData.Values.Add(item);
				}
			}
			return dictionary["action"] as string;
		}
		return null;
	}

	private IDictionary<ODataPathTemplate, HttpActionDescriptor> BuildAttributeMappings(IEnumerable<HttpControllerDescriptor> controllers)
	{
		Dictionary<ODataPathTemplate, HttpActionDescriptor> dictionary = new Dictionary<ODataPathTemplate, HttpActionDescriptor>();
		foreach (HttpControllerDescriptor controller in controllers)
		{
			if (!IsODataController(controller) || !ShouldMapController(controller))
			{
				continue;
			}
			IHttpActionSelector actionSelector = ServicesExtensions.GetActionSelector(controller.Configuration.Services);
			ILookup<string, HttpActionDescriptor> actionMapping = actionSelector.GetActionMapping(controller);
			HttpActionDescriptor[] array = actionMapping.SelectMany((IGrouping<string, HttpActionDescriptor> a) => a).ToArray();
			foreach (string oDataRoutePrefix in GetODataRoutePrefixes(controller))
			{
				HttpActionDescriptor[] array2 = array;
				foreach (HttpActionDescriptor val in array2)
				{
					IEnumerable<ODataPathTemplate> oDataPathTemplates = GetODataPathTemplates(oDataRoutePrefix, val);
					foreach (ODataPathTemplate item in oDataPathTemplates)
					{
						dictionary.Add(item, val);
					}
				}
			}
		}
		return dictionary;
	}

	private static bool IsODataController(HttpControllerDescriptor controller)
	{
		return typeof(ODataController).IsAssignableFrom(controller.ControllerType);
	}

	private static IEnumerable<string> GetODataRoutePrefixes(HttpControllerDescriptor controllerDescriptor)
	{
		Collection<ODataRoutePrefixAttribute> prefixAttributes = controllerDescriptor.GetCustomAttributes<ODataRoutePrefixAttribute>(false);
		if (prefixAttributes.Count == 0)
		{
			yield return null;
			yield break;
		}
		foreach (ODataRoutePrefixAttribute prefixAttribute in prefixAttributes)
		{
			string prefix = prefixAttribute.Prefix;
			if (prefix != null && prefix.StartsWith("/", StringComparison.Ordinal))
			{
				throw Error.InvalidOperation(SRResources.RoutePrefixStartsWithSlash, prefix, controllerDescriptor.ControllerType.FullName);
			}
			if (prefix != null && prefix.EndsWith("/", StringComparison.Ordinal))
			{
				prefix = prefix.TrimEnd('/');
			}
			yield return prefix;
		}
	}

	private IEnumerable<ODataPathTemplate> GetODataPathTemplates(string prefix, HttpActionDescriptor action)
	{
		IEnumerable<ODataRouteAttribute> customAttributes = action.GetCustomAttributes<ODataRouteAttribute>(false);
		return from route in customAttributes
			select GetODataPathTemplate(prefix, route.PathTemplate, action) into template
			where template != null
			select template;
	}

	private ODataPathTemplate GetODataPathTemplate(string prefix, string pathTemplate, HttpActionDescriptor action)
	{
		//IL_007d: Expected O, but got Unknown
		if (prefix != null && !pathTemplate.StartsWith("/", StringComparison.Ordinal))
		{
			pathTemplate = (string.IsNullOrEmpty(pathTemplate) ? prefix : ((!pathTemplate.StartsWith("(", StringComparison.Ordinal)) ? (prefix + "/" + pathTemplate) : (prefix + pathTemplate)));
		}
		if (pathTemplate.StartsWith("/", StringComparison.Ordinal))
		{
			pathTemplate = pathTemplate.Substring(1);
		}
		try
		{
			return ODataPathTemplateHandler.ParseTemplate(pathTemplate, action.Configuration.GetODataRootContainer(_routeName));
		}
		catch (ODataException ex)
		{
			ODataException ex2 = ex;
			throw Error.InvalidOperation(SRResources.InvalidODataRouteOnAction, pathTemplate, action.ActionName, action.ControllerDescriptor.ControllerName, ((Exception)(object)ex2).Message);
		}
	}
}
