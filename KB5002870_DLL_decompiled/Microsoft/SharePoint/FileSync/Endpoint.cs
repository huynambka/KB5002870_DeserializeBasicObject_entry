using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.ServiceModel.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.FileSync;

internal abstract class Endpoint : IEndpoint
{
	private const string SPFileSyncUriMatchTemplate = "SPFileSync";

	private const string SyncListUriMatchTemplate = "SPFileSync/Sync/{ListId}";

	private const string PolicyUriMatchTemplate = "SPFileSync/Sync/{ListId}/Policy";

	private const string RootFolderUriMatchTemplate = "SPFileSync/Sync/{ListId}/RootFolder";

	private const string ItemsUriMatchTemplate = "SPFileSync/Sync/{ListId}/Items/{ResourceId}";

	private const string SubscriptionUriMatchTemplate = "SPFileSync/Sync/{ListId}/Subscription";

	private const string SubscriptionIdUriMatchTemplate = "SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})";

	private const string TelemetryUriMatchTemplate = "SPFileSync/Telemetry";

	private const string StatsUriMatchTemplate = "SPFileSync/Stats";

	private const string ItemsResourceUriMatchTemplate = "SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}";

	private const string FileSignatureUriMatchTemplate = "SPFileSync/Sync/{ListId}/Signature/{ResourceId}";

	private const string VectorClockUriMatchTemplate = "SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}";

	private const string ListIdUriParameterKey = "ListId";

	private const string ResourceIdUriParameterKey = "ResourceId";

	private const string ParentResourceIdUriParameterKey = "ParentResourceId";

	private const string ResourceNameUriParameterKey = "ResourceName";

	private const string SubscriptionIdUriParameterKey = "SubscriptionId";

	private const string UriMatchStart = "SPFileSync";

	private static Dictionary<UriTemplate, IEndpoint> g_endpointMapLower = new Dictionary<UriTemplate, IEndpoint>
	{
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/RootFolder".ToLower(), ignoreTrailingSlash: true),
			new RootFolderEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ResourceId}".ToLower(), ignoreTrailingSlash: true),
			new ItemsEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}".ToLower(), ignoreTrailingSlash: true),
			new ItemsResourceEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Subscription".ToLower(), ignoreTrailingSlash: true),
			new SubscriptionEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Telemetry".ToLower(), ignoreTrailingSlash: true),
			new TelemetryEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Stats".ToLower(), ignoreTrailingSlash: true),
			new StatsEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Policy".ToLower(), ignoreTrailingSlash: true),
			new PolicyEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})".ToLower(), ignoreTrailingSlash: true),
			new SubscriptionIdEndpoint()
		},
		{
			new UriTemplate("SPFileSync".ToLower(), ignoreTrailingSlash: true),
			new SPFileSyncEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}".ToLower(), ignoreTrailingSlash: true),
			new SyncScopeEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Signature/{ResourceId}".ToLower(), ignoreTrailingSlash: true),
			new FileManifestEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}".ToLower(), ignoreTrailingSlash: true),
			new CollabVectorClockEndpoint()
		}
	};

	private static Dictionary<UriTemplate, IEndpoint> g_endpointMap = new Dictionary<UriTemplate, IEndpoint>
	{
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/RootFolder", ignoreTrailingSlash: true),
			new RootFolderEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ResourceId}", ignoreTrailingSlash: true),
			new ItemsEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}", ignoreTrailingSlash: true),
			new ItemsResourceEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Subscription", ignoreTrailingSlash: true),
			new SubscriptionEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Telemetry", ignoreTrailingSlash: true),
			new TelemetryEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Stats", ignoreTrailingSlash: true),
			new StatsEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Policy", ignoreTrailingSlash: true),
			new PolicyEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})", ignoreTrailingSlash: true),
			new SubscriptionIdEndpoint()
		},
		{
			new UriTemplate("SPFileSync", ignoreTrailingSlash: true),
			new SPFileSyncEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}", ignoreTrailingSlash: true),
			new SyncScopeEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/Signature/{ResourceId}", ignoreTrailingSlash: true),
			new FileManifestEndpoint()
		},
		{
			new UriTemplate("SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}", ignoreTrailingSlash: true),
			new CollabVectorClockEndpoint()
		}
	};

	private static Dictionary<string, UriParameterType> g_uriParameterMap = new Dictionary<string, UriParameterType>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"ListId",
			UriParameterType.ScopeId
		},
		{
			"ResourceId",
			UriParameterType.ResourceId
		},
		{
			"ParentResourceId",
			UriParameterType.ParentResourceId
		},
		{
			"ResourceName",
			UriParameterType.ResourceName
		},
		{
			"SubscriptionId",
			UriParameterType.SubscriptionId
		}
	};

	public abstract EndpointType EndpointType { get; }

	private static Dictionary<UriTemplate, IEndpoint> EndPointMap
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncUriTemplateFix))
			{
				return g_endpointMap;
			}
			return g_endpointMapLower;
		}
	}

	public Stream ProcessRequest(SyncRequestContext requestContext)
	{
		ISyncRequestProcessor syncRequestProcessor = GetSyncRequestProcessor(requestContext);
		SyncApiTelemetry apiTelemetry = requestContext.ApiTelemetry;
		requestContext.ApiTelemetry.AddRequestType(syncRequestProcessor.RequestType);
		SyncResponseContext syncResponseContext = syncRequestProcessor.ProcessRequest(requestContext);
		apiTelemetry.AddResponseInfo(syncResponseContext);
		syncResponseContext.ApiTelemetry = apiTelemetry;
		return OutgoingResponseHandler.HandleOutgoingResponse(syncResponseContext);
	}

	internal static IEndpoint GetEndpoint(out Dictionary<UriParameterType, string> uriParameters)
	{
		UriTemplateMatch uriTemplateMatch = WebOperationContext.Current.IncomingRequest.UriTemplateMatch;
		Uri uri = uriTemplateMatch.RequestUri;
		Uri baseUri = GetBaseUri(uri.OriginalString);
		foreach (KeyValuePair<UriTemplate, IEndpoint> item in EndPointMap)
		{
			if (!SPFarm.CheckFlag((ServerDebugFlags)25050) && string.Equals("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})", item.Key.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				UriBuilder uriBuilder = new UriBuilder(uriTemplateMatch.RequestUri);
				if (!string.IsNullOrEmpty(uriBuilder.Path))
				{
					uriBuilder.Path = uriBuilder.Path.ToLowerInvariant();
					uri = uriBuilder.Uri;
				}
			}
			UriTemplateMatch uriTemplateMatch2 = item.Key.Match(baseUri, uri);
			if (uriTemplateMatch2 != null)
			{
				uriParameters = GetEndpointMatchResult(uriTemplateMatch2);
				return item.Value;
			}
		}
		ULS.SendTraceTag(4485508u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Endpoint.GetEndpoint: no match; url=[{0}]", uri.OriginalString);
		throw new ClientSyncResoureNotFoundException();
	}

	internal static void VerifyEndpointUriTemplates()
	{
		List<KeyValuePair<UriTemplate, object>> list = new List<KeyValuePair<UriTemplate, object>>();
		foreach (KeyValuePair<UriTemplate, IEndpoint> item in EndPointMap)
		{
			UriTemplate key = new UriTemplate(item.Key.ToString());
			list.Add(new KeyValuePair<UriTemplate, object>(key, null));
		}
		UriTemplateTable uriTemplateTable = new UriTemplateTable(list);
		UriTemplateMatch uriTemplateMatch = WebOperationContext.Current.IncomingRequest.UriTemplateMatch;
		string originalString = uriTemplateMatch.RequestUri.OriginalString;
		uriTemplateTable.BaseAddress = GetBaseUri(originalString);
		try
		{
			uriTemplateTable.MakeReadOnly(allowDuplicateEquivalentUriTemplates: false);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4485509u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Endpoint.VerifyEndpointUriTemplates: failed - {0}", ex);
			throw;
		}
	}

	protected abstract ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext);

	protected ISyncRequestProcessor GetNotAllowedRequestProcessor(NameValueCollection responseHeaders)
	{
		NameValueCollection responseHeaders2 = new NameValueCollection(responseHeaders);
		return new RequestProcessor(HttpStatusCode.MethodNotAllowed, responseHeaders2);
	}

	protected static SyncEnumerationRequestProcessor GetSyncEnumerationRequestProcessor(Dictionary<QueryStringType, string> queryStrings, bool isFoldersOnly)
	{
		SyncEnumerationRequestProcessor result = null;
		string value = string.Empty;
		if (queryStrings != null && queryStrings.TryGetValue(QueryStringType.Filter, out value))
		{
			if (!string.Equals(value, "Changes", StringComparison.OrdinalIgnoreCase))
			{
				throw new ClientSyncBadRequestException("QueryString: missing filter Change");
			}
			result = new SyncEnumerationRequestProcessor(isFoldersOnly);
		}
		return result;
	}

	protected static bool IsFoldersOnly(Dictionary<QueryStringType, string> queryStrings)
	{
		bool result = false;
		string value = string.Empty;
		if (queryStrings != null && queryStrings.TryGetValue(QueryStringType.FoldersOnly, out value) && !string.IsNullOrEmpty(value))
		{
			result = string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);
		}
		return result;
	}

	protected static bool ContainsSyncToken(Dictionary<QueryStringType, string> queryStrings)
	{
		if (queryStrings.ContainsKey(QueryStringType.SyncToken))
		{
			string value = queryStrings[QueryStringType.SyncToken];
			if (!string.IsNullOrWhiteSpace(value))
			{
				return true;
			}
		}
		return false;
	}

	protected void LogNotSupportedHttpMethod()
	{
		ULS.SendTraceTag(4485514u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "{0}.GetSyncRequestProcessor: not allowed HTTP method - {1}", GetType().Name, SyncRequestContext.GetHttpMethod());
	}

	private static Uri GetBaseUri(string url)
	{
		int num = url.IndexOf("SPFileSync", StringComparison.OrdinalIgnoreCase);
		if (num < 1)
		{
			ULS.SendTraceTag(4485510u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Endpoint.GetBaseUri: invalid request url - {0}", url);
			throw new ClientSyncResoureNotFoundException("invalid request url");
		}
		string uriString = url.Substring(0, num);
		return new Uri(uriString);
	}

	private static Dictionary<UriParameterType, string> GetEndpointMatchResult(UriTemplateMatch result)
	{
		Dictionary<UriParameterType, string> dictionary = new Dictionary<UriParameterType, string>();
		NameValueCollection boundVariables = result.BoundVariables;
		if (boundVariables != null && boundVariables.Count > 0)
		{
			foreach (KeyValuePair<string, UriParameterType> item in g_uriParameterMap)
			{
				string value = boundVariables[item.Key];
				if (!string.IsNullOrWhiteSpace(value))
				{
					dictionary[item.Value] = value;
				}
			}
		}
		return dictionary;
	}
}
