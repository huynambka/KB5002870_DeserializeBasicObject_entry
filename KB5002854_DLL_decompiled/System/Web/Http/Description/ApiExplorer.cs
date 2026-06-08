using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Internal;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Routing;
using System.Web.Http.Services;

namespace System.Web.Http.Description;

public class ApiExplorer : IApiExplorer
{
	private sealed class ApiDescriptionComparer : IEqualityComparer<ApiDescription>
	{
		public bool Equals(ApiDescription x, ApiDescription y)
		{
			return string.Equals(x.ID, y.ID, StringComparison.OrdinalIgnoreCase);
		}

		public int GetHashCode(ApiDescription obj)
		{
			return obj.ID.ToUpperInvariant().GetHashCode();
		}
	}

	private Lazy<Collection<ApiDescription>> _apiDescriptions;

	private readonly HttpConfiguration _config;

	private static readonly Regex _actionVariableRegex = new Regex(string.Format(CultureInfo.CurrentCulture, "{{{0}}}", new object[1] { "action" }), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private static readonly Regex _controllerVariableRegex = new Regex(string.Format(CultureInfo.CurrentCulture, "{{{0}}}", new object[1] { "controller" }), RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	public Collection<ApiDescription> ApiDescriptions => _apiDescriptions.Value;

	public IDocumentationProvider DocumentationProvider { get; set; }

	public ApiExplorer(HttpConfiguration configuration)
	{
		_config = configuration;
		_apiDescriptions = new Lazy<Collection<ApiDescription>>(InitializeApiDescriptions);
	}

	public virtual bool ShouldExploreController(string controllerVariableValue, HttpControllerDescriptor controllerDescriptor, IHttpRoute route)
	{
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		ApiExplorerSettingsAttribute apiExplorerSettingsAttribute = controllerDescriptor.GetCustomAttributes<ApiExplorerSettingsAttribute>().FirstOrDefault();
		if (apiExplorerSettingsAttribute == null || !apiExplorerSettingsAttribute.IgnoreApi)
		{
			return MatchRegexConstraint(route, "controller", controllerVariableValue);
		}
		return false;
	}

	public virtual bool ShouldExploreAction(string actionVariableValue, HttpActionDescriptor actionDescriptor, IHttpRoute route)
	{
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		ApiExplorerSettingsAttribute apiExplorerSettingsAttribute = actionDescriptor.GetCustomAttributes<ApiExplorerSettingsAttribute>().FirstOrDefault();
		if (apiExplorerSettingsAttribute == null || !apiExplorerSettingsAttribute.IgnoreApi)
		{
			return MatchRegexConstraint(route, "action", actionVariableValue);
		}
		return false;
	}

	public virtual Collection<HttpMethod> GetHttpMethodsSupportedByAction(IHttpRoute route, HttpActionDescriptor actionDescriptor)
	{
		if (route == null)
		{
			throw Error.ArgumentNull("route");
		}
		if (actionDescriptor == null)
		{
			throw Error.ArgumentNull("actionDescriptor");
		}
		IList<HttpMethod> list = new List<HttpMethod>();
		IList<HttpMethod> supportedHttpMethods = actionDescriptor.SupportedHttpMethods;
		list = ((route.Constraints.Values.FirstOrDefault((object c) => typeof(HttpMethodConstraint).IsAssignableFrom(c.GetType())) is HttpMethodConstraint httpMethodConstraint) ? httpMethodConstraint.AllowedMethods.Intersect(supportedHttpMethods).ToList() : supportedHttpMethods);
		return new Collection<HttpMethod>(list);
	}

	private IEnumerable<IHttpRoute> FlattenRoutes(IEnumerable<IHttpRoute> routes)
	{
		foreach (IHttpRoute route in routes)
		{
			if (route is IEnumerable<IHttpRoute> nested)
			{
				foreach (IHttpRoute item in FlattenRoutes(nested))
				{
					yield return item;
				}
			}
			else
			{
				yield return route;
			}
		}
	}

	private static HttpControllerDescriptor GetDirectRouteController(CandidateAction[] directRouteCandidates)
	{
		if (directRouteCandidates != null)
		{
			HttpControllerDescriptor controllerDescriptor = directRouteCandidates[0].ActionDescriptor.ControllerDescriptor;
			for (int i = 1; i < directRouteCandidates.Length; i++)
			{
				if (directRouteCandidates[i].ActionDescriptor.ControllerDescriptor != controllerDescriptor)
				{
					return null;
				}
			}
			return controllerDescriptor;
		}
		return null;
	}

	private Collection<ApiDescription> InitializeApiDescriptions()
	{
		Collection<ApiDescription> collection = new Collection<ApiDescription>();
		IHttpControllerSelector httpControllerSelector = _config.Services.GetHttpControllerSelector();
		IDictionary<string, HttpControllerDescriptor> controllerMapping = httpControllerSelector.GetControllerMapping();
		if (controllerMapping != null)
		{
			ApiDescriptionComparer comparer = new ApiDescriptionComparer();
			foreach (IHttpRoute item in FlattenRoutes(_config.Routes))
			{
				CandidateAction[] directRouteCandidates = item.GetDirectRouteCandidates();
				HttpControllerDescriptor directRouteController = GetDirectRouteController(directRouteCandidates);
				Collection<ApiDescription> apiDescriptions = ((directRouteController != null && directRouteCandidates != null) ? ExploreDirectRoute(directRouteController, directRouteCandidates, item) : ExploreRouteControllers(controllerMapping, item));
				apiDescriptions = RemoveInvalidApiDescriptions(apiDescriptions);
				foreach (ApiDescription item2 in apiDescriptions)
				{
					if (!collection.Contains(item2, comparer))
					{
						collection.Add(item2);
					}
				}
			}
		}
		return collection;
	}

	private Collection<ApiDescription> ExploreDirectRoute(HttpControllerDescriptor controllerDescriptor, CandidateAction[] candidates, IHttpRoute route)
	{
		Collection<ApiDescription> collection = new Collection<ApiDescription>();
		if (ShouldExploreController(controllerDescriptor.ControllerName, controllerDescriptor, route))
		{
			foreach (CandidateAction candidateAction in candidates)
			{
				HttpActionDescriptor actionDescriptor = candidateAction.ActionDescriptor;
				string actionName = actionDescriptor.ActionName;
				if (ShouldExploreAction(actionName, actionDescriptor, route))
				{
					string text = route.RouteTemplate;
					if (_actionVariableRegex.IsMatch(text))
					{
						text = _actionVariableRegex.Replace(text, actionName);
					}
					PopulateActionDescriptions(actionDescriptor, route, text, collection);
				}
			}
		}
		return collection;
	}

	private Collection<ApiDescription> ExploreRouteControllers(IDictionary<string, HttpControllerDescriptor> controllerMappings, IHttpRoute route)
	{
		Collection<ApiDescription> collection = new Collection<ApiDescription>();
		string routeTemplate = route.RouteTemplate;
		string key;
		HttpControllerDescriptor value2;
		if (_controllerVariableRegex.IsMatch(routeTemplate))
		{
			foreach (KeyValuePair<string, HttpControllerDescriptor> controllerMapping in controllerMappings)
			{
				key = controllerMapping.Key;
				HttpControllerDescriptor value = controllerMapping.Value;
				if (ShouldExploreController(key, value, route))
				{
					string localPath = _controllerVariableRegex.Replace(routeTemplate, key);
					ExploreRouteActions(route, localPath, value, collection);
				}
			}
		}
		else if (route.Defaults.TryGetValue<string>("controller", out key) && controllerMappings.TryGetValue(key, out value2) && ShouldExploreController(key, value2, route))
		{
			ExploreRouteActions(route, routeTemplate, value2, collection);
		}
		return collection;
	}

	private void ExploreRouteActions(IHttpRoute route, string localPath, HttpControllerDescriptor controllerDescriptor, Collection<ApiDescription> apiDescriptions)
	{
		if (controllerDescriptor.IsAttributeRouted())
		{
			return;
		}
		ServicesContainer services = controllerDescriptor.Configuration.Services;
		ILookup<string, HttpActionDescriptor> actionMapping = services.GetActionSelector().GetActionMapping(controllerDescriptor);
		if (actionMapping == null)
		{
			return;
		}
		string key;
		if (_actionVariableRegex.IsMatch(localPath))
		{
			foreach (IGrouping<string, HttpActionDescriptor> item in actionMapping)
			{
				key = item.Key;
				string localPath2 = _actionVariableRegex.Replace(localPath, key);
				PopulateActionDescriptions(item, key, route, localPath2, apiDescriptions);
			}
			return;
		}
		if (route.Defaults.TryGetValue<string>("action", out key))
		{
			PopulateActionDescriptions(actionMapping[key], key, route, localPath, apiDescriptions);
			return;
		}
		foreach (IGrouping<string, HttpActionDescriptor> item2 in actionMapping)
		{
			PopulateActionDescriptions(item2, null, route, localPath, apiDescriptions);
		}
	}

	private void PopulateActionDescriptions(IEnumerable<HttpActionDescriptor> actionDescriptors, string actionVariableValue, IHttpRoute route, string localPath, Collection<ApiDescription> apiDescriptions)
	{
		foreach (HttpActionDescriptor actionDescriptor in actionDescriptors)
		{
			if (ShouldExploreAction(actionVariableValue, actionDescriptor, route) && !actionDescriptor.IsAttributeRouted())
			{
				PopulateActionDescriptions(actionDescriptor, route, localPath, apiDescriptions);
			}
		}
	}

	private void PopulateActionDescriptions(HttpActionDescriptor actionDescriptor, IHttpRoute route, string localPath, Collection<ApiDescription> apiDescriptions)
	{
		string apiDocumentation = GetApiDocumentation(actionDescriptor);
		HttpParsedRoute parsedRoute = RouteParser.Parse(localPath);
		IList<ApiParameterDescription> list = CreateParameterDescriptions(actionDescriptor, parsedRoute, route.Defaults);
		if (!TryExpandUriParameters(route, parsedRoute, list, out var expandedRouteTemplate))
		{
			return;
		}
		ApiParameterDescription bodyParameter = list.FirstOrDefault((ApiParameterDescription description) => description.Source == ApiParameterSource.FromBody);
		IEnumerable<MediaTypeFormatter> mediaTypeFormatters = ((bodyParameter != null) ? ((IEnumerable<MediaTypeFormatter>)actionDescriptor.Configuration.Formatters).Where((MediaTypeFormatter f) => f.CanReadType(bodyParameter.ParameterDescriptor.ParameterType)) : Enumerable.Empty<MediaTypeFormatter>());
		ResponseDescription responseDescription = CreateResponseDescription(actionDescriptor);
		Type returnType = responseDescription.ResponseType ?? responseDescription.DeclaredType;
		IEnumerable<MediaTypeFormatter> mediaTypeFormatters2 = ((returnType != null && returnType != typeof(void)) ? ((IEnumerable<MediaTypeFormatter>)actionDescriptor.Configuration.Formatters).Where((MediaTypeFormatter f) => f.CanWriteType(returnType)) : Enumerable.Empty<MediaTypeFormatter>());
		mediaTypeFormatters = GetInnerFormatters(mediaTypeFormatters);
		mediaTypeFormatters2 = GetInnerFormatters(mediaTypeFormatters2);
		IList<HttpMethod> httpMethodsSupportedByAction = GetHttpMethodsSupportedByAction(route, actionDescriptor);
		foreach (HttpMethod item in httpMethodsSupportedByAction)
		{
			apiDescriptions.Add(new ApiDescription
			{
				Documentation = apiDocumentation,
				HttpMethod = item,
				RelativePath = expandedRouteTemplate,
				ActionDescriptor = actionDescriptor,
				Route = route,
				SupportedResponseFormatters = new Collection<MediaTypeFormatter>(mediaTypeFormatters2.ToList()),
				SupportedRequestBodyFormatters = new Collection<MediaTypeFormatter>(mediaTypeFormatters.ToList()),
				ParameterDescriptions = new Collection<ApiParameterDescription>(list),
				ResponseDescription = responseDescription
			});
		}
	}

	private ResponseDescription CreateResponseDescription(HttpActionDescriptor actionDescriptor)
	{
		Collection<ResponseTypeAttribute> customAttributes = actionDescriptor.GetCustomAttributes<ResponseTypeAttribute>();
		Type responseType = customAttributes.Select((ResponseTypeAttribute attribute) => attribute.ResponseType).FirstOrDefault();
		ResponseDescription responseDescription = new ResponseDescription();
		responseDescription.DeclaredType = actionDescriptor.ReturnType;
		responseDescription.ResponseType = responseType;
		responseDescription.Documentation = GetApiResponseDocumentation(actionDescriptor);
		return responseDescription;
	}

	private static IEnumerable<MediaTypeFormatter> GetInnerFormatters(IEnumerable<MediaTypeFormatter> mediaTypeFormatters)
	{
		foreach (MediaTypeFormatter formatter in mediaTypeFormatters)
		{
			yield return Decorator.GetInner<MediaTypeFormatter>(formatter);
		}
	}

	private static bool ShouldEmitPrefixes(ICollection<ApiParameterDescription> parameterDescriptions)
	{
		return parameterDescriptions.Count((ApiParameterDescription parameter) => parameter.Source == ApiParameterSource.FromUri && parameter.ParameterDescriptor != null && !TypeHelper.CanConvertFromString(parameter.ParameterDescriptor.ParameterType) && parameter.CanConvertPropertiesFromString()) > 1;
	}

	internal static bool TryExpandUriParameters(IHttpRoute route, HttpParsedRoute parsedRoute, ICollection<ApiParameterDescription> parameterDescriptions, out string expandedRouteTemplate)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		bool flag = ShouldEmitPrefixes(parameterDescriptions);
		string prefix = string.Empty;
		foreach (ApiParameterDescription parameterDescription in parameterDescriptions)
		{
			if (parameterDescription.Source != ApiParameterSource.FromUri)
			{
				continue;
			}
			if (parameterDescription.ParameterDescriptor == null)
			{
				AddPlaceholder(dictionary, parameterDescription.Name);
			}
			else if (TypeHelper.CanConvertFromString(parameterDescription.ParameterDescriptor.ParameterType))
			{
				AddPlaceholder(dictionary, parameterDescription.Name);
			}
			else if (IsBindableCollection(parameterDescription.ParameterDescriptor.ParameterType))
			{
				string parameterName = parameterDescription.ParameterDescriptor.ParameterName;
				Type collectionElementType = GetCollectionElementType(parameterDescription.ParameterDescriptor.ParameterType);
				PropertyInfo[] array = ApiParameterDescription.GetBindableProperties(collectionElementType).ToArray();
				if (array.Any())
				{
					AddPlaceholderForProperties(dictionary, array, parameterName + "[0].");
					AddPlaceholderForProperties(dictionary, array, parameterName + "[1].");
				}
				else
				{
					AddPlaceholder(dictionary, parameterName + "[0]");
					AddPlaceholder(dictionary, parameterName + "[1]");
				}
			}
			else if (IsBindableKeyValuePair(parameterDescription.ParameterDescriptor.ParameterType))
			{
				AddPlaceholder(dictionary, "key");
				AddPlaceholder(dictionary, "value");
			}
			else if (IsBindableDictionry(parameterDescription.ParameterDescriptor.ParameterType))
			{
				string parameterName2 = parameterDescription.ParameterDescriptor.ParameterName;
				AddPlaceholder(dictionary, parameterName2 + "[0].key");
				AddPlaceholder(dictionary, parameterName2 + "[0].value");
				AddPlaceholder(dictionary, parameterName2 + "[1].key");
				AddPlaceholder(dictionary, parameterName2 + "[1].value");
			}
			else if (parameterDescription.CanConvertPropertiesFromString())
			{
				if (flag)
				{
					prefix = parameterDescription.Name + ".";
				}
				AddPlaceholderForProperties(dictionary, parameterDescription.GetBindableProperties(), prefix);
			}
		}
		BoundRouteTemplate boundRouteTemplate = parsedRoute.Bind(null, dictionary, new HttpRouteValueDictionary(route.Defaults), new HttpRouteValueDictionary(route.Constraints));
		if (boundRouteTemplate == null)
		{
			expandedRouteTemplate = null;
			return false;
		}
		expandedRouteTemplate = Uri.UnescapeDataString(boundRouteTemplate.BoundTemplate);
		return true;
	}

	private static Type GetCollectionElementType(Type collectionType)
	{
		Type type = collectionType.GetElementType();
		if (type == null)
		{
			type = CollectionModelBinderUtil.GetGenericBinderTypeArgs(typeof(ICollection<>), collectionType).First();
		}
		return type;
	}

	private static void AddPlaceholderForProperties(Dictionary<string, object> parameterValuesForRoute, IEnumerable<PropertyInfo> properties, string prefix)
	{
		foreach (PropertyInfo property in properties)
		{
			string queryParameterName = prefix + property.Name;
			AddPlaceholder(parameterValuesForRoute, queryParameterName);
		}
	}

	private static bool IsBindableCollection(Type type)
	{
		if (!type.IsArray)
		{
			return new CollectionModelBinderProvider().GetBinder(null, type) != null;
		}
		return true;
	}

	private static bool IsBindableDictionry(Type type)
	{
		return new DictionaryModelBinderProvider().GetBinder(null, type) != null;
	}

	private static bool IsBindableKeyValuePair(Type type)
	{
		return TypeHelper.GetTypeArgumentsIfMatch(type, typeof(KeyValuePair<, >)) != null;
	}

	private static void AddPlaceholder(Dictionary<string, object> parameterValuesForRoute, string queryParameterName)
	{
		if (!parameterValuesForRoute.ContainsKey(queryParameterName))
		{
			parameterValuesForRoute.Add(queryParameterName, "{" + queryParameterName + "}");
		}
	}

	private IList<ApiParameterDescription> CreateParameterDescriptions(HttpActionDescriptor actionDescriptor, HttpParsedRoute parsedRoute, IDictionary<string, object> routeDefaults)
	{
		IList<ApiParameterDescription> list = new List<ApiParameterDescription>();
		HttpActionBinding actionBinding = GetActionBinding(actionDescriptor);
		if (actionBinding != null)
		{
			HttpParameterBinding[] parameterBindings = actionBinding.ParameterBindings;
			if (parameterBindings != null)
			{
				HttpParameterBinding[] array = parameterBindings;
				foreach (HttpParameterBinding parameterBinding in array)
				{
					list.Add(CreateParameterDescriptionFromBinding(parameterBinding));
				}
			}
		}
		else
		{
			Collection<HttpParameterDescriptor> parameters = actionDescriptor.GetParameters();
			if (parameters != null)
			{
				foreach (HttpParameterDescriptor item in parameters)
				{
					list.Add(CreateParameterDescriptionFromDescriptor(item));
				}
			}
		}
		AddUndeclaredRouteParameters(parsedRoute, routeDefaults, list);
		return list;
	}

	private static void AddUndeclaredRouteParameters(HttpParsedRoute parsedRoute, IDictionary<string, object> routeDefaults, IList<ApiParameterDescription> parameterDescriptions)
	{
		foreach (PathSegment pathSegment in parsedRoute.PathSegments)
		{
			if (!(pathSegment is PathContentSegment pathContentSegment))
			{
				continue;
			}
			foreach (PathSubsegment subsegment in pathContentSegment.Subsegments)
			{
				if (subsegment is PathParameterSubsegment pathParameterSubsegment)
				{
					string parameterName = pathParameterSubsegment.ParameterName;
					if (!parameterDescriptions.Any((ApiParameterDescription p) => string.Equals(p.Name, parameterName, StringComparison.OrdinalIgnoreCase)) && (!routeDefaults.TryGetValue(parameterName, out var value) || value != RouteParameter.Optional))
					{
						parameterDescriptions.Add(new ApiParameterDescription
						{
							Name = parameterName,
							Source = ApiParameterSource.FromUri
						});
					}
				}
			}
		}
	}

	private ApiParameterDescription CreateParameterDescriptionFromDescriptor(HttpParameterDescriptor parameter)
	{
		ApiParameterDescription apiParameterDescription = new ApiParameterDescription();
		apiParameterDescription.ParameterDescriptor = parameter;
		apiParameterDescription.Name = parameter.Prefix ?? parameter.ParameterName;
		apiParameterDescription.Documentation = GetApiParameterDocumentation(parameter);
		apiParameterDescription.Source = ApiParameterSource.Unknown;
		return apiParameterDescription;
	}

	private ApiParameterDescription CreateParameterDescriptionFromBinding(HttpParameterBinding parameterBinding)
	{
		ApiParameterDescription apiParameterDescription = CreateParameterDescriptionFromDescriptor(parameterBinding.Descriptor);
		if (parameterBinding.WillReadBody)
		{
			apiParameterDescription.Source = ApiParameterSource.FromBody;
		}
		else if (parameterBinding.WillReadUri())
		{
			apiParameterDescription.Source = ApiParameterSource.FromUri;
		}
		return apiParameterDescription;
	}

	private string GetApiDocumentation(HttpActionDescriptor actionDescriptor)
	{
		return (DocumentationProvider ?? actionDescriptor.Configuration.Services.GetDocumentationProvider())?.GetDocumentation(actionDescriptor);
	}

	private string GetApiParameterDocumentation(HttpParameterDescriptor parameterDescriptor)
	{
		return (DocumentationProvider ?? parameterDescriptor.Configuration.Services.GetDocumentationProvider())?.GetDocumentation(parameterDescriptor);
	}

	private string GetApiResponseDocumentation(HttpActionDescriptor actionDescriptor)
	{
		return (DocumentationProvider ?? actionDescriptor.Configuration.Services.GetDocumentationProvider())?.GetResponseDocumentation(actionDescriptor);
	}

	private static Collection<ApiDescription> RemoveInvalidApiDescriptions(Collection<ApiDescription> apiDescriptions)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (ApiDescription apiDescription in apiDescriptions)
		{
			string iD = apiDescription.ID;
			if (hashSet2.Contains(iD))
			{
				hashSet.Add(iD);
			}
			else
			{
				hashSet2.Add(iD);
			}
		}
		Collection<ApiDescription> collection = new Collection<ApiDescription>();
		foreach (ApiDescription apiDescription2 in apiDescriptions)
		{
			string iD2 = apiDescription2.ID;
			if (!hashSet.Contains(iD2))
			{
				collection.Add(apiDescription2);
			}
		}
		return collection;
	}

	private static bool MatchRegexConstraint(IHttpRoute route, string parameterName, string parameterValue)
	{
		IDictionary<string, object> constraints = route.Constraints;
		if (constraints != null && constraints.TryGetValue(parameterName, out var value) && value is string text)
		{
			string pattern = "^(" + text + ")$";
			if (parameterValue != null)
			{
				return Regex.IsMatch(parameterValue, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
			}
			return false;
		}
		return true;
	}

	private static HttpActionBinding GetActionBinding(HttpActionDescriptor actionDescriptor)
	{
		HttpControllerDescriptor controllerDescriptor = actionDescriptor.ControllerDescriptor;
		if (controllerDescriptor == null)
		{
			return null;
		}
		ServicesContainer services = controllerDescriptor.Configuration.Services;
		return services.GetActionValueBinder()?.GetBinding(actionDescriptor);
	}
}
