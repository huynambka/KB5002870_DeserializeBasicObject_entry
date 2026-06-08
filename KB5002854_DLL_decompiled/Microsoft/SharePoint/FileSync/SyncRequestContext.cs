using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.ServiceModel.Web;
using System.Web;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.SharePoint.FileSync;

internal class SyncRequestContext
{
	private const string c_SkyDriveSyncUserAgent = "Microsoft SkyDriveSync";

	private const string c_MacUserAgent = "Mac OS";

	private const string c_WinowsUserAgent = "Windows";

	private static Dictionary<string, HTTPVerbType> g_httpMethodMap = new Dictionary<string, HTTPVerbType>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"GET",
			HTTPVerbType.GET
		},
		{
			"POST",
			HTTPVerbType.POST
		},
		{
			"DELETE",
			HTTPVerbType.DELETE
		},
		{
			"BITS_POST",
			HTTPVerbType.BITS_POST
		},
		{
			"PUT",
			HTTPVerbType.PUT
		}
	};

	private static Dictionary<string, QueryStringType> g_queryStringMap = new Dictionary<string, QueryStringType>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"View",
			QueryStringType.View
		},
		{
			"Depth",
			QueryStringType.Depth
		},
		{
			"Filter",
			QueryStringType.Filter
		},
		{
			"InlineBlobs",
			QueryStringType.InlineBlobs
		},
		{
			"MaxItemCount",
			QueryStringType.MaxItemCount
		},
		{
			"SyncToken",
			QueryStringType.SyncToken
		},
		{
			"Web3s.paging",
			QueryStringType.Web3sPaging
		},
		{
			"Web3s.Expand",
			QueryStringType.Web3sExpand
		},
		{
			"Verify",
			QueryStringType.Verify
		},
		{
			"FoldersOnly",
			QueryStringType.FoldersOnly
		},
		{
			"@ResourceName",
			QueryStringType.ResourceName
		}
	};

	private static Dictionary<string, HeaderType> g_headerMap = new Dictionary<string, HeaderType>(StringComparer.OrdinalIgnoreCase)
	{
		{
			"Accept",
			HeaderType.Accept
		},
		{
			"Content-Type",
			HeaderType.ContentType
		},
		{
			"Content-Length",
			HeaderType.ContentLength
		},
		{
			"Content-Range",
			HeaderType.ContentRange
		},
		{
			"If-Match",
			HeaderType.IfMatch
		},
		{
			"X-SyncOptions",
			HeaderType.XSyncOptions
		},
		{
			"X-RequestStats",
			HeaderType.XRequestStats
		},
		{
			"X-CustomIdentity",
			HeaderType.XCustomIdentity
		},
		{
			"BITS-Packet-Type",
			HeaderType.BITSPacketType
		},
		{
			"BITS-Supported-Protocols",
			HeaderType.BITSSupportedProtocols
		},
		{
			"BITS-Received-Content-Range",
			HeaderType.BITSReceivedContentRange
		},
		{
			"BITS-Session-Id",
			HeaderType.BITSSessionId
		},
		{
			"X-EnableDeleteAllSubscriptions",
			HeaderType.XEnableDeleteAllSubscriptions
		},
		{
			"X-SubscriptionIdToNotNotify",
			HeaderType.XSubscriptionIdToNotNotify
		},
		{
			"X-ForceRecalculateHash",
			HeaderType.XForceRecalculateHash
		},
		{
			"X-RestrictedReadCapabilities",
			HeaderType.XRestrictedReadCapabilities
		},
		{
			"X-RestrictedWriteCapabilities",
			HeaderType.XRestrictedWriteCapabilities
		},
		{
			"X-MachineDomainInfo",
			HeaderType.MachineDomainInfo
		},
		{
			"X-MachineId",
			HeaderType.ClientMachineId
		},
		{
			"X-FileSize",
			HeaderType.XFileSize
		},
		{
			"X-WNSDiagnostics",
			HeaderType.XWNSDiagnostics
		},
		{
			"X-ThrottlingState",
			HeaderType.XThrottlingState
		},
		{
			"X-SyncVerificationThrottlingState",
			HeaderType.XSyncVerificationThrottlingState
		},
		{
			"X-ThrottlingOverride",
			HeaderType.XThrottlingOverride
		},
		{
			"X-SyncVerificationThrottlingOverride",
			HeaderType.XSyncVerificationThrottlingOverride
		},
		{
			"X-ItemThrottlingState",
			HeaderType.XItemThrottlingState
		},
		{
			"X-ItemThrottlingOverride",
			HeaderType.XItemThrottlingOverride
		},
		{
			"X-FileThrottlingSupportedExtensions",
			HeaderType.XFileThrottlingSupportedExtension
		},
		{
			"X-ResponseStructure",
			HeaderType.XResponseStructure
		},
		{
			"Application",
			HeaderType.RequestApplication
		},
		{
			"X-SyncFeatures",
			HeaderType.XSyncFeatures
		}
	};

	private static string[] g_queryStringKeys = new string[11]
	{
		"View", "Depth", "Web3s.paging", "Filter", "InlineBlobs", "MaxItemCount", "SyncToken", "Web3s.Expand", "Verify", "FoldersOnly",
		"@ResourceName"
	};

	private static string[] g_headerKeys = new string[31]
	{
		"Accept", "Content-Type", "Content-Length", "Content-Range", "If-Match", "X-SyncOptions", "X-RequestStats", "X-CustomIdentity", "BITS-Packet-Type", "BITS-Supported-Protocols",
		"BITS-Session-Id", "BITS-Received-Content-Range", "X-EnableDeleteAllSubscriptions", "X-SubscriptionIdToNotNotify", "X-ForceRecalculateHash", "X-RestrictedReadCapabilities", "X-RestrictedWriteCapabilities", "X-MachineDomainInfo", "X-MachineId", "X-FileSize",
		"X-WNSDiagnostics", "X-ThrottlingState", "X-SyncVerificationThrottlingState", "X-ThrottlingOverride", "X-SyncVerificationThrottlingOverride", "X-ItemThrottlingState", "X-ItemThrottlingOverride", "X-FileThrottlingSupportedExtensions", "X-ResponseStructure", "Application",
		"X-SyncFeatures"
	};

	private string m_userAgent;

	private Version m_userAgentVersion;

	private SyncUserAgentType m_userAgentType;

	private bool? m_isMacBetaClient = null;

	private SyncPolicySettings m_syncPolicySettings;

	private SyncClientInfo m_clientInfo;

	private Guid m_machineGuid = Guid.Empty;

	private Guid m_domainGuid = Guid.Empty;

	private string m_currentExternalSecurityStateToken;

	private ISet<int> m_groupIdsForCurrentUser;

	private SPWeb m_web;

	private SPEffectiveInformationRightsManagementSettings m_irmSettings;

	private bool m_bIrmStateInitialized;

	private SyncFeatures? m_syncFeatures;

	private bool? m_bEmitSharingLevel = null;

	private bool? m_bEmitSpecialFolders = null;

	public SyncApiTelemetry ApiTelemetry { get; set; }

	public HTTPVerbType HttpMethod { get; private set; }

	public Dictionary<UriParameterType, string> UriParameters { get; private set; }

	public Dictionary<HeaderType, string> Headers { get; private set; }

	public Dictionary<QueryStringType, string> QueryStrings { get; private set; }

	public Stream InputStream { get; private set; }

	public string UserAgent
	{
		get
		{
			return m_userAgent;
		}
		private set
		{
			m_userAgent = value;
			m_userAgentVersion = null;
			m_userAgentType = SyncUserAgentType.Unknown;
			if (m_userAgent == null || !m_userAgent.Contains("Microsoft SkyDriveSync"))
			{
				return;
			}
			if (m_userAgent.Contains("Windows"))
			{
				m_userAgentType = SyncUserAgentType.SkyDriveSyncWindows;
			}
			else if (m_userAgent.Contains("Mac OS"))
			{
				m_userAgentType = SyncUserAgentType.SkyDriveSyncMacOS;
			}
			else
			{
				m_userAgentType = SyncUserAgentType.Unknown;
			}
			string[] array = m_userAgent.Split(' ');
			string[] array2 = array;
			foreach (string version in array2)
			{
				try
				{
					m_userAgentVersion = new Version(version);
					break;
				}
				catch
				{
				}
			}
		}
	}

	internal Version UserAgentVersion => m_userAgentVersion;

	internal SyncUserAgentType UserAgentType => m_userAgentType;

	internal bool IsMacBetaClient
	{
		get
		{
			if (!m_isMacBetaClient.HasValue)
			{
				m_isMacBetaClient = SyncUtils.IsMacBetaClient(UserAgentVersion, UserAgentType);
			}
			return m_isMacBetaClient.Value;
		}
	}

	internal SyncClientInfo ClientInfo
	{
		get
		{
			if (m_clientInfo == null)
			{
				m_clientInfo = new SyncClientInfo
				{
					Version = UserAgentVersion,
					UserAgentType = UserAgentType,
					ReadCapabilities = SyncRestrictions.ParseCapabilities(this, HeaderType.XRestrictedReadCapabilities),
					WriteCapabilities = SyncRestrictions.ParseCapabilities(this, HeaderType.XRestrictedWriteCapabilities)
				};
			}
			return m_clientInfo;
		}
		set
		{
			m_clientInfo = value;
		}
	}

	public SyncPolicySettings PolicySettings
	{
		get
		{
			if (m_syncPolicySettings == null)
			{
				m_syncPolicySettings = SPContext.Current.Web.Site.WebApplication.SyncPolicySettings;
			}
			return m_syncPolicySettings;
		}
	}

	public Guid ClientMachineGuid => m_machineGuid;

	public Guid DomainMachineGuid => m_domainGuid;

	public SyncRestrictions SyncRestrictions { get; set; }

	public bool EmitPermissions => ClientInfo.ReadCapabilities.HasFlag(SyncRestrictedFeatures.Permissions);

	public string CurrentExternalSecurityStateToken
	{
		get
		{
			if (m_currentExternalSecurityStateToken == null && EmitPermissions && Web != null && Web.CurrentUser != null)
			{
				m_currentExternalSecurityStateToken = Web.CurrentUser.ExternalSecurityStateToken;
			}
			return m_currentExternalSecurityStateToken;
		}
	}

	internal ISet<int> GroupIdsForCurrentUser
	{
		get
		{
			if (m_groupIdsForCurrentUser == null && EmitPermissions && Web != null && Web.CurrentUser != null)
			{
				int[] allGroupIdsForCurrentUser = Web.GetAllGroupIdsForCurrentUser();
				m_groupIdsForCurrentUser = new HashSet<int>(allGroupIdsForCurrentUser);
				m_groupIdsForCurrentUser.Add(Web.CurrentUser.ID);
			}
			return m_groupIdsForCurrentUser;
		}
	}

	internal SPWeb Web
	{
		get
		{
			return m_web;
		}
		set
		{
			m_web = value;
		}
	}

	internal ThreadTracer PerformanceTracer { get; private set; }

	public bool EmitIrm => ClientInfo.WriteCapabilities.HasFlag(SyncRestrictedFeatures.Irm);

	internal SPEffectiveInformationRightsManagementSettings IrmSettings
	{
		get
		{
			if (!m_bIrmStateInitialized && EmitIrm && List.IrmEnabled && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(List.ParentWeb))
			{
				m_irmSettings = new SPEffectiveInformationRightsManagementSettings(List);
				if (List.IrmExpire)
				{
					DateTime documentLibraryProtectionExpireDate = m_irmSettings.DocumentLibraryProtectionExpireDate;
					if (documentLibraryProtectionExpireDate < DateTime.Today)
					{
						ULS.SendTraceTag(22377823u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Irm is enabled but protection is expired on {0}", documentLibraryProtectionExpireDate);
						m_irmSettings = null;
					}
				}
			}
			m_bIrmStateInitialized = true;
			return m_irmSettings;
		}
	}

	internal SPList List { get; set; }

	internal bool EmitFlatRecords
	{
		get
		{
			if (SyncUtils.ContainsHeaderValue(Headers, HeaderType.XResponseStructure, "Flat") && SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncClientRamp_oUB0L2lvY6A);
			}
			return false;
		}
	}

	internal SyncFeatures SyncFeatures
	{
		get
		{
			if (!m_syncFeatures.HasValue)
			{
				m_syncFeatures = SyncFeatures.None;
				string value = null;
				if (Headers.TryGetValue(HeaderType.XSyncFeatures, out value) && !string.IsNullOrEmpty(value))
				{
					ULS.SendTraceTag(24974219u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "X-SyncFeatures: {0}", value);
					int result = 0;
					if (!int.TryParse(value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
					{
						throw new FormatException("Invalid X-SyncFeatures value");
					}
					m_syncFeatures = (SyncFeatures)result;
				}
			}
			return m_syncFeatures.Value;
		}
	}

	internal bool EmitSharingLevel
	{
		get
		{
			if (!m_bEmitSharingLevel.HasValue)
			{
				m_bEmitSharingLevel = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmitSharingLevel) && SyncFeatures.HasFlag(SyncFeatures.SharingLevel);
			}
			return m_bEmitSharingLevel.Value;
		}
		set
		{
			m_bEmitSharingLevel = value;
		}
	}

	internal bool EmitSpecialFolders
	{
		get
		{
			if (!m_bEmitSpecialFolders.HasValue)
			{
				m_bEmitSpecialFolders = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmitSpecialFolders) && SyncFeatures.HasFlag(SyncFeatures.SpecialFolders);
			}
			return m_bEmitSpecialFolders.Value;
		}
	}

	internal bool EnableParsableFileEnumeration
	{
		get
		{
			if (SyncFeatures.HasFlag(SyncFeatures.ParsableFileEnumeration))
			{
				if (SPContext.Current != null)
				{
					return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableParsableFileEnumeration);
				}
				return false;
			}
			return false;
		}
	}

	internal bool EncodeUrls => SyncFeatures.HasFlag(SyncFeatures.EncodeUrls);

	internal bool IsFrequentUpdateDetected { get; set; }

	public SyncRequestContext(Dictionary<HeaderType, string> headers)
	{
		Headers = headers;
	}

	public SyncRequestContext(Dictionary<UriParameterType, string> uriParameters, Stream inputStream, SPWeb web, ThreadTracer threadTracer = null)
	{
		IncomingWebRequestContext incomingRequest = WebOperationContext.Current.IncomingRequest;
		HttpMethod = GetHttpMethod(incomingRequest.Method);
		UriParameters = uriParameters;
		QueryStrings = GetQueryStrings(incomingRequest.UriTemplateMatch.QueryParameters);
		Headers = GetHeaders(incomingRequest.Headers);
		InputStream = inputStream;
		UserAgent = incomingRequest.UserAgent;
		PerformanceTracer = threadTracer;
		m_machineGuid = ParseGuidFromHeader(Headers, HeaderType.ClientMachineId);
		m_domainGuid = ParseGuidFromHeader(Headers, HeaderType.MachineDomainInfo);
		m_web = web;
	}

	internal SyncRequestContext(Dictionary<UriParameterType, string> uriParameters, Stream inputStream, SPWeb web, HttpContextBase context, ThreadTracer threadTracer = null)
	{
		if (context != null)
		{
			HttpRequestBase request = context.Request;
			HttpMethod = GetHttpMethod(request.HttpMethod);
			UriParameters = uriParameters;
			QueryStrings = GetQueryStrings(request.QueryString);
			Headers = GetHeaders(request.Headers);
			InputStream = inputStream;
			UserAgent = request.UserAgent;
			PerformanceTracer = threadTracer;
			m_machineGuid = ParseGuidFromHeader(Headers, HeaderType.ClientMachineId);
			m_domainGuid = ParseGuidFromHeader(Headers, HeaderType.MachineDomainInfo);
			m_web = web;
			return;
		}
		ULS.SendTraceTag(36771858u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRequestContext: context is null.");
		throw new ClientSyncInternalServerErrorException("SyncRequestContext: context is null.");
	}

	internal static Guid ParseGuidFromHeader(Dictionary<HeaderType, string> headers, HeaderType eHeaderType)
	{
		Guid result = Guid.Empty;
		if (headers != null && headers.ContainsKey(eHeaderType))
		{
			Guid.TryParse(headers[eHeaderType].ToString(), out result);
		}
		return result;
	}

	internal static string GetRequestUrl()
	{
		return WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RequestUri.ToString();
	}

	internal static string GetHttpMethod()
	{
		return WebOperationContext.Current.IncomingRequest.Method;
	}

	private HTTPVerbType GetHttpMethod(string httpMethod)
	{
		if (string.IsNullOrWhiteSpace(httpMethod))
		{
			throw new ClientSyncInternalServerErrorException("SyncRequestContext: HTTP method is null.");
		}
		if (g_httpMethodMap.ContainsKey(httpMethod))
		{
			return g_httpMethodMap[httpMethod];
		}
		ULS.SendTraceTag(4485521u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestContext.GetHttpMethod: not supported HTTP method - {0}.", httpMethod);
		return HTTPVerbType.None;
	}

	protected Dictionary<QueryStringType, string> GetQueryStrings(NameValueCollection queryStrings)
	{
		Dictionary<QueryStringType, string> dictionary = new Dictionary<QueryStringType, string>();
		if (queryStrings != null && queryStrings.Count > 0)
		{
			string[] array = g_queryStringKeys;
			foreach (string text in array)
			{
				if (SyncUtils.ContainsKey(queryStrings, text))
				{
					string[] values = queryStrings.GetValues(text);
					if (values.Length > 1)
					{
						ULS.SendTraceTag(5837662u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncRequestContext.GetQueryStrings: duplicate queryString values=({0})", string.Join(",", values));
					}
					dictionary[GetQueryStringType(text)] = values.Last();
				}
			}
		}
		return dictionary;
	}

	protected Dictionary<HeaderType, string> GetHeaders(NameValueCollection headers)
	{
		Dictionary<HeaderType, string> dictionary = new Dictionary<HeaderType, string>();
		if (headers != null && headers.Count > 0)
		{
			string[] array = g_headerKeys;
			foreach (string text in array)
			{
				string value = headers[text];
				if (!string.IsNullOrWhiteSpace(value))
				{
					dictionary[GetHeaderType(text)] = value;
				}
			}
		}
		return dictionary;
	}

	private QueryStringType GetQueryStringType(string queryStringKey)
	{
		if (!string.IsNullOrWhiteSpace(queryStringKey) && g_queryStringMap.ContainsKey(queryStringKey))
		{
			return g_queryStringMap[queryStringKey];
		}
		return QueryStringType.None;
	}

	private HeaderType GetHeaderType(string headerKey)
	{
		if (!string.IsNullOrWhiteSpace(headerKey) && g_headerMap.ContainsKey(headerKey))
		{
			return g_headerMap[headerKey];
		}
		return HeaderType.None;
	}
}
