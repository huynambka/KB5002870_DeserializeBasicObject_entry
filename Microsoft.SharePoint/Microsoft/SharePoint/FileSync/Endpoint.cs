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

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033DC RID: 13276
	internal abstract class Endpoint : IEndpoint
	{
		// Token: 0x1700A005 RID: 40965
		// (get) Token: 0x0601F087 RID: 127111
		public abstract EndpointType EndpointType { get; }

		// Token: 0x1700A006 RID: 40966
		// (get) Token: 0x0601F088 RID: 127112 RVA: 0x00AAFA71 File Offset: 0x00AADC71
		private static Dictionary<UriTemplate, IEndpoint> EndPointMap
		{
			get
			{
				if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncUriTemplateFix))
				{
					return Endpoint.g_endpointMap;
				}
				return Endpoint.g_endpointMapLower;
			}
		}

		// Token: 0x0601F089 RID: 127113 RVA: 0x00AAFA98 File Offset: 0x00AADC98
		public Stream ProcessRequest(SyncRequestContext requestContext)
		{
			ISyncRequestProcessor syncRequestProcessor = this.GetSyncRequestProcessor(requestContext);
			SyncApiTelemetry apiTelemetry = requestContext.ApiTelemetry;
			requestContext.ApiTelemetry.AddRequestType(syncRequestProcessor.RequestType);
			SyncResponseContext syncResponseContext = syncRequestProcessor.ProcessRequest(requestContext);
			apiTelemetry.AddResponseInfo(syncResponseContext);
			syncResponseContext.ApiTelemetry = apiTelemetry;
			return OutgoingResponseHandler.HandleOutgoingResponse(syncResponseContext);
		}

		// Token: 0x0601F08A RID: 127114 RVA: 0x00AAFAE4 File Offset: 0x00AADCE4
		internal static IEndpoint GetEndpoint(out Dictionary<UriParameterType, string> uriParameters)
		{
			UriTemplateMatch uriTemplateMatch = WebOperationContext.Current.IncomingRequest.UriTemplateMatch;
			Uri uri = uriTemplateMatch.RequestUri;
			Uri baseUri = Endpoint.GetBaseUri(uri.OriginalString);
			foreach (KeyValuePair<UriTemplate, IEndpoint> keyValuePair in Endpoint.EndPointMap)
			{
				if (!SPFarm.CheckFlag(ServerDebugFlags.DisableSubscriptionIdInput) && string.Equals("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})", keyValuePair.Key.ToString(), StringComparison.OrdinalIgnoreCase))
				{
					UriBuilder uriBuilder = new UriBuilder(uriTemplateMatch.RequestUri);
					if (!string.IsNullOrEmpty(uriBuilder.Path))
					{
						uriBuilder.Path = uriBuilder.Path.ToLowerInvariant();
						uri = uriBuilder.Uri;
					}
				}
				UriTemplateMatch uriTemplateMatch2 = keyValuePair.Key.Match(baseUri, uri);
				if (uriTemplateMatch2 != null)
				{
					uriParameters = Endpoint.GetEndpointMatchResult(uriTemplateMatch2);
					return keyValuePair.Value;
				}
			}
			ULS.SendTraceTag(4485508U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "Endpoint.GetEndpoint: no match; url=[{0}]", new object[] { uri.OriginalString });
			throw new ClientSyncResoureNotFoundException();
		}

		// Token: 0x0601F08B RID: 127115 RVA: 0x00AAFC10 File Offset: 0x00AADE10
		internal static void VerifyEndpointUriTemplates()
		{
			List<KeyValuePair<UriTemplate, object>> list = new List<KeyValuePair<UriTemplate, object>>();
			foreach (KeyValuePair<UriTemplate, IEndpoint> keyValuePair in Endpoint.EndPointMap)
			{
				UriTemplate uriTemplate = new UriTemplate(keyValuePair.Key.ToString());
				list.Add(new KeyValuePair<UriTemplate, object>(uriTemplate, null));
			}
			UriTemplateTable uriTemplateTable = new UriTemplateTable(list);
			UriTemplateMatch uriTemplateMatch = WebOperationContext.Current.IncomingRequest.UriTemplateMatch;
			string originalString = uriTemplateMatch.RequestUri.OriginalString;
			uriTemplateTable.BaseAddress = Endpoint.GetBaseUri(originalString);
			try
			{
				uriTemplateTable.MakeReadOnly(false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4485509U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Endpoint.VerifyEndpointUriTemplates: failed - {0}", new object[] { ex });
				throw;
			}
		}

		// Token: 0x0601F08C RID: 127116
		protected abstract ISyncRequestProcessor GetSyncRequestProcessor(SyncRequestContext requestContext);

		// Token: 0x0601F08D RID: 127117 RVA: 0x00AAFCF4 File Offset: 0x00AADEF4
		protected ISyncRequestProcessor GetNotAllowedRequestProcessor(NameValueCollection responseHeaders)
		{
			NameValueCollection nameValueCollection = new NameValueCollection(responseHeaders);
			return new RequestProcessor(HttpStatusCode.MethodNotAllowed, nameValueCollection);
		}

		// Token: 0x0601F08E RID: 127118 RVA: 0x00AAFD14 File Offset: 0x00AADF14
		protected static SyncEnumerationRequestProcessor GetSyncEnumerationRequestProcessor(Dictionary<QueryStringType, string> queryStrings, bool isFoldersOnly)
		{
			SyncEnumerationRequestProcessor syncEnumerationRequestProcessor = null;
			string empty = string.Empty;
			if (queryStrings != null && queryStrings.TryGetValue(QueryStringType.Filter, out empty))
			{
				if (!string.Equals(empty, "Changes", StringComparison.OrdinalIgnoreCase))
				{
					throw new ClientSyncBadRequestException("QueryString: missing filter Change");
				}
				syncEnumerationRequestProcessor = new SyncEnumerationRequestProcessor(isFoldersOnly);
			}
			return syncEnumerationRequestProcessor;
		}

		// Token: 0x0601F08F RID: 127119 RVA: 0x00AAFD5C File Offset: 0x00AADF5C
		protected static bool IsFoldersOnly(Dictionary<QueryStringType, string> queryStrings)
		{
			bool flag = false;
			string empty = string.Empty;
			if (queryStrings != null && queryStrings.TryGetValue(QueryStringType.FoldersOnly, out empty) && !string.IsNullOrEmpty(empty))
			{
				flag = string.Equals(empty, "true", StringComparison.OrdinalIgnoreCase);
			}
			return flag;
		}

		// Token: 0x0601F090 RID: 127120 RVA: 0x00AAFD98 File Offset: 0x00AADF98
		protected static bool ContainsSyncToken(Dictionary<QueryStringType, string> queryStrings)
		{
			if (queryStrings.ContainsKey(QueryStringType.SyncToken))
			{
				string text = queryStrings[QueryStringType.SyncToken];
				if (!string.IsNullOrWhiteSpace(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601F091 RID: 127121 RVA: 0x00AAFDC4 File Offset: 0x00AADFC4
		protected void LogNotSupportedHttpMethod()
		{
			ULS.SendTraceTag(4485514U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "{0}.GetSyncRequestProcessor: not allowed HTTP method - {1}", new object[]
			{
				base.GetType().Name,
				SyncRequestContext.GetHttpMethod()
			});
		}

		// Token: 0x0601F092 RID: 127122 RVA: 0x00AAFE08 File Offset: 0x00AAE008
		private static Uri GetBaseUri(string url)
		{
			int num = url.IndexOf("SPFileSync", StringComparison.OrdinalIgnoreCase);
			if (num < 1)
			{
				ULS.SendTraceTag(4485510U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Endpoint.GetBaseUri: invalid request url - {0}", new object[] { url });
				throw new ClientSyncResoureNotFoundException("invalid request url");
			}
			string text = url.Substring(0, num);
			return new Uri(text);
		}

		// Token: 0x0601F093 RID: 127123 RVA: 0x00AAFE64 File Offset: 0x00AAE064
		private static Dictionary<UriParameterType, string> GetEndpointMatchResult(UriTemplateMatch result)
		{
			Dictionary<UriParameterType, string> dictionary = new Dictionary<UriParameterType, string>();
			NameValueCollection boundVariables = result.BoundVariables;
			if (boundVariables != null && boundVariables.Count > 0)
			{
				foreach (KeyValuePair<string, UriParameterType> keyValuePair in Endpoint.g_uriParameterMap)
				{
					string text = boundVariables[keyValuePair.Key];
					if (!string.IsNullOrWhiteSpace(text))
					{
						dictionary[keyValuePair.Value] = text;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0401999C RID: 104860
		private const string SPFileSyncUriMatchTemplate = "SPFileSync";

		// Token: 0x0401999D RID: 104861
		private const string SyncListUriMatchTemplate = "SPFileSync/Sync/{ListId}";

		// Token: 0x0401999E RID: 104862
		private const string PolicyUriMatchTemplate = "SPFileSync/Sync/{ListId}/Policy";

		// Token: 0x0401999F RID: 104863
		private const string RootFolderUriMatchTemplate = "SPFileSync/Sync/{ListId}/RootFolder";

		// Token: 0x040199A0 RID: 104864
		private const string ItemsUriMatchTemplate = "SPFileSync/Sync/{ListId}/Items/{ResourceId}";

		// Token: 0x040199A1 RID: 104865
		private const string SubscriptionUriMatchTemplate = "SPFileSync/Sync/{ListId}/Subscription";

		// Token: 0x040199A2 RID: 104866
		private const string SubscriptionIdUriMatchTemplate = "SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})";

		// Token: 0x040199A3 RID: 104867
		private const string TelemetryUriMatchTemplate = "SPFileSync/Telemetry";

		// Token: 0x040199A4 RID: 104868
		private const string StatsUriMatchTemplate = "SPFileSync/Stats";

		// Token: 0x040199A5 RID: 104869
		private const string ItemsResourceUriMatchTemplate = "SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}";

		// Token: 0x040199A6 RID: 104870
		private const string FileSignatureUriMatchTemplate = "SPFileSync/Sync/{ListId}/Signature/{ResourceId}";

		// Token: 0x040199A7 RID: 104871
		private const string VectorClockUriMatchTemplate = "SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}";

		// Token: 0x040199A8 RID: 104872
		private const string ListIdUriParameterKey = "ListId";

		// Token: 0x040199A9 RID: 104873
		private const string ResourceIdUriParameterKey = "ResourceId";

		// Token: 0x040199AA RID: 104874
		private const string ParentResourceIdUriParameterKey = "ParentResourceId";

		// Token: 0x040199AB RID: 104875
		private const string ResourceNameUriParameterKey = "ResourceName";

		// Token: 0x040199AC RID: 104876
		private const string SubscriptionIdUriParameterKey = "SubscriptionId";

		// Token: 0x040199AD RID: 104877
		private const string UriMatchStart = "SPFileSync";

		// Token: 0x040199AE RID: 104878
		private static Dictionary<UriTemplate, IEndpoint> g_endpointMapLower = new Dictionary<UriTemplate, IEndpoint>
		{
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/RootFolder".ToLower(), true),
				new RootFolderEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ResourceId}".ToLower(), true),
				new ItemsEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}".ToLower(), true),
				new ItemsResourceEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Subscription".ToLower(), true),
				new SubscriptionEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Telemetry".ToLower(), true),
				new TelemetryEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Stats".ToLower(), true),
				new StatsEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Policy".ToLower(), true),
				new PolicyEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})".ToLower(), true),
				new SubscriptionIdEndpoint()
			},
			{
				new UriTemplate("SPFileSync".ToLower(), true),
				new SPFileSyncEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}".ToLower(), true),
				new SyncScopeEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Signature/{ResourceId}".ToLower(), true),
				new FileManifestEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}".ToLower(), true),
				new CollabVectorClockEndpoint()
			}
		};

		// Token: 0x040199AF RID: 104879
		private static Dictionary<UriTemplate, IEndpoint> g_endpointMap = new Dictionary<UriTemplate, IEndpoint>
		{
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/RootFolder", true),
				new RootFolderEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ResourceId}", true),
				new ItemsEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Items/{ParentResourceId}/{ResourceName}", true),
				new ItemsResourceEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Subscription", true),
				new SubscriptionEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Telemetry", true),
				new TelemetryEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Stats", true),
				new StatsEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Policy", true),
				new PolicyEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Subscription({SubscriptionId})", true),
				new SubscriptionIdEndpoint()
			},
			{
				new UriTemplate("SPFileSync", true),
				new SPFileSyncEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}", true),
				new SyncScopeEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/Signature/{ResourceId}", true),
				new FileManifestEndpoint()
			},
			{
				new UriTemplate("SPFileSync/Sync/{ListId}/CollabVectorClock/{ResourceId}", true),
				new CollabVectorClockEndpoint()
			}
		};

		// Token: 0x040199B0 RID: 104880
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
	}
}
