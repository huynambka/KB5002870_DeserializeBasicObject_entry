using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Web.Http.Internal;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http.Controllers;

public class ApiControllerActionSelector : IHttpActionSelector
{
	private class ActionSelectorCacheItem
	{
		private readonly HttpControllerDescriptor _controllerDescriptor;

		private readonly CandidateAction[] _combinedCandidateActions;

		private readonly IDictionary<HttpActionDescriptor, string[]> _actionParameterNames = new Dictionary<HttpActionDescriptor, string[]>();

		private readonly ILookup<string, HttpActionDescriptor> _combinedActionNameMapping;

		private static readonly HttpMethod[] _cacheListVerbKinds = new HttpMethod[3]
		{
			HttpMethod.Get,
			HttpMethod.Put,
			HttpMethod.Post
		};

		private StandardActionSelectionCache _standardActions;

		public HttpControllerDescriptor HttpControllerDescriptor => _controllerDescriptor;

		public ActionSelectorCacheItem(HttpControllerDescriptor controllerDescriptor)
		{
			_controllerDescriptor = controllerDescriptor;
			MethodInfo[] methods = _controllerDescriptor.ControllerType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			MethodInfo[] array = Array.FindAll(methods, IsValidActionMethod);
			_combinedCandidateActions = new CandidateAction[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				MethodInfo methodInfo = array[i];
				ReflectedHttpActionDescriptor reflectedHttpActionDescriptor = new ReflectedHttpActionDescriptor(_controllerDescriptor, methodInfo);
				_combinedCandidateActions[i] = new CandidateAction
				{
					ActionDescriptor = reflectedHttpActionDescriptor
				};
				HttpActionBinding actionBinding = reflectedHttpActionDescriptor.ActionBinding;
				_actionParameterNames.Add(reflectedHttpActionDescriptor, (from binding in actionBinding.ParameterBindings
					where !binding.Descriptor.IsOptional && TypeHelper.CanConvertFromString(binding.Descriptor.ParameterType) && binding.WillReadUri()
					select binding.Descriptor.Prefix ?? binding.Descriptor.ParameterName).ToArray());
			}
			_combinedActionNameMapping = _combinedCandidateActions.Select((CandidateAction c) => c.ActionDescriptor).ToLookup((HttpActionDescriptor actionDesc) => actionDesc.ActionName, StringComparer.OrdinalIgnoreCase);
		}

		private void InitializeStandardActions()
		{
			if (_standardActions != null)
			{
				return;
			}
			StandardActionSelectionCache standardActionSelectionCache = new StandardActionSelectionCache();
			if (_controllerDescriptor.IsAttributeRouted())
			{
				standardActionSelectionCache.StandardCandidateActions = new CandidateAction[0];
			}
			else
			{
				List<CandidateAction> list = new List<CandidateAction>();
				for (int i = 0; i < _combinedCandidateActions.Length; i++)
				{
					CandidateAction candidateAction = _combinedCandidateActions[i];
					ReflectedHttpActionDescriptor reflectedHttpActionDescriptor = (ReflectedHttpActionDescriptor)candidateAction.ActionDescriptor;
					if (reflectedHttpActionDescriptor.MethodInfo.DeclaringType != _controllerDescriptor.ControllerType || !candidateAction.ActionDescriptor.IsAttributeRouted())
					{
						list.Add(candidateAction);
					}
				}
				standardActionSelectionCache.StandardCandidateActions = list.ToArray();
			}
			standardActionSelectionCache.StandardActionNameMapping = standardActionSelectionCache.StandardCandidateActions.Select((CandidateAction c) => c.ActionDescriptor).ToLookup((HttpActionDescriptor actionDesc) => actionDesc.ActionName, StringComparer.OrdinalIgnoreCase);
			int num = _cacheListVerbKinds.Length;
			standardActionSelectionCache.CacheListVerbs = new CandidateAction[num][];
			for (int num2 = 0; num2 < num; num2++)
			{
				standardActionSelectionCache.CacheListVerbs[num2] = FindActionsForVerbWorker(_cacheListVerbKinds[num2], standardActionSelectionCache.StandardCandidateActions);
			}
			_standardActions = standardActionSelectionCache;
		}

		public HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
		{
			InitializeStandardActions();
			List<CandidateActionWithParams> list = FindMatchingActions(controllerContext);
			switch (list.Count)
			{
			case 0:
				throw new HttpResponseException(CreateSelectionError(controllerContext));
			case 1:
				ElevateRouteData(controllerContext, list[0]);
				return list[0].ActionDescriptor;
			default:
			{
				string text = CreateAmbiguousMatchList(list);
				throw Error.InvalidOperation(SRResources.ApiControllerActionSelector_AmbiguousMatch, text);
			}
			}
		}

		private static void ElevateRouteData(HttpControllerContext controllerContext, CandidateActionWithParams selectedCandidate)
		{
			controllerContext.RouteData = selectedCandidate.RouteDataSource;
		}

		private List<CandidateActionWithParams> FindMatchingActions(HttpControllerContext controllerContext, bool ignoreVerbs = false)
		{
			IHttpRouteData routeData = controllerContext.RouteData;
			IEnumerable<IHttpRouteData> subRoutes = routeData.GetSubRoutes();
			IEnumerable<CandidateActionWithParams> candidatesFound = ((subRoutes == null) ? GetInitialCandidateWithParameterListForRegularRoutes(controllerContext, ignoreVerbs) : GetInitialCandidateWithParameterListForDirectRoutes(controllerContext, subRoutes, ignoreVerbs));
			List<CandidateActionWithParams> candidatesFound2 = FindActionMatchRequiredRouteAndQueryParameters(candidatesFound);
			List<CandidateActionWithParams> candidatesFound3 = RunOrderFilter(candidatesFound2);
			List<CandidateActionWithParams> candidatesFound4 = RunPrecedenceFilter(candidatesFound3);
			return FindActionMatchMostRouteAndQueryParameters(candidatesFound4);
		}

		private HttpResponseMessage CreateSelectionError(HttpControllerContext controllerContext)
		{
			List<CandidateActionWithParams> list = FindMatchingActions(controllerContext, ignoreVerbs: true);
			if (list.Count > 0)
			{
				return Create405Response(controllerContext, list);
			}
			return CreateActionNotFoundResponse(controllerContext);
		}

		private static HttpResponseMessage Create405Response(HttpControllerContext controllerContext, IEnumerable<CandidateActionWithParams> allowedCandidates)
		{
			HttpMethod method = controllerContext.Request.Method;
			HttpResponseMessage httpResponseMessage = controllerContext.Request.CreateErrorResponse(HttpStatusCode.MethodNotAllowed, Error.Format(SRResources.ApiControllerActionSelector_HttpMethodNotSupported, method));
			HashSet<HttpMethod> hashSet = new HashSet<HttpMethod>();
			foreach (CandidateActionWithParams allowedCandidate in allowedCandidates)
			{
				hashSet.UnionWith(allowedCandidate.ActionDescriptor.SupportedHttpMethods);
			}
			foreach (HttpMethod item in hashSet)
			{
				httpResponseMessage.Content.Headers.Allow.Add(item.ToString());
			}
			return httpResponseMessage;
		}

		private HttpResponseMessage CreateActionNotFoundResponse(HttpControllerContext controllerContext)
		{
			return controllerContext.Request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, controllerContext.Request.RequestUri), Error.Format(SRResources.ApiControllerActionSelector_ActionNotFound, _controllerDescriptor.ControllerName));
		}

		private HttpResponseMessage CreateActionNotFoundResponse(HttpControllerContext controllerContext, string actionName)
		{
			return controllerContext.Request.CreateErrorResponse(HttpStatusCode.NotFound, Error.Format(SRResources.ResourceNotFound, controllerContext.Request.RequestUri), Error.Format(SRResources.ApiControllerActionSelector_ActionNameNotFound, _controllerDescriptor.ControllerName, actionName));
		}

		private static List<CandidateActionWithParams> GetInitialCandidateWithParameterListForDirectRoutes(HttpControllerContext controllerContext, IEnumerable<IHttpRouteData> subRoutes, bool ignoreVerbs)
		{
			HttpRequestMessage request = controllerContext.Request;
			HttpMethod method = controllerContext.Request.Method;
			IEnumerable<KeyValuePair<string, string>> queryNameValuePairs = request.GetQueryNameValuePairs();
			List<CandidateActionWithParams> list = new List<CandidateActionWithParams>();
			foreach (IHttpRouteData subRoute in subRoutes)
			{
				ISet<string> combinedParameterNames = GetCombinedParameterNames(queryNameValuePairs, subRoute.Values);
				CandidateAction[] directRouteCandidates = subRoute.Route.GetDirectRouteCandidates();
				subRoute.Values.TryGetValue<string>("action", out var value);
				CandidateAction[] array = directRouteCandidates;
				foreach (CandidateAction candidateAction in array)
				{
					if ((value == null || candidateAction.MatchName(value)) && (ignoreVerbs || candidateAction.MatchVerb(method)))
					{
						list.Add(new CandidateActionWithParams(candidateAction, combinedParameterNames, subRoute));
					}
				}
			}
			return list;
		}

		private IEnumerable<CandidateActionWithParams> GetInitialCandidateWithParameterListForRegularRoutes(HttpControllerContext controllerContext, bool ignoreVerbs = false)
		{
			CandidateAction[] initialCandidateList = GetInitialCandidateList(controllerContext, ignoreVerbs);
			return GetCandidateActionsWithBindings(controllerContext, initialCandidateList);
		}

		private CandidateAction[] GetInitialCandidateList(HttpControllerContext controllerContext, bool ignoreVerbs = false)
		{
			HttpMethod method = controllerContext.Request.Method;
			IHttpRouteData routeData = controllerContext.RouteData;
			if (routeData.Values.TryGetValue<string>("action", out var value))
			{
				HttpActionDescriptor[] array = _standardActions.StandardActionNameMapping[value].ToArray();
				if (array.Length == 0)
				{
					throw new HttpResponseException(CreateActionNotFoundResponse(controllerContext, value));
				}
				CandidateAction[] array2 = new CandidateAction[array.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array2[i] = new CandidateAction
					{
						ActionDescriptor = array[i]
					};
				}
				if (ignoreVerbs)
				{
					return array2;
				}
				return FilterIncompatibleVerbs(method, array2);
			}
			if (ignoreVerbs)
			{
				return _standardActions.StandardCandidateActions;
			}
			return FindActionsForVerb(method, _standardActions.CacheListVerbs, _standardActions.StandardCandidateActions);
		}

		private static CandidateAction[] FilterIncompatibleVerbs(HttpMethod incomingMethod, CandidateAction[] candidatesFoundByName)
		{
			return candidatesFoundByName.Where((CandidateAction candidate) => candidate.ActionDescriptor.SupportedHttpMethods.Contains(incomingMethod)).ToArray();
		}

		public ILookup<string, HttpActionDescriptor> GetActionMapping()
		{
			return _combinedActionNameMapping;
		}

		private static ISet<string> GetCombinedParameterNames(IEnumerable<KeyValuePair<string, string>> queryNameValuePairs, IDictionary<string, object> routeValues)
		{
			HashSet<string> hashSet = new HashSet<string>(routeValues.Keys, StringComparer.OrdinalIgnoreCase);
			hashSet.Remove("controller");
			hashSet.Remove("action");
			HashSet<string> hashSet2 = new HashSet<string>(hashSet, StringComparer.OrdinalIgnoreCase);
			if (queryNameValuePairs != null)
			{
				foreach (KeyValuePair<string, string> queryNameValuePair in queryNameValuePairs)
				{
					hashSet2.Add(queryNameValuePair.Key);
				}
			}
			return hashSet2;
		}

		private List<CandidateActionWithParams> FindActionMatchRequiredRouteAndQueryParameters(IEnumerable<CandidateActionWithParams> candidatesFound)
		{
			List<CandidateActionWithParams> list = new List<CandidateActionWithParams>();
			foreach (CandidateActionWithParams item in candidatesFound)
			{
				HttpActionDescriptor actionDescriptor = item.ActionDescriptor;
				if (IsSubset(_actionParameterNames[actionDescriptor], item.CombinedParameterNames))
				{
					list.Add(item);
				}
			}
			return list;
		}

		private List<CandidateActionWithParams> FindActionMatchMostRouteAndQueryParameters(List<CandidateActionWithParams> candidatesFound)
		{
			if (candidatesFound.Count > 1)
			{
				return (from candidate in candidatesFound
					group candidate by _actionParameterNames[candidate.ActionDescriptor].Length into g
					orderby g.Key descending
					select g).First().ToList();
			}
			return candidatesFound;
		}

		private static CandidateActionWithParams[] GetCandidateActionsWithBindings(HttpControllerContext controllerContext, CandidateAction[] candidatesFound)
		{
			HttpRequestMessage request = controllerContext.Request;
			IEnumerable<KeyValuePair<string, string>> queryNameValuePairs = request.GetQueryNameValuePairs();
			IHttpRouteData routeData = controllerContext.RouteData;
			IDictionary<string, object> values = routeData.Values;
			ISet<string> combinedParameterNames = GetCombinedParameterNames(queryNameValuePairs, values);
			return Array.ConvertAll(candidatesFound, (CandidateAction candidate) => new CandidateActionWithParams(candidate, combinedParameterNames, routeData));
		}

		private static bool IsSubset(string[] actionParameters, ISet<string> routeAndQueryParameters)
		{
			foreach (string item in actionParameters)
			{
				if (!routeAndQueryParameters.Contains(item))
				{
					return false;
				}
			}
			return true;
		}

		private static List<CandidateActionWithParams> RunOrderFilter(List<CandidateActionWithParams> candidatesFound)
		{
			if (candidatesFound.Count == 0)
			{
				return candidatesFound;
			}
			int minOrder = candidatesFound.Min((CandidateActionWithParams c) => c.CandidateAction.Order);
			return candidatesFound.Where((CandidateActionWithParams c) => c.CandidateAction.Order == minOrder).AsList();
		}

		private static List<CandidateActionWithParams> RunPrecedenceFilter(List<CandidateActionWithParams> candidatesFound)
		{
			if (candidatesFound.Count == 0)
			{
				return candidatesFound;
			}
			decimal highestPrecedence = candidatesFound.Min((CandidateActionWithParams c) => c.CandidateAction.Precedence);
			return candidatesFound.Where((CandidateActionWithParams c) => c.CandidateAction.Precedence == highestPrecedence).AsList();
		}

		private static CandidateAction[] FindActionsForVerb(HttpMethod verb, CandidateAction[][] actionsByVerb, CandidateAction[] otherActions)
		{
			for (int i = 0; i < _cacheListVerbKinds.Length; i++)
			{
				if (object.ReferenceEquals(verb, _cacheListVerbKinds[i]))
				{
					return actionsByVerb[i];
				}
			}
			return FindActionsForVerbWorker(verb, otherActions);
		}

		private static CandidateAction[] FindActionsForVerbWorker(HttpMethod verb, CandidateAction[] candidates)
		{
			List<CandidateAction> list = new List<CandidateAction>();
			FindActionsForVerbWorker(verb, candidates, list);
			return list.ToArray();
		}

		private static void FindActionsForVerbWorker(HttpMethod verb, CandidateAction[] candidates, List<CandidateAction> listCandidates)
		{
			foreach (CandidateAction candidateAction in candidates)
			{
				if (candidateAction.ActionDescriptor != null && candidateAction.ActionDescriptor.SupportedHttpMethods.Contains(verb))
				{
					listCandidates.Add(candidateAction);
				}
			}
		}

		private static string CreateAmbiguousMatchList(IEnumerable<CandidateActionWithParams> ambiguousCandidates)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (CandidateActionWithParams ambiguousCandidate in ambiguousCandidates)
			{
				HttpActionDescriptor actionDescriptor = ambiguousCandidate.ActionDescriptor;
				string text = ((actionDescriptor.ControllerDescriptor == null || !(actionDescriptor.ControllerDescriptor.ControllerType != null)) ? string.Empty : actionDescriptor.ControllerDescriptor.ControllerType.FullName);
				stringBuilder.AppendLine();
				stringBuilder.Append(Error.Format(SRResources.ActionSelector_AmbiguousMatchType, actionDescriptor.ActionName, text));
			}
			return stringBuilder.ToString();
		}

		private static bool IsValidActionMethod(MethodInfo methodInfo)
		{
			if (methodInfo.IsSpecialName)
			{
				return false;
			}
			if (methodInfo.GetBaseDefinition().DeclaringType.IsAssignableFrom(TypeHelper.ApiControllerType))
			{
				return false;
			}
			if (methodInfo.GetCustomAttribute<NonActionAttribute>() != null)
			{
				return false;
			}
			return true;
		}
	}

	[DebuggerDisplay("{DebuggerToString()}")]
	private class CandidateActionWithParams
	{
		public CandidateAction CandidateAction { get; private set; }

		public ISet<string> CombinedParameterNames { get; private set; }

		public IHttpRouteData RouteDataSource { get; private set; }

		public HttpActionDescriptor ActionDescriptor => CandidateAction.ActionDescriptor;

		public CandidateActionWithParams(CandidateAction candidateAction, ISet<string> parameters, IHttpRouteData routeDataSource)
		{
			CandidateAction = candidateAction;
			CombinedParameterNames = parameters;
			RouteDataSource = routeDataSource;
		}

		private string DebuggerToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CandidateAction.DebuggerToString());
			if (CombinedParameterNames.Count > 0)
			{
				stringBuilder.Append(", Params =");
				foreach (string combinedParameterName in CombinedParameterNames)
				{
					stringBuilder.AppendFormat(" {0}", combinedParameterName);
				}
			}
			return stringBuilder.ToString();
		}
	}

	private class StandardActionSelectionCache
	{
		public ILookup<string, HttpActionDescriptor> StandardActionNameMapping { get; set; }

		public CandidateAction[] StandardCandidateActions { get; set; }

		public CandidateAction[][] CacheListVerbs { get; set; }
	}

	private ActionSelectorCacheItem _fastCache;

	private readonly object _cacheKey = new object();

	public virtual HttpActionDescriptor SelectAction(HttpControllerContext controllerContext)
	{
		if (controllerContext == null)
		{
			throw Error.ArgumentNull("controllerContext");
		}
		ActionSelectorCacheItem internalSelector = GetInternalSelector(controllerContext.ControllerDescriptor);
		return internalSelector.SelectAction(controllerContext);
	}

	public virtual ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor)
	{
		if (controllerDescriptor == null)
		{
			throw Error.ArgumentNull("controllerDescriptor");
		}
		ActionSelectorCacheItem internalSelector = GetInternalSelector(controllerDescriptor);
		return internalSelector.GetActionMapping();
	}

	private ActionSelectorCacheItem GetInternalSelector(HttpControllerDescriptor controllerDescriptor)
	{
		if (_fastCache == null)
		{
			ActionSelectorCacheItem actionSelectorCacheItem = new ActionSelectorCacheItem(controllerDescriptor);
			Interlocked.CompareExchange(ref _fastCache, actionSelectorCacheItem, null);
			return actionSelectorCacheItem;
		}
		if (_fastCache.HttpControllerDescriptor == controllerDescriptor)
		{
			return _fastCache;
		}
		if (controllerDescriptor.Properties.TryGetValue(_cacheKey, out var value))
		{
			return (ActionSelectorCacheItem)value;
		}
		ActionSelectorCacheItem actionSelectorCacheItem2 = new ActionSelectorCacheItem(controllerDescriptor);
		controllerDescriptor.Properties.TryAdd(_cacheKey, actionSelectorCacheItem2);
		return actionSelectorCacheItem2;
	}
}
