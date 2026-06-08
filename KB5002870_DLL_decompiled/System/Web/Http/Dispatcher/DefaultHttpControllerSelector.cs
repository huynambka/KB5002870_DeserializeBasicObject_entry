using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Dispatcher;

public class DefaultHttpControllerSelector : IHttpControllerSelector
{
	private const string ControllerKey = "controller";

	public static readonly string ControllerSuffix = "Controller";

	private readonly HttpConfiguration _configuration;

	private readonly HttpControllerTypeCache _controllerTypeCache;

	private readonly Lazy<ConcurrentDictionary<string, HttpControllerDescriptor>> _controllerInfoCache;

	public DefaultHttpControllerSelector(HttpConfiguration configuration)
	{
		if (configuration == null)
		{
			throw Error.ArgumentNull("configuration");
		}
		_controllerInfoCache = new Lazy<ConcurrentDictionary<string, HttpControllerDescriptor>>(InitializeControllerInfoCache);
		_configuration = configuration;
		_controllerTypeCache = new HttpControllerTypeCache(_configuration);
	}

	public virtual HttpControllerDescriptor SelectController(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		IHttpRouteData routeData = request.GetRouteData();
		HttpControllerDescriptor value;
		if (routeData != null)
		{
			value = GetDirectRouteController(routeData);
			if (value != null)
			{
				return value;
			}
		}
		string controllerName = GetControllerName(request);
		if (string.IsNullOrEmpty(controllerName))
		{
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, request.RequestUri), Error.Format(SRResources.ControllerNameNotFound, request.RequestUri)));
		}
		if (_controllerInfoCache.Value.TryGetValue(controllerName, out value))
		{
			return value;
		}
		ICollection<Type> controllerTypes = _controllerTypeCache.GetControllerTypes(controllerName);
		if (controllerTypes.Count == 0)
		{
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, request.RequestUri), Error.Format(SRResources.DefaultControllerFactory_ControllerNameNotFound, controllerName)));
		}
		throw CreateAmbiguousControllerException(request.GetRouteData().Route, controllerName, controllerTypes);
	}

	public virtual IDictionary<string, HttpControllerDescriptor> GetControllerMapping()
	{
		return _controllerInfoCache.Value.ToDictionary((KeyValuePair<string, HttpControllerDescriptor> c) => c.Key, (KeyValuePair<string, HttpControllerDescriptor> c) => c.Value, StringComparer.OrdinalIgnoreCase);
	}

	public virtual string GetControllerName(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		IHttpRouteData routeData = request.GetRouteData();
		if (routeData == null)
		{
			return null;
		}
		string value = null;
		routeData.Values.TryGetValue<string>("controller", out value);
		return value;
	}

	private static HttpControllerDescriptor GetDirectRouteController(IHttpRouteData routeData)
	{
		CandidateAction[] directRouteCandidates = routeData.GetDirectRouteCandidates();
		if (directRouteCandidates != null)
		{
			HttpControllerDescriptor controllerDescriptor = directRouteCandidates[0].ActionDescriptor.ControllerDescriptor;
			for (int i = 1; i < directRouteCandidates.Length; i++)
			{
				CandidateAction candidateAction = directRouteCandidates[i];
				if (candidateAction.ActionDescriptor.ControllerDescriptor != controllerDescriptor)
				{
					throw CreateDirectRouteAmbiguousControllerException(directRouteCandidates);
				}
			}
			return controllerDescriptor;
		}
		return null;
	}

	private static Exception CreateDirectRouteAmbiguousControllerException(CandidateAction[] candidates)
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		for (int i = 0; i < candidates.Length; i++)
		{
			hashSet.Add(candidates[i].ActionDescriptor.ControllerDescriptor.ControllerType);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Type item in hashSet)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append(item.FullName);
		}
		return Error.InvalidOperation(SRResources.DirectRoute_AmbiguousController, stringBuilder, Environment.NewLine);
	}

	private static Exception CreateAmbiguousControllerException(IHttpRoute route, string controllerName, ICollection<Type> matchingTypes)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Type matchingType in matchingTypes)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append(matchingType.FullName);
		}
		string message = Error.Format(SRResources.DefaultControllerFactory_ControllerNameAmbiguous_WithRouteTemplate, controllerName, route.RouteTemplate, stringBuilder, Environment.NewLine);
		return new InvalidOperationException(message);
	}

	private ConcurrentDictionary<string, HttpControllerDescriptor> InitializeControllerInfoCache()
	{
		ConcurrentDictionary<string, HttpControllerDescriptor> concurrentDictionary = new ConcurrentDictionary<string, HttpControllerDescriptor>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> hashSet = new HashSet<string>();
		Dictionary<string, ILookup<string, Type>> cache = _controllerTypeCache.Cache;
		foreach (KeyValuePair<string, ILookup<string, Type>> item in cache)
		{
			string key = item.Key;
			foreach (IGrouping<string, Type> item2 in item.Value)
			{
				foreach (Type item3 in item2)
				{
					if (concurrentDictionary.Keys.Contains(key))
					{
						hashSet.Add(key);
						break;
					}
					concurrentDictionary.TryAdd(key, new HttpControllerDescriptor(_configuration, key, item3));
				}
			}
		}
		foreach (string item4 in hashSet)
		{
			concurrentDictionary.TryRemove(item4, out var _);
		}
		return concurrentDictionary;
	}
}
