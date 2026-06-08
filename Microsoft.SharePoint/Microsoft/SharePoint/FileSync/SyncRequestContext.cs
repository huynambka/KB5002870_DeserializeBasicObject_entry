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

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033EC RID: 13292
	internal class SyncRequestContext
	{
		// Token: 0x1700A015 RID: 40981
		// (get) Token: 0x0601F0C5 RID: 127173 RVA: 0x00AB1114 File Offset: 0x00AAF314
		// (set) Token: 0x0601F0C6 RID: 127174 RVA: 0x00AB111C File Offset: 0x00AAF31C
		public SyncApiTelemetry ApiTelemetry { get; set; }

		// Token: 0x1700A016 RID: 40982
		// (get) Token: 0x0601F0C7 RID: 127175 RVA: 0x00AB1125 File Offset: 0x00AAF325
		// (set) Token: 0x0601F0C8 RID: 127176 RVA: 0x00AB112D File Offset: 0x00AAF32D
		public HTTPVerbType HttpMethod { get; private set; }

		// Token: 0x1700A017 RID: 40983
		// (get) Token: 0x0601F0C9 RID: 127177 RVA: 0x00AB1136 File Offset: 0x00AAF336
		// (set) Token: 0x0601F0CA RID: 127178 RVA: 0x00AB113E File Offset: 0x00AAF33E
		public Dictionary<UriParameterType, string> UriParameters { get; private set; }

		// Token: 0x1700A018 RID: 40984
		// (get) Token: 0x0601F0CB RID: 127179 RVA: 0x00AB1147 File Offset: 0x00AAF347
		// (set) Token: 0x0601F0CC RID: 127180 RVA: 0x00AB114F File Offset: 0x00AAF34F
		public Dictionary<HeaderType, string> Headers { get; private set; }

		// Token: 0x1700A019 RID: 40985
		// (get) Token: 0x0601F0CD RID: 127181 RVA: 0x00AB1158 File Offset: 0x00AAF358
		// (set) Token: 0x0601F0CE RID: 127182 RVA: 0x00AB1160 File Offset: 0x00AAF360
		public Dictionary<QueryStringType, string> QueryStrings { get; private set; }

		// Token: 0x1700A01A RID: 40986
		// (get) Token: 0x0601F0CF RID: 127183 RVA: 0x00AB1169 File Offset: 0x00AAF369
		// (set) Token: 0x0601F0D0 RID: 127184 RVA: 0x00AB1171 File Offset: 0x00AAF371
		public Stream InputStream { get; private set; }

		// Token: 0x1700A01B RID: 40987
		// (get) Token: 0x0601F0D1 RID: 127185 RVA: 0x00AB117A File Offset: 0x00AAF37A
		// (set) Token: 0x0601F0D2 RID: 127186 RVA: 0x00AB1184 File Offset: 0x00AAF384
		public string UserAgent
		{
			get
			{
				return this.m_userAgent;
			}
			private set
			{
				this.m_userAgent = value;
				this.m_userAgentVersion = null;
				this.m_userAgentType = SyncUserAgentType.Unknown;
				if (this.m_userAgent != null && this.m_userAgent.Contains("Microsoft SkyDriveSync"))
				{
					if (this.m_userAgent.Contains("Windows"))
					{
						this.m_userAgentType = SyncUserAgentType.SkyDriveSyncWindows;
					}
					else if (this.m_userAgent.Contains("Mac OS"))
					{
						this.m_userAgentType = SyncUserAgentType.SkyDriveSyncMacOS;
					}
					else
					{
						this.m_userAgentType = SyncUserAgentType.Unknown;
					}
					string[] array = this.m_userAgent.Split(new char[] { ' ' });
					foreach (string text in array)
					{
						try
						{
							this.m_userAgentVersion = new Version(text);
							break;
						}
						catch
						{
						}
					}
				}
			}
		}

		// Token: 0x1700A01C RID: 40988
		// (get) Token: 0x0601F0D3 RID: 127187 RVA: 0x00AB1258 File Offset: 0x00AAF458
		internal Version UserAgentVersion
		{
			get
			{
				return this.m_userAgentVersion;
			}
		}

		// Token: 0x1700A01D RID: 40989
		// (get) Token: 0x0601F0D4 RID: 127188 RVA: 0x00AB1260 File Offset: 0x00AAF460
		internal SyncUserAgentType UserAgentType
		{
			get
			{
				return this.m_userAgentType;
			}
		}

		// Token: 0x1700A01E RID: 40990
		// (get) Token: 0x0601F0D5 RID: 127189 RVA: 0x00AB1268 File Offset: 0x00AAF468
		internal bool IsMacBetaClient
		{
			get
			{
				if (this.m_isMacBetaClient == null)
				{
					this.m_isMacBetaClient = new bool?(SyncUtils.IsMacBetaClient(this.UserAgentVersion, this.UserAgentType));
				}
				return this.m_isMacBetaClient.Value;
			}
		}

		// Token: 0x1700A01F RID: 40991
		// (get) Token: 0x0601F0D6 RID: 127190 RVA: 0x00AB12A0 File Offset: 0x00AAF4A0
		// (set) Token: 0x0601F0D7 RID: 127191 RVA: 0x00AB12FC File Offset: 0x00AAF4FC
		internal SyncClientInfo ClientInfo
		{
			get
			{
				if (this.m_clientInfo == null)
				{
					this.m_clientInfo = new SyncClientInfo
					{
						Version = this.UserAgentVersion,
						UserAgentType = this.UserAgentType,
						ReadCapabilities = SyncRestrictions.ParseCapabilities(this, HeaderType.XRestrictedReadCapabilities),
						WriteCapabilities = SyncRestrictions.ParseCapabilities(this, HeaderType.XRestrictedWriteCapabilities)
					};
				}
				return this.m_clientInfo;
			}
			set
			{
				this.m_clientInfo = value;
			}
		}

		// Token: 0x1700A020 RID: 40992
		// (get) Token: 0x0601F0D8 RID: 127192 RVA: 0x00AB1305 File Offset: 0x00AAF505
		public SyncPolicySettings PolicySettings
		{
			get
			{
				if (this.m_syncPolicySettings == null)
				{
					this.m_syncPolicySettings = SPContext.Current.Web.Site.WebApplication.SyncPolicySettings;
				}
				return this.m_syncPolicySettings;
			}
		}

		// Token: 0x1700A021 RID: 40993
		// (get) Token: 0x0601F0D9 RID: 127193 RVA: 0x00AB133A File Offset: 0x00AAF53A
		public Guid ClientMachineGuid
		{
			get
			{
				return this.m_machineGuid;
			}
		}

		// Token: 0x1700A022 RID: 40994
		// (get) Token: 0x0601F0DA RID: 127194 RVA: 0x00AB1342 File Offset: 0x00AAF542
		public Guid DomainMachineGuid
		{
			get
			{
				return this.m_domainGuid;
			}
		}

		// Token: 0x0601F0DB RID: 127195 RVA: 0x00AB134C File Offset: 0x00AAF54C
		public SyncRequestContext(Dictionary<HeaderType, string> headers)
		{
			this.Headers = headers;
		}

		// Token: 0x0601F0DC RID: 127196 RVA: 0x00AB13A0 File Offset: 0x00AAF5A0
		public SyncRequestContext(Dictionary<UriParameterType, string> uriParameters, Stream inputStream, SPWeb web, ThreadTracer threadTracer = null)
		{
			IncomingWebRequestContext incomingRequest = WebOperationContext.Current.IncomingRequest;
			this.HttpMethod = this.GetHttpMethod(incomingRequest.Method);
			this.UriParameters = uriParameters;
			this.QueryStrings = this.GetQueryStrings(incomingRequest.UriTemplateMatch.QueryParameters);
			this.Headers = this.GetHeaders(incomingRequest.Headers);
			this.InputStream = inputStream;
			this.UserAgent = incomingRequest.UserAgent;
			this.PerformanceTracer = threadTracer;
			this.m_machineGuid = SyncRequestContext.ParseGuidFromHeader(this.Headers, HeaderType.ClientMachineId);
			this.m_domainGuid = SyncRequestContext.ParseGuidFromHeader(this.Headers, HeaderType.MachineDomainInfo);
			this.m_web = web;
		}

		// Token: 0x0601F0DD RID: 127197 RVA: 0x00AB1484 File Offset: 0x00AAF684
		internal SyncRequestContext(Dictionary<UriParameterType, string> uriParameters, Stream inputStream, SPWeb web, HttpContextBase context, ThreadTracer threadTracer = null)
		{
			if (context != null)
			{
				HttpRequestBase request = context.Request;
				this.HttpMethod = this.GetHttpMethod(request.HttpMethod);
				this.UriParameters = uriParameters;
				this.QueryStrings = this.GetQueryStrings(request.QueryString);
				this.Headers = this.GetHeaders(request.Headers);
				this.InputStream = inputStream;
				this.UserAgent = request.UserAgent;
				this.PerformanceTracer = threadTracer;
				this.m_machineGuid = SyncRequestContext.ParseGuidFromHeader(this.Headers, HeaderType.ClientMachineId);
				this.m_domainGuid = SyncRequestContext.ParseGuidFromHeader(this.Headers, HeaderType.MachineDomainInfo);
				this.m_web = web;
				return;
			}
			ULS.SendTraceTag(36771858U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "SyncRequestContext: context is null.");
			throw new ClientSyncInternalServerErrorException("SyncRequestContext: context is null.");
		}

		// Token: 0x0601F0DE RID: 127198 RVA: 0x00AB1588 File Offset: 0x00AAF788
		internal static Guid ParseGuidFromHeader(Dictionary<HeaderType, string> headers, HeaderType eHeaderType)
		{
			Guid empty = Guid.Empty;
			if (headers != null && headers.ContainsKey(eHeaderType))
			{
				Guid.TryParse(headers[eHeaderType].ToString(), out empty);
			}
			return empty;
		}

		// Token: 0x0601F0DF RID: 127199 RVA: 0x00AB15BC File Offset: 0x00AAF7BC
		internal static string GetRequestUrl()
		{
			return WebOperationContext.Current.IncomingRequest.UriTemplateMatch.RequestUri.ToString();
		}

		// Token: 0x0601F0E0 RID: 127200 RVA: 0x00AB15D7 File Offset: 0x00AAF7D7
		internal static string GetHttpMethod()
		{
			return WebOperationContext.Current.IncomingRequest.Method;
		}

		// Token: 0x0601F0E1 RID: 127201 RVA: 0x00AB15E8 File Offset: 0x00AAF7E8
		private HTTPVerbType GetHttpMethod(string httpMethod)
		{
			if (string.IsNullOrWhiteSpace(httpMethod))
			{
				throw new ClientSyncInternalServerErrorException("SyncRequestContext: HTTP method is null.");
			}
			if (SyncRequestContext.g_httpMethodMap.ContainsKey(httpMethod))
			{
				return SyncRequestContext.g_httpMethodMap[httpMethod];
			}
			ULS.SendTraceTag(4485521U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "SyncRequestContext.GetHttpMethod: not supported HTTP method - {0}.", new object[] { httpMethod });
			return HTTPVerbType.None;
		}

		// Token: 0x0601F0E2 RID: 127202 RVA: 0x00AB1644 File Offset: 0x00AAF844
		protected Dictionary<QueryStringType, string> GetQueryStrings(NameValueCollection queryStrings)
		{
			Dictionary<QueryStringType, string> dictionary = new Dictionary<QueryStringType, string>();
			if (queryStrings != null && queryStrings.Count > 0)
			{
				foreach (string text in SyncRequestContext.g_queryStringKeys)
				{
					if (SyncUtils.ContainsKey(queryStrings, text))
					{
						string[] values = queryStrings.GetValues(text);
						if (values.Length > 1)
						{
							ULS.SendTraceTag(5837662U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Monitorable, "SyncRequestContext.GetQueryStrings: duplicate queryString values=({0})", new object[] { string.Join(",", values) });
						}
						dictionary[this.GetQueryStringType(text)] = values.Last<string>();
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601F0E3 RID: 127203 RVA: 0x00AB16DC File Offset: 0x00AAF8DC
		protected Dictionary<HeaderType, string> GetHeaders(NameValueCollection headers)
		{
			Dictionary<HeaderType, string> dictionary = new Dictionary<HeaderType, string>();
			if (headers != null && headers.Count > 0)
			{
				foreach (string text in SyncRequestContext.g_headerKeys)
				{
					string text2 = headers[text];
					if (!string.IsNullOrWhiteSpace(text2))
					{
						dictionary[this.GetHeaderType(text)] = text2;
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601F0E4 RID: 127204 RVA: 0x00AB1737 File Offset: 0x00AAF937
		private QueryStringType GetQueryStringType(string queryStringKey)
		{
			if (!string.IsNullOrWhiteSpace(queryStringKey) && SyncRequestContext.g_queryStringMap.ContainsKey(queryStringKey))
			{
				return SyncRequestContext.g_queryStringMap[queryStringKey];
			}
			return QueryStringType.None;
		}

		// Token: 0x0601F0E5 RID: 127205 RVA: 0x00AB175B File Offset: 0x00AAF95B
		private HeaderType GetHeaderType(string headerKey)
		{
			if (!string.IsNullOrWhiteSpace(headerKey) && SyncRequestContext.g_headerMap.ContainsKey(headerKey))
			{
				return SyncRequestContext.g_headerMap[headerKey];
			}
			return HeaderType.None;
		}

		// Token: 0x1700A023 RID: 40995
		// (get) Token: 0x0601F0E6 RID: 127206 RVA: 0x00AB177F File Offset: 0x00AAF97F
		// (set) Token: 0x0601F0E7 RID: 127207 RVA: 0x00AB1787 File Offset: 0x00AAF987
		public SyncRestrictions SyncRestrictions { get; set; }

		// Token: 0x1700A024 RID: 40996
		// (get) Token: 0x0601F0E8 RID: 127208 RVA: 0x00AB1790 File Offset: 0x00AAF990
		public bool EmitPermissions
		{
			get
			{
				return this.ClientInfo.ReadCapabilities.HasFlag(SyncRestrictedFeatures.Permissions);
			}
		}

		// Token: 0x1700A025 RID: 40997
		// (get) Token: 0x0601F0E9 RID: 127209 RVA: 0x00AB17B4 File Offset: 0x00AAF9B4
		public string CurrentExternalSecurityStateToken
		{
			get
			{
				if (this.m_currentExternalSecurityStateToken == null && this.EmitPermissions && this.Web != null && this.Web.CurrentUser != null)
				{
					this.m_currentExternalSecurityStateToken = this.Web.CurrentUser.ExternalSecurityStateToken;
				}
				return this.m_currentExternalSecurityStateToken;
			}
		}

		// Token: 0x1700A026 RID: 40998
		// (get) Token: 0x0601F0EA RID: 127210 RVA: 0x00AB1804 File Offset: 0x00AAFA04
		internal ISet<int> GroupIdsForCurrentUser
		{
			get
			{
				if (this.m_groupIdsForCurrentUser == null && this.EmitPermissions && this.Web != null && this.Web.CurrentUser != null)
				{
					int[] allGroupIdsForCurrentUser = this.Web.GetAllGroupIdsForCurrentUser();
					this.m_groupIdsForCurrentUser = new HashSet<int>(allGroupIdsForCurrentUser);
					this.m_groupIdsForCurrentUser.Add(this.Web.CurrentUser.ID);
				}
				return this.m_groupIdsForCurrentUser;
			}
		}

		// Token: 0x1700A027 RID: 40999
		// (get) Token: 0x0601F0EB RID: 127211 RVA: 0x00AB1870 File Offset: 0x00AAFA70
		// (set) Token: 0x0601F0EC RID: 127212 RVA: 0x00AB1878 File Offset: 0x00AAFA78
		internal SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				this.m_web = value;
			}
		}

		// Token: 0x1700A028 RID: 41000
		// (get) Token: 0x0601F0ED RID: 127213 RVA: 0x00AB1881 File Offset: 0x00AAFA81
		// (set) Token: 0x0601F0EE RID: 127214 RVA: 0x00AB1889 File Offset: 0x00AAFA89
		internal ThreadTracer PerformanceTracer { get; private set; }

		// Token: 0x1700A029 RID: 41001
		// (get) Token: 0x0601F0EF RID: 127215 RVA: 0x00AB1892 File Offset: 0x00AAFA92
		public bool EmitIrm
		{
			get
			{
				return this.ClientInfo.WriteCapabilities.HasFlag(SyncRestrictedFeatures.Irm);
			}
		}

		// Token: 0x1700A02A RID: 41002
		// (get) Token: 0x0601F0F0 RID: 127216 RVA: 0x00AB18B0 File Offset: 0x00AAFAB0
		internal SPEffectiveInformationRightsManagementSettings IrmSettings
		{
			get
			{
				if (!this.m_bIrmStateInitialized && this.EmitIrm && this.List.IrmEnabled && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(this.List.ParentWeb))
				{
					this.m_irmSettings = new SPEffectiveInformationRightsManagementSettings(this.List);
					if (this.List.IrmExpire)
					{
						DateTime documentLibraryProtectionExpireDate = this.m_irmSettings.DocumentLibraryProtectionExpireDate;
						if (documentLibraryProtectionExpireDate < DateTime.Today)
						{
							ULS.SendTraceTag(22377823U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "Irm is enabled but protection is expired on {0}", new object[] { documentLibraryProtectionExpireDate });
							this.m_irmSettings = null;
						}
					}
				}
				this.m_bIrmStateInitialized = true;
				return this.m_irmSettings;
			}
		}

		// Token: 0x1700A02B RID: 41003
		// (get) Token: 0x0601F0F1 RID: 127217 RVA: 0x00AB1964 File Offset: 0x00AAFB64
		// (set) Token: 0x0601F0F2 RID: 127218 RVA: 0x00AB196C File Offset: 0x00AAFB6C
		internal SPList List { get; set; }

		// Token: 0x1700A02C RID: 41004
		// (get) Token: 0x0601F0F3 RID: 127219 RVA: 0x00AB1975 File Offset: 0x00AAFB75
		internal bool EmitFlatRecords
		{
			get
			{
				return SyncUtils.ContainsHeaderValue(this.Headers, HeaderType.XResponseStructure, "Flat") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableSkySyncClientRamp_oUB0L2lvY6A);
			}
		}

		// Token: 0x1700A02D RID: 41005
		// (get) Token: 0x0601F0F4 RID: 127220 RVA: 0x00AB19A4 File Offset: 0x00AAFBA4
		internal SyncFeatures SyncFeatures
		{
			get
			{
				if (this.m_syncFeatures == null)
				{
					this.m_syncFeatures = new SyncFeatures?(SyncFeatures.None);
					string text = null;
					if (this.Headers.TryGetValue(HeaderType.XSyncFeatures, out text) && !string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(24974219U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Medium, "X-SyncFeatures: {0}", new object[] { text });
						int num = 0;
						if (!int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out num))
						{
							throw new FormatException("Invalid X-SyncFeatures value");
						}
						this.m_syncFeatures = new SyncFeatures?((SyncFeatures)num);
					}
				}
				return this.m_syncFeatures.Value;
			}
		}

		// Token: 0x1700A02E RID: 41006
		// (get) Token: 0x0601F0F5 RID: 127221 RVA: 0x00AB1A40 File Offset: 0x00AAFC40
		// (set) Token: 0x0601F0F6 RID: 127222 RVA: 0x00AB1AA1 File Offset: 0x00AAFCA1
		internal bool EmitSharingLevel
		{
			get
			{
				if (this.m_bEmitSharingLevel == null)
				{
					this.m_bEmitSharingLevel = new bool?(SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmitSharingLevel) && this.SyncFeatures.HasFlag(SyncFeatures.SharingLevel));
				}
				return this.m_bEmitSharingLevel.Value;
			}
			set
			{
				this.m_bEmitSharingLevel = new bool?(value);
			}
		}

		// Token: 0x1700A02F RID: 41007
		// (get) Token: 0x0601F0F7 RID: 127223 RVA: 0x00AB1AB0 File Offset: 0x00AAFCB0
		internal bool EmitSpecialFolders
		{
			get
			{
				if (this.m_bEmitSpecialFolders == null)
				{
					this.m_bEmitSpecialFolders = new bool?(SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmitSpecialFolders) && this.SyncFeatures.HasFlag(SyncFeatures.SpecialFolders));
				}
				return this.m_bEmitSpecialFolders.Value;
			}
		}

		// Token: 0x1700A030 RID: 41008
		// (get) Token: 0x0601F0F8 RID: 127224 RVA: 0x00AB1B11 File Offset: 0x00AAFD11
		internal bool EnableParsableFileEnumeration
		{
			get
			{
				return this.SyncFeatures.HasFlag(SyncFeatures.ParsableFileEnumeration) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnableParsableFileEnumeration);
			}
		}

		// Token: 0x1700A031 RID: 41009
		// (get) Token: 0x0601F0F9 RID: 127225 RVA: 0x00AB1B45 File Offset: 0x00AAFD45
		internal bool EncodeUrls
		{
			get
			{
				return this.SyncFeatures.HasFlag(SyncFeatures.EncodeUrls);
			}
		}

		// Token: 0x1700A032 RID: 41010
		// (get) Token: 0x0601F0FA RID: 127226 RVA: 0x00AB1B5E File Offset: 0x00AAFD5E
		// (set) Token: 0x0601F0FB RID: 127227 RVA: 0x00AB1B66 File Offset: 0x00AAFD66
		internal bool IsFrequentUpdateDetected { get; set; }

		// Token: 0x040199B7 RID: 104887
		private const string c_SkyDriveSyncUserAgent = "Microsoft SkyDriveSync";

		// Token: 0x040199B8 RID: 104888
		private const string c_MacUserAgent = "Mac OS";

		// Token: 0x040199B9 RID: 104889
		private const string c_WinowsUserAgent = "Windows";

		// Token: 0x040199BA RID: 104890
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

		// Token: 0x040199BB RID: 104891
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

		// Token: 0x040199BC RID: 104892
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

		// Token: 0x040199BD RID: 104893
		private static string[] g_queryStringKeys = new string[]
		{
			"View", "Depth", "Web3s.paging", "Filter", "InlineBlobs", "MaxItemCount", "SyncToken", "Web3s.Expand", "Verify", "FoldersOnly",
			"@ResourceName"
		};

		// Token: 0x040199BE RID: 104894
		private static string[] g_headerKeys = new string[]
		{
			"Accept", "Content-Type", "Content-Length", "Content-Range", "If-Match", "X-SyncOptions", "X-RequestStats", "X-CustomIdentity", "BITS-Packet-Type", "BITS-Supported-Protocols",
			"BITS-Session-Id", "BITS-Received-Content-Range", "X-EnableDeleteAllSubscriptions", "X-SubscriptionIdToNotNotify", "X-ForceRecalculateHash", "X-RestrictedReadCapabilities", "X-RestrictedWriteCapabilities", "X-MachineDomainInfo", "X-MachineId", "X-FileSize",
			"X-WNSDiagnostics", "X-ThrottlingState", "X-SyncVerificationThrottlingState", "X-ThrottlingOverride", "X-SyncVerificationThrottlingOverride", "X-ItemThrottlingState", "X-ItemThrottlingOverride", "X-FileThrottlingSupportedExtensions", "X-ResponseStructure", "Application",
			"X-SyncFeatures"
		};

		// Token: 0x040199BF RID: 104895
		private string m_userAgent;

		// Token: 0x040199C0 RID: 104896
		private Version m_userAgentVersion;

		// Token: 0x040199C1 RID: 104897
		private SyncUserAgentType m_userAgentType;

		// Token: 0x040199C2 RID: 104898
		private bool? m_isMacBetaClient = null;

		// Token: 0x040199C3 RID: 104899
		private SyncPolicySettings m_syncPolicySettings;

		// Token: 0x040199C4 RID: 104900
		private SyncClientInfo m_clientInfo;

		// Token: 0x040199C5 RID: 104901
		private Guid m_machineGuid = Guid.Empty;

		// Token: 0x040199C6 RID: 104902
		private Guid m_domainGuid = Guid.Empty;

		// Token: 0x040199C7 RID: 104903
		private string m_currentExternalSecurityStateToken;

		// Token: 0x040199C8 RID: 104904
		private ISet<int> m_groupIdsForCurrentUser;

		// Token: 0x040199C9 RID: 104905
		private SPWeb m_web;

		// Token: 0x040199CA RID: 104906
		private SPEffectiveInformationRightsManagementSettings m_irmSettings;

		// Token: 0x040199CB RID: 104907
		private bool m_bIrmStateInitialized;

		// Token: 0x040199CC RID: 104908
		private SyncFeatures? m_syncFeatures;

		// Token: 0x040199CD RID: 104909
		private bool? m_bEmitSharingLevel = null;

		// Token: 0x040199CE RID: 104910
		private bool? m_bEmitSpecialFolders = null;
	}
}
