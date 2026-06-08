using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001728 RID: 5928
	internal class SPWebProxyContext : IDisposable
	{
		// Token: 0x17004B9D RID: 19357
		// (get) Token: 0x0600F52B RID: 62763 RVA: 0x005FD1FF File Offset: 0x005FB3FF
		internal SPWebRequestInfo RequestInfo
		{
			get
			{
				return this.m_requestInfo;
			}
		}

		// Token: 0x17004B9E RID: 19358
		// (get) Token: 0x0600F52C RID: 62764 RVA: 0x005FD207 File Offset: 0x005FB407
		internal SPWebResponseInfo ResponseInfo
		{
			get
			{
				return this.m_responseInfo;
			}
		}

		// Token: 0x17004B9F RID: 19359
		// (get) Token: 0x0600F52D RID: 62765 RVA: 0x005FD20F File Offset: 0x005FB40F
		// (set) Token: 0x0600F52E RID: 62766 RVA: 0x005FD217 File Offset: 0x005FB417
		internal HttpWebRequest EndpointRequest
		{
			get
			{
				return this.m_endpointRequest;
			}
			set
			{
				this.m_endpointRequest = value;
			}
		}

		// Token: 0x17004BA0 RID: 19360
		// (get) Token: 0x0600F52F RID: 62767 RVA: 0x005FD220 File Offset: 0x005FB420
		// (set) Token: 0x0600F530 RID: 62768 RVA: 0x005FD228 File Offset: 0x005FB428
		internal HttpWebResponse EndpointResponse
		{
			get
			{
				return this.m_endpointResponse;
			}
			set
			{
				this.m_endpointResponse = value;
			}
		}

		// Token: 0x17004BA1 RID: 19361
		// (get) Token: 0x0600F531 RID: 62769 RVA: 0x005FD231 File Offset: 0x005FB431
		// (set) Token: 0x0600F532 RID: 62770 RVA: 0x005FD239 File Offset: 0x005FB439
		internal string OriginalForwardedFor
		{
			get
			{
				return this.m_originalForwardedFor;
			}
			set
			{
				this.m_originalForwardedFor = value;
			}
		}

		// Token: 0x17004BA2 RID: 19362
		// (get) Token: 0x0600F533 RID: 62771 RVA: 0x005FD242 File Offset: 0x005FB442
		// (set) Token: 0x0600F534 RID: 62772 RVA: 0x005FD24A File Offset: 0x005FB44A
		internal string OriginalXFdClientIp
		{
			get
			{
				return this.m_originalXFdClientIp;
			}
			set
			{
				this.m_originalXFdClientIp = value;
			}
		}

		// Token: 0x17004BA3 RID: 19363
		// (get) Token: 0x0600F535 RID: 62773 RVA: 0x005FD253 File Offset: 0x005FB453
		internal SPContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x17004BA4 RID: 19364
		// (get) Token: 0x0600F536 RID: 62774 RVA: 0x005FD25B File Offset: 0x005FB45B
		internal SPServiceContext ServiceContext
		{
			get
			{
				return this.m_serviceContext;
			}
		}

		// Token: 0x17004BA5 RID: 19365
		// (get) Token: 0x0600F537 RID: 62775 RVA: 0x005FD263 File Offset: 0x005FB463
		internal SPAppRequestContext AppRequestContext
		{
			get
			{
				return this.m_appRequestContext;
			}
		}

		// Token: 0x17004BA6 RID: 19366
		// (get) Token: 0x0600F538 RID: 62776 RVA: 0x005FD26B File Offset: 0x005FB46B
		internal string AppId
		{
			get
			{
				return this.m_appId;
			}
		}

		// Token: 0x17004BA7 RID: 19367
		// (get) Token: 0x0600F539 RID: 62777 RVA: 0x005FD273 File Offset: 0x005FB473
		internal bool CanBeUsed
		{
			get
			{
				return this.m_canBeUsed;
			}
		}

		// Token: 0x17004BA8 RID: 19368
		// (get) Token: 0x0600F53A RID: 62778 RVA: 0x005FD27B File Offset: 0x005FB47B
		internal SPWebProxyConfig Config
		{
			get
			{
				return SPWebProxyContext.s_config;
			}
		}

		// Token: 0x0600F53B RID: 62779 RVA: 0x005FD284 File Offset: 0x005FB484
		internal SPWebProxyContext(SPWebRequestInfo requestInfo)
		{
			if (requestInfo == null)
			{
				throw new ArgumentNullException("requestInfo");
			}
			this.EnsureStaticObjects();
			this.m_requestInfo = requestInfo;
			this.m_responseInfo = new SPWebResponseInfo();
			this.m_context = SPContext.Current;
			this.m_serviceContext = SPServiceContext.Current;
			this.m_appRequestContext = SPAppRequestContext.Current;
			if (this.m_appRequestContext != null)
			{
				this.m_appId = this.AppRequestContext.AppIdentifier;
			}
			this.m_canBeUsed = this.CheckRestrictions();
		}

		// Token: 0x0600F53C RID: 62780 RVA: 0x005FD304 File Offset: 0x005FB504
		private void EnsureStaticObjects()
		{
			if (!this.AreStaticObjectsInitialized)
			{
				lock (SPWebProxyContext.s_concurrentAccess)
				{
					if (!this.AreStaticObjectsInitialized)
					{
						SPWebProxyContext.s_config = SPWebProxyConfig.Current;
						SPWebProxyContext.s_appActiveRequestDictionary = new Dictionary<string, int>();
					}
				}
			}
		}

		// Token: 0x17004BA9 RID: 19369
		// (get) Token: 0x0600F53D RID: 62781 RVA: 0x005FD364 File Offset: 0x005FB564
		private bool AreStaticObjectsInitialized
		{
			get
			{
				return SPWebProxyContext.s_config != null;
			}
		}

		// Token: 0x0600F53E RID: 62782 RVA: 0x005FD371 File Offset: 0x005FB571
		private bool CheckRestrictions()
		{
			return this.CheckSchemePortRestrictions() && this.CheckSessionRestrictions() && this.CheckAppContextRestrictions() && this.CheckEndpointRestrictions() && this.CheckThrottlingRestrictions();
		}

		// Token: 0x0600F53F RID: 62783 RVA: 0x005FD39C File Offset: 0x005FB59C
		private bool CheckSchemePortRestrictions()
		{
			Uri uri = new Uri(this.m_requestInfo.Url);
			string text = uri.Scheme.ToUpperInvariant();
			if (uri.Port == 80 && text.Equals("HTTP"))
			{
				return true;
			}
			if (uri.Port == 443 && text.Equals("HTTPS"))
			{
				return true;
			}
			if (7000 <= uri.Port && uri.Port <= 10000 && (text.Equals("HTTP") || text.Equals("HTTPS")))
			{
				return true;
			}
			this.m_responseInfo.StatusCode = 403;
			this.m_responseInfo.Body = SPResource.GetString("WebProxySchemePortCombinationNotSupported", new object[0]);
			ULS.SendTraceTag(1978634U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Scheme-port combination ({0}-{1}) not supported. Returning status {2}.", new object[]
			{
				text,
				uri.Port,
				this.m_responseInfo.StatusCode
			});
			return false;
		}

		// Token: 0x0600F540 RID: 62784 RVA: 0x005FD4A0 File Offset: 0x005FB6A0
		private bool CheckSessionRestrictions()
		{
			if (SPUtilityInternal.IsUserAuthenticated)
			{
				return true;
			}
			this.m_responseInfo.StatusCode = 401;
			this.m_responseInfo.Body = SPResource.GetString("WebProxyAnonymousAccessNotAllowed", new object[0]);
			ULS.SendTraceTag(1978635U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Anonymous access not allowed. Returning status {0}.", new object[] { this.m_responseInfo.StatusCode });
			return false;
		}

		// Token: 0x0600F541 RID: 62785 RVA: 0x005FD514 File Offset: 0x005FB714
		private bool CheckAppContextRestrictions()
		{
			if (!string.IsNullOrEmpty(this.m_appId))
			{
				return true;
			}
			this.m_responseInfo.StatusCode = 403;
			this.m_responseInfo.Body = SPResource.GetString("WebProxyCallsWithoutAppContextNotAllowed", new object[0]);
			ULS.SendTraceTag(1978636U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Calls without an app context are not allowed. Returning status {0}.", new object[] { this.m_responseInfo.StatusCode });
			return false;
		}

		// Token: 0x0600F542 RID: 62786 RVA: 0x005FD590 File Offset: 0x005FB790
		private bool CheckEndpointRestrictions()
		{
			SPWeb web = this.m_context.Web;
			SPAppInstance appInstanceForAppWeb = SPAppCatalog.GetAppInstanceForAppWeb(web);
			SPAppManifest appManifest = appInstanceForAppWeb.App.GetAppManifest(web);
			List<Uri> list = appManifest.RemoteEndpoints;
			if (appInstanceForAppWeb.RemoteAppUrl != null)
			{
				if (list == null)
				{
					list = new List<Uri>();
				}
				list.Add(appInstanceForAppWeb.RemoteAppUrl);
			}
			if (list != null && !string.IsNullOrWhiteSpace(this.m_requestInfo.Url))
			{
				Uri uri = new Uri(this.m_requestInfo.Url);
				foreach (Uri uri2 in list)
				{
					string scheme = uri2.Scheme;
					string scheme2 = uri.Scheme;
					bool flag = !string.IsNullOrWhiteSpace(scheme) && !string.IsNullOrWhiteSpace(scheme2) && scheme.Equals(scheme2, StringComparison.OrdinalIgnoreCase);
					string host = uri2.Host;
					string host2 = uri.Host;
					bool flag2 = !string.IsNullOrWhiteSpace(host) && !string.IsNullOrWhiteSpace(host2) && host.Equals(host2, StringComparison.OrdinalIgnoreCase);
					if (flag && flag2 && uri2.Port == uri.Port)
					{
						return true;
					}
				}
			}
			this.m_responseInfo.StatusCode = 403;
			this.m_responseInfo.Body = SPResource.GetString("WebProxyUrlNotDeclared", new object[0]);
			ULS.SendTraceTag(1978638U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] The requested URL is not declared in the app manifest. Returning status {0}.", new object[] { this.m_responseInfo.StatusCode });
			return false;
		}

		// Token: 0x0600F543 RID: 62787 RVA: 0x005FD73C File Offset: 0x005FB93C
		private bool CheckThrottlingRestrictions()
		{
			int num = -1;
			int num2 = -1;
			lock (SPWebProxyContext.s_concurrentAccess)
			{
				if (SPWebProxyContext.s_totalActiveRequestCount < SPWebProxyContext.s_config.MaxActiveRequestCountPerFrontEnd)
				{
					num = ++SPWebProxyContext.s_totalActiveRequestCount;
					this.m_isTotalActiveRequestCountIncremented = true;
				}
				if (SPWebProxyContext.s_appActiveRequestDictionary.TryGetValue(this.m_appId, out num2))
				{
					if (num2 < SPWebProxyContext.s_config.MaxActiveRequestCountPerAppPerFrontEnd)
					{
						num2 = (SPWebProxyContext.s_appActiveRequestDictionary[this.m_appId] = num2 + 1);
						this.m_isAppActiveRequestCountIncremented = true;
					}
				}
				else
				{
					num2 = 1;
					SPWebProxyContext.s_appActiveRequestDictionary.Add(this.m_appId, num2);
					this.m_isAppActiveRequestCountIncremented = true;
				}
			}
			if (!this.m_isTotalActiveRequestCountIncremented)
			{
				this.m_responseInfo.StatusCode = 403;
				this.m_responseInfo.Body = SPResource.GetString("WebProxyExceedsTotalActiveRequestCount", new object[0]);
				ULS.SendTraceTag(1978639U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Exceeds the total active requests per WFE ({0}). Returning status {1}.", new object[]
				{
					SPWebProxyContext.s_config.MaxActiveRequestCountPerFrontEnd,
					this.m_responseInfo.StatusCode
				});
				return false;
			}
			if (!this.m_isAppActiveRequestCountIncremented)
			{
				this.m_responseInfo.StatusCode = 403;
				this.m_responseInfo.Body = SPResource.GetString("WebProxyExceedsAppActiveRequestCount", new object[0]);
				ULS.SendTraceTag(1978640U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "[WebProxy] Exceeds the active requests per APP ({0}). Returning status {1}.", new object[]
				{
					SPWebProxyContext.s_config.MaxActiveRequestCountPerAppPerFrontEnd,
					this.m_responseInfo.StatusCode
				});
				return false;
			}
			ULS.SendTraceTag(1978642U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Passed throttling - newTotalActiveRequestCount={0}, newAppActiveRequestCount={1}", new object[] { num, num2 });
			return true;
		}

		// Token: 0x0600F544 RID: 62788 RVA: 0x005FD928 File Offset: 0x005FBB28
		public void Dispose()
		{
			if (!this.m_isDisposed)
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x0600F545 RID: 62789 RVA: 0x005FD940 File Offset: 0x005FBB40
		protected virtual void Dispose(bool disposing)
		{
			this.m_canBeUsed = false;
			this.m_isDisposed = true;
			int num = -1;
			int num2 = -1;
			lock (SPWebProxyContext.s_concurrentAccess)
			{
				if (this.m_isTotalActiveRequestCountIncremented)
				{
					num = --SPWebProxyContext.s_totalActiveRequestCount;
					this.m_isTotalActiveRequestCountIncremented = false;
				}
				if (this.m_isAppActiveRequestCountIncremented)
				{
					num2 = SPWebProxyContext.s_appActiveRequestDictionary[this.m_appId] - 1;
					if (num2 > 0)
					{
						SPWebProxyContext.s_appActiveRequestDictionary[this.AppId] = num2;
					}
					else
					{
						SPWebProxyContext.s_appActiveRequestDictionary.Remove(this.m_appId);
					}
					this.m_isAppActiveRequestCountIncremented = false;
				}
			}
			ULS.SendTraceTag(1978646U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "[WebProxy] Context 0x{0:x} is disposed of - newTotalActiveRequestCount={1}, newAppActiveRequestCount={2}", new object[]
			{
				this.GetHashCode(),
				num,
				num2
			});
		}

		// Token: 0x0400982E RID: 38958
		private static readonly object s_concurrentAccess = new object();

		// Token: 0x0400982F RID: 38959
		private static SPWebProxyConfig s_config;

		// Token: 0x04009830 RID: 38960
		private static int s_totalActiveRequestCount;

		// Token: 0x04009831 RID: 38961
		private static Dictionary<string, int> s_appActiveRequestDictionary;

		// Token: 0x04009832 RID: 38962
		private bool m_isTotalActiveRequestCountIncremented;

		// Token: 0x04009833 RID: 38963
		private bool m_isAppActiveRequestCountIncremented;

		// Token: 0x04009834 RID: 38964
		private readonly SPWebRequestInfo m_requestInfo;

		// Token: 0x04009835 RID: 38965
		private readonly SPWebResponseInfo m_responseInfo;

		// Token: 0x04009836 RID: 38966
		private HttpWebRequest m_endpointRequest;

		// Token: 0x04009837 RID: 38967
		private HttpWebResponse m_endpointResponse;

		// Token: 0x04009838 RID: 38968
		private string m_originalForwardedFor;

		// Token: 0x04009839 RID: 38969
		private string m_originalXFdClientIp;

		// Token: 0x0400983A RID: 38970
		private readonly SPContext m_context;

		// Token: 0x0400983B RID: 38971
		private readonly SPServiceContext m_serviceContext;

		// Token: 0x0400983C RID: 38972
		private readonly SPAppRequestContext m_appRequestContext;

		// Token: 0x0400983D RID: 38973
		private readonly string m_appId;

		// Token: 0x0400983E RID: 38974
		private bool m_canBeUsed;

		// Token: 0x0400983F RID: 38975
		private bool m_isDisposed;
	}
}
