using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Cobalt;
using Cobalt.PerformanceTracing;
using Microsoft.Office.Audit;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.AzureTelemetry;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Diagnostics.Service;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Client
{
	// Token: 0x020012ED RID: 4845
	internal sealed class SPClientServiceHost : ClientServiceHost
	{
		// Token: 0x17003985 RID: 14725
		// (get) Token: 0x0600BF78 RID: 49016 RVA: 0x004D52D1 File Offset: 0x004D34D1
		internal Guid RequestId
		{
			get
			{
				return this.m_requestId;
			}
		}

		// Token: 0x17003986 RID: 14726
		// (get) Token: 0x0600BF79 RID: 49017 RVA: 0x004D52D9 File Offset: 0x004D34D9
		internal bool UsageMonitorEnabled
		{
			get
			{
				return this.m_usageMonitorEnabled;
			}
		}

		// Token: 0x0600BF7A RID: 49018 RVA: 0x004D52E4 File Offset: 0x004D34E4
		public SPClientServiceHost()
		{
			this.m_settings = new ClientCallableSettings();
			this.m_actions = new List<SPClientServiceActionUsageEntry>();
		}

		// Token: 0x0600BF7B RID: 49019 RVA: 0x004D533C File Offset: 0x004D353C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetUserID()
		{
			if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.CurrentUser == null)
			{
				return null;
			}
			return SPContext.Current.Web.CurrentUser.LoginName;
		}

		// Token: 0x0600BF7C RID: 49020 RVA: 0x004D5385 File Offset: 0x004D3585
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetInstallPath()
		{
			return SPUtility.GetCurrentGenericSetupPath("CompMgr");
		}

		// Token: 0x0600BF7D RID: 49021 RVA: 0x004D5394 File Offset: 0x004D3594
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetCookie()
		{
			if (SPContext.Current == null || SPContext.Current.HttpRequestContext == null || SPContext.Current.HttpRequestContext.Request == null)
			{
				return null;
			}
			HttpRequest request = SPContext.Current.HttpRequestContext.Request;
			HttpCookie httpCookie = request.Cookies["srr"];
			if (httpCookie != null)
			{
				return httpCookie.Value;
			}
			return "unknown";
		}

		// Token: 0x0600BF7E RID: 49022 RVA: 0x004D53F8 File Offset: 0x004D35F8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetTenant()
		{
			if (SPContext.Current == null || SPContext.Current.Web == null)
			{
				return null;
			}
			return SPContext.Current.Web.Url;
		}

		// Token: 0x0600BF7F RID: 49023 RVA: 0x004D542C File Offset: 0x004D362C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetThumbprint()
		{
			return SPFarm.Local.InitializationSettings.GetValueOrDefault<string>("Security_CloudVaultCertThumbprint", null);
		}

		// Token: 0x0600BF80 RID: 49024 RVA: 0x004D5450 File Offset: 0x004D3650
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string GetRing()
		{
			return null;
		}

		// Token: 0x0600BF81 RID: 49025 RVA: 0x004D5460 File Offset: 0x004D3660
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override IDisposable CMRevertToSelf()
		{
			return SecurityContext.RevertToSelf();
		}

		// Token: 0x0600BF82 RID: 49026 RVA: 0x004D5467 File Offset: 0x004D3667
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Initialize(ClientServiceHost previous)
		{
			this.m_previous = previous;
		}

		// Token: 0x0600BF83 RID: 49027 RVA: 0x004D5470 File Offset: 0x004D3670
		protected internal override void InitRESTfulRequestPath(string path)
		{
			this.m_restPath = path;
			this.m_isRestRequest = true;
		}

		// Token: 0x0600BF84 RID: 49028 RVA: 0x004D5480 File Offset: 0x004D3680
		protected internal override void SendAccessDeniedHeader()
		{
			WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Unauthorized;
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Response.StatusCode = 401;
				HttpContext.Current.Items["Send401ForceAuthenticationContextItemKey"] = true;
				ULS.SendTraceTag(36964493U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Sending 401 response.");
			}
		}

		// Token: 0x0600BF85 RID: 49029 RVA: 0x004D54EC File Offset: 0x004D36EC
		private void UpdateContextUriWithoutVtiBin()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				SPContext spcontext = httpContext.Items["DefaultSPContext"] as SPContext;
				if (spcontext != null)
				{
					ULS.SendTraceTag(5863310U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "There is an existing SPContext.Current");
				}
			}
			bool flag = SPControl.FreeContextObjects(httpContext);
			if (flag)
			{
				ULS.SendTraceTag(1075009U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "There are existing context object.");
			}
			Uri uri = SPAlternateUrl.ContextUri;
			string text = uri.PathAndQuery;
			int num = text.IndexOf("/_vti_bin", StringComparison.OrdinalIgnoreCase);
			if (num < 0)
			{
				num = text.IndexOf("/_api", StringComparison.OrdinalIgnoreCase);
			}
			if (num >= 0)
			{
				text = text.Substring(0, num);
			}
			if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = "/" + text;
			}
			Uri uri2 = new Uri(uri, text);
			ULS.SendTraceTag(1075010U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Resetting contextUri from {0} to {1}", new object[] { uri, uri2 });
			SPAlternateUrl.SetContextUri(uri2);
			if (httpContext != null)
			{
				uri = SPAlternateUrl.GetContextUri(httpContext);
				if (!uri2.Equals(uri))
				{
					ULS.SendTraceTag(5863311U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "ExpectedContextUri={0}, ActualContextUri={1}", new object[] { uri2, uri });
				}
			}
		}

		// Token: 0x0600BF86 RID: 49030 RVA: 0x004D562C File Offset: 0x004D382C
		private bool ShouldCheckWebOpenPermissions()
		{
			if (!string.IsNullOrEmpty(this.m_restPath))
			{
				foreach (string text in SPClientServiceHost.BypassOpenWebPermissionCheckUriWhiteList)
				{
					if (string.Equals(text, this.m_restPath, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
				if (!SPKillSwitch.IsActivated(SPClientServiceHost.VroomXGeoKillSwitch_WebPermissionCheck, "10/20/2017", "VroomXGeoKillSwitch_WebPermissionCheck"))
				{
					foreach (string text2 in SPClientServiceHost.BypassOpenWebPermissionCheckPrefixWhiteList)
					{
						if (this.m_restPath.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
				}
				else
				{
					foreach (string text3 in SPClientServiceHost.BypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly)
					{
						if (this.m_restPath.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x0600BF87 RID: 49031 RVA: 0x004D5700 File Offset: 0x004D3900
		private bool OnBeginRequestInternal()
		{
			ULS.SendTraceTag(5595652U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "SPClientServiceHost.OnBeginRequest Begin");
			ULS.SendTraceTag(1664730U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Begin CSOM Request ManagedThreadId={0}, NativeThreadId={1}", new object[]
			{
				Thread.CurrentThread.ManagedThreadId,
				UnsafeNativeMethods.GetCurrentThreadId()
			});
			this.m_stopwatch = new Stopwatch();
			this.m_stopwatch.Start();
			HttpContext httpContext = HttpContext.Current;
			try
			{
				SPAggregateResourceTally.CheckCurrent(SPResourceKind.ClientServiceRequestDuration, 1);
			}
			catch (SPResourceBudgetExceededException ex)
			{
				string text = null;
				string text2 = null;
				Guid empty = Guid.Empty;
				this.GetInfoForLogging(httpContext, out text, out text2, out empty);
				ULS.SendTraceTag(2213454U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "ResourceBudgetExceeded, sending throttled status code. AppId={0}, User={1}, Tenant={2}, Exception={3}", new object[]
				{
					text,
					text2,
					empty,
					ex.ToString()
				});
				WebOperationContext.Current.OutgoingResponse.StatusCode = (HttpStatusCode)429;
				WebOperationContext.Current.OutgoingResponse.StatusDescription = "Too Many Requests";
				if (SPRequestUsageMonitoredScope.Local != null)
				{
					if (SPGlobal.IsSPO)
					{
						SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\", IsFarmWide=\"{3}\"", new object[]
						{
							ex.TallyType.ToString(),
							ex.Kind.ToString(),
							ex.Limit,
							ex.IsFarmWide
						});
					}
					else
					{
						SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"{0}\", Kind=\"{1}\", Threshold=\"{2}\"", ex.TallyType.ToString(), ex.Kind.ToString(), ex.Limit);
					}
				}
				return false;
			}
			try
			{
				if (this.m_previous != null)
				{
					this.m_previous.OnBeginRequest();
				}
				bool flag2;
				if (!SPKillSwitch.IsActivated(SPClientServiceHost.LogMissedCorsProcessingKillSwitch, "20180220", "LogMissedCorsProcessingKillSwitch"))
				{
					HttpContextWrapper httpContextWrapper = new HttpContextWrapper(httpContext);
					bool flag = CrossOriginResourceSharingUtil.IsCrossOriginResponse(httpContextWrapper.Response);
					flag2 = CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(httpContextWrapper, false);
					bool flag3 = CrossOriginResourceSharingUtil.IsCrossOriginResponse(httpContextWrapper.Response);
					if (!flag && flag3)
					{
						ULS.SendTraceTag(36282715U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "CORS was not processed as expected by SPRequestModule");
					}
					else if (flag2)
					{
						ULS.SendTraceTag(36282716U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "CORS request was completed in SPClientServiceHost but not in SPRequestModule");
					}
				}
				else
				{
					flag2 = CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(new HttpContextWrapper(httpContext), false);
				}
				if (flag2)
				{
					WebOperationContext.Current.OutgoingResponse.StatusCode = (HttpStatusCode)httpContext.Response.StatusCode;
					WebOperationContext.Current.OutgoingResponse.StatusDescription = httpContext.Response.StatusDescription;
					return false;
				}
				this.m_catchAccessDeniedExceptionOrignalValue = new bool?(SPSecurity.CatchAccessDeniedException);
				SPSecurity.CatchAccessDeniedException = false;
				if (httpContext != null)
				{
					httpContext.Items["no-additional-http-header-at-end-request"] = true;
				}
				bool flag4 = false;
				bool flag5 = false;
				if (string.Equals(this.m_restPath, "contextinfo", StringComparison.OrdinalIgnoreCase))
				{
					flag4 = true;
					ULS.SendTraceTag(1075011U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request to get context info");
					this.UpdateContextUriWithoutVtiBin();
					SPPageViewedAuditEntryTracker.SuppressPageViewed();
				}
				else if (!string.IsNullOrEmpty(this.m_restPath) && SPClientServiceHost.RenderListDataRegex.IsMatch(this.m_restPath))
				{
					flag5 = true;
				}
				SPSecurity.InitApplicationPrincipalAndUserPrincipal(httpContext);
				SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
				if (contextWeb != null)
				{
					if (flag4)
					{
						ULS.SendTraceTag(5863312U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "ContextWeb.DefaultUrl={0}", new object[] { contextWeb.DefaultUrl });
					}
					this.SetupMondoProcHint(contextWeb);
				}
				if (contextWeb == null || SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
				{
					ULS.SendTraceTag(1869091U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "There is no SPContext or context web for the request.");
					SPSecurity.ClearApplicationPrincipal();
					WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.NotFound;
					WebOperationContext.Current.OutgoingResponse.SuppressEntityBody = true;
					return false;
				}
				this.m_web = SPContext.Current.Web;
				if (this.m_web != contextWeb)
				{
					ULS.SendTraceTag(5863313U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "SPContext.Current.Web is not same as SPControl.GetContextWeb.");
				}
				bool flag6 = false;
				if (WebOperationContext.Current != null && WebOperationContext.Current.IncomingRequest.Method == "GET" && ClientServiceOperationContext.Current != null && !ClientServiceOperationContext.Current.RequireFormDigestValidationOnHttpGet)
				{
					flag6 = true;
				}
				else if (httpContext != null && (SPFarm.CheckFlag(ServerDebugFlags.BypassFormDigestValidationForEmptyBearerHeader) ? SPApplicationRequestHelper.IsOAuthRequest(httpContext) : SPApplicationRequestHelper.ShouldBypassFormDigestValidationForOAuth(httpContext)))
				{
					flag6 = true;
				}
				else if (flag4 || flag5)
				{
					flag6 = true;
				}
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.UseRemoteAPIs))
				{
					if (!flag6)
					{
						this.ValidateFormDigest(httpContext);
					}
					if (this.ShouldCheckWebOpenPermissions())
					{
						ULS.SendTraceTag(2131650U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Checking SPBasePermissions.Open permission");
						SPContext.Current.Web.CheckPermissions(SPBasePermissions.Open);
					}
					else
					{
						ULS.SendTraceTag(4478222U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Bypassed SPBasePermissions.Open permission check.");
					}
				}
				this.m_hasUseRemoteAPIs = SPContext.Current.Web.DoesUserHavePermissions(SPBasePermissions.UseRemoteAPIs);
				if (SPContext.Current.Site.ClientObjectModelRequiresUseRemoteAPIsPermission && SPContext.Current.Site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission)
				{
					if (this.m_hasUseRemoteAPIs)
					{
						ULS.SendTraceTag(2450440U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Request has SPBasePermissions.UseRemoteAPIs permission");
						if (SPGlobal.IsSPO)
						{
							this.m_isSignInAnonymousUser = SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsShareByLinkGuestUser;
							if (this.m_isSignInAnonymousUser)
							{
								this.m_shouldAdditionallyCheckUseRemoteAPIs = true;
								ULS.SendTraceTag(19412675U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "It is sign-in Anonymous user. Need to check it when each API is accessed.");
							}
						}
					}
					else
					{
						this.m_shouldAdditionallyCheckUseRemoteAPIs = true;
						ULS.SendTraceTag(2450441U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Request does not have SPBasePermissions.UseRemoteAPIs permission. Need to check it when each API is accessed");
					}
				}
				else
				{
					ULS.SendTraceTag(2216090U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Do not Check SPBasePermissions.UseRemoteAPIs permission. Site.ClientObjectModelRequiresUseRemoteAPIsPermission={0}, IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission={1}", new object[]
					{
						SPContext.Current.Site.ClientObjectModelRequiresUseRemoteAPIsPermission,
						SPContext.Current.Site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission
					});
				}
				SPSecurity.ValidateApplicationPrincipalAgainstContextSite(SPContext.Current.Site);
				this.SetServerStateResponseHeader(SPContext.Current.Site);
				this.InitSettings();
				this.InitUsageSettings();
			}
			catch (SPException ex2)
			{
				if (ex2.ErrorCode == -2130575150)
				{
					ULS.SendTraceTag(2376603U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "The app principal {0} does not exist, sending 403", new object[] { (SPAppRequestContext.Current == null) ? string.Empty : SPAppRequestContext.Current.OriginalAppIdentifier });
					WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Forbidden;
					WebOperationContext.Current.OutgoingResponse.Headers.Add("x-ms-diagnostics", "3002002; reason=App principal does not exist");
					WebOperationContext.Current.OutgoingResponse.SuppressEntityBody = true;
					return false;
				}
				throw;
			}
			finally
			{
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ClientServiceRequestDuration, 1);
			}
			this.m_startTime = DateTime.UtcNow;
			ULS.SendTraceTag(5595653U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnBeginRequest End");
			return true;
		}

		// Token: 0x0600BF88 RID: 49032 RVA: 0x004D5E9C File Offset: 0x004D409C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool OnBeginRequest()
		{
			bool flag;
			using (ComponentTracer.Create(ComponentId.ClientSvcHostBeginRequest, "OnBeginRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPClientServiceHost.cs", 812))
			{
				flag = this.OnBeginRequestInternal();
			}
			return flag;
		}

		// Token: 0x0600BF89 RID: 49033 RVA: 0x004D5EE8 File Offset: 0x004D40E8
		private void GetInfoForLogging(HttpContext context, out string appId, out string userId, out Guid tenantId)
		{
			appId = null;
			SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
			if (spappRequestContext != null)
			{
				if (spappRequestContext.HasResolvedHostHeaderAppIdentifier)
				{
					appId = spappRequestContext.AppIdentifier;
				}
				else
				{
					appId = spappRequestContext.OriginalAppIdentifier;
				}
			}
			userId = null;
			if (context != null && context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated)
			{
				userId = context.User.Identity.Name;
			}
			tenantId = Guid.Empty;
			SPServiceContext spserviceContext = SPServiceContext.Current;
			if (spserviceContext != null)
			{
				tenantId = spserviceContext.SiteSubscriptionId;
			}
		}

		// Token: 0x0600BF8A RID: 49034 RVA: 0x004D5F88 File Offset: 0x004D4188
		private void SetServerStateResponseHeader(SPSite site)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ReadOnly=");
			stringBuilder.Append(site.ReadOnly ? "1" : "0");
			WebOperationContext.Current.OutgoingResponse.Headers["X-SP-SERVERSTATE"] = stringBuilder.ToString();
		}

		// Token: 0x0600BF8B RID: 49035 RVA: 0x004D5FE4 File Offset: 0x004D41E4
		private void SetupMondoProcHint(SPWeb web)
		{
			int num;
			Guid guid;
			Guid guid2;
			string text;
			Guid guid3;
			Guid guid4;
			if (this.ParseMondoProcHintFromHeader(out num, out guid, out guid2, out text, out guid3, out guid4))
			{
				if (num != 0)
				{
					ULS.SendTraceTag(3541080U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Setting mondo proc hint {0}", new object[] { num });
					web.SetMondoProcHint(num);
				}
				if (guid != Guid.Empty || !string.IsNullOrEmpty(text))
				{
					using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
					{
						try
						{
							if (guid2 != Guid.Empty)
							{
								web.Request.SetRequesdtViewGuid(guid2);
							}
							if (guid != Guid.Empty)
							{
								web.Lists.GetList(guid, true);
							}
							else
							{
								SPList list = web.GetList(text);
								if (HttpContext.Current != null)
								{
									HttpContext.Current.Items["CSOMMondoSprocList"] = list;
								}
							}
						}
						catch (Exception ex)
						{
							if (SPUtility.FIsFatalException(ex))
							{
								throw;
							}
							ULS.SendTraceTag(3541081U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Exception when setup mondo proc hint: {0}", new object[] { ex });
						}
					}
				}
				if (guid3 != Guid.Empty && HttpContext.Current != null)
				{
					HttpContext.Current.Items["RemoteWebId"] = guid3;
				}
				if (!SPKillSwitch.IsActivated(SPRemoteWeb.UseSiteIdHintKillSwitch, "11/26/2017", "STS_AddSiteIdHintToRESTCalls") && guid4 != Guid.Empty && HttpContext.Current != null)
				{
					HttpContext.Current.Items["RemoteSiteId"] = guid4;
					return;
				}
			}
			else
			{
				ULS.SendTraceTag(3541082U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.VerboseEx, "No mondo proc hint");
			}
		}

		// Token: 0x0600BF8C RID: 49036 RVA: 0x004D61A8 File Offset: 0x004D43A8
		private bool ParseMondoProcHintFromHeader(out int mondoProcHint, out Guid listId, out Guid viewId, out string listUrl, out Guid webId, out Guid siteId)
		{
			mondoProcHint = 0;
			listId = Guid.Empty;
			viewId = Guid.Empty;
			listUrl = string.Empty;
			webId = Guid.Empty;
			siteId = Guid.Empty;
			string text = WebOperationContext.Current.IncomingRequest.Headers["X-SP-REQUESTRESOURCES"];
			if (string.IsNullOrWhiteSpace(text))
			{
				return false;
			}
			string[] array = text.Split(SPClientServiceHost.s_commaSeparator, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				string text2 = array2[i];
				string[] array3 = text2.Split(SPClientServiceHost.s_equalsSeparator);
				for (int j = 0; j < array3.Length; j++)
				{
					array3[j] = array3[j].Trim();
				}
				string text3;
				if ((text3 = array3[0].ToUpperInvariant()) == null)
				{
					goto IL_0344;
				}
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600bc84-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600bc84-1 = new Dictionary<string, int>(9)
					{
						{ "USERINFOLIST", 0 },
						{ "WEBPROPERTIES", 1 },
						{ "FEATURES", 2 },
						{ "NAVIGATIONSTRUCTURE", 3 },
						{ "LIST", 4 },
						{ "VIEW", 5 },
						{ "LISTURL", 6 },
						{ "WEBID", 7 },
						{ "SITEID", 8 }
					};
				}
				int num;
				if (!<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x600bc84-1.TryGetValue(text3, out num))
				{
					goto IL_0344;
				}
				switch (num)
				{
				case 0:
					mondoProcHint |= 64;
					mondoProcHint |= 128;
					break;
				case 1:
					mondoProcHint |= 272;
					break;
				case 2:
					mondoProcHint |= 528;
					break;
				case 3:
					mondoProcHint |= 1040;
					break;
				case 4:
					if (array3.Length != 2 || !Guid.TryParse(array3[1], out listId) || listId.Equals(Guid.Empty))
					{
						ULS.SendTraceTag(3541083U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", new object[] { text2 });
						throw SPClientServiceHost.CreateInvalidRequestResourceHeaderException();
					}
					break;
				case 5:
					if (array3.Length != 2 || !Guid.TryParse(array3[1], out viewId) || viewId.Equals(Guid.Empty))
					{
						ULS.SendTraceTag(3541084U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", new object[] { text2 });
						throw SPClientServiceHost.CreateInvalidRequestResourceHeaderException();
					}
					break;
				case 6:
					if (array3.Length != 2)
					{
						ULS.SendTraceTag(4585411U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource {0}", new object[] { text2 });
						throw SPClientServiceHost.CreateInvalidRequestResourceHeaderException();
					}
					listUrl = array3[1];
					break;
				case 7:
					if (array3.Length != 2 || !Guid.TryParse(array3[1], out webId) || webId.Equals(Guid.Empty))
					{
						ULS.SendTraceTag(24958281U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource for WebId {0}", new object[] { text2 });
						throw SPClientServiceHost.CreateInvalidRequestResourceHeaderException();
					}
					break;
				case 8:
					if (!SPKillSwitch.IsActivated(SPRemoteWeb.UseSiteIdHintKillSwitch, "09/26/2017", "STS_AddWebIdHintToRESTCalls") && (array3.Length != 2 || !Guid.TryParse(array3[1], out siteId) || siteId.Equals(Guid.Empty)))
					{
						ULS.SendTraceTag(25798298U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Invalid request resource for SiteId {0}", new object[] { text2 });
						throw SPClientServiceHost.CreateInvalidRequestResourceHeaderException();
					}
					break;
				default:
					goto IL_0344;
				}
				IL_0369:
				i++;
				continue;
				IL_0344:
				ULS.SendTraceTag(3541085U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Unknown request resource {0}", new object[] { text2 });
				goto IL_0369;
			}
			return true;
		}

		// Token: 0x0600BF8D RID: 49037 RVA: 0x004D6530 File Offset: 0x004D4730
		private static Exception CreateInvalidRequestResourceHeaderException()
		{
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidArgumentText", new object[] { "X-SP-REQUESTRESOURCES" });
			return new SPException(@string, new ClientServiceException(@string)
			{
				ErrorInformation = new ErrorInformation(),
				ErrorInformation = 
				{
					HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
				}
			});
		}

		// Token: 0x0600BF8E RID: 49038 RVA: 0x004D658C File Offset: 0x004D478C
		private void InitUsageSettings()
		{
			SPClientCallableSettings clientCallableSettings = SPContext.Current.Site.WebApplication.ClientCallableSettings;
			this.m_usageMonitorEnabled = clientCallableSettings.EnableRequestUsage;
			if (this.UsageMonitorEnabled)
			{
				this.m_executionTimeThreshold = clientCallableSettings.RequestUsageExecutionTimeThreshold;
				if (HttpContext.Current.Items.Contains("Microsoft.SharePoint.Client.RequestId"))
				{
					this.m_requestId = (Guid)HttpContext.Current.Items["Microsoft.SharePoint.Client.RequestId"];
				}
				else
				{
					ULS.SendTraceTag(5830798U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "No RequestId came in from SPRequestModule, generating new id");
					this.m_requestId = Guid.NewGuid();
				}
				this.m_logActionsIfHasRequestException = clientCallableSettings.LogActionsIfHasRequestException;
				this.m_actions = new List<SPClientServiceActionUsageEntry>();
			}
		}

		// Token: 0x0600BF8F RID: 49039 RVA: 0x004D6640 File Offset: 0x004D4840
		private void ValidateFormDigest(HttpContext context)
		{
			int? num = null;
			if (SPContext.Current.Site.WebApplication.FormDigestSettings.Enabled && string.IsNullOrEmpty(context.Request.Headers["X-RequestDigest"]))
			{
				num = new int?(-2130575251);
			}
			else
			{
				try
				{
					if (!SPUtility.ValidateFormDigest())
					{
						num = new int?(-2130575251);
					}
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode != -2130575251 && ex.ErrorCode != -2130575252)
					{
						throw;
					}
					num = new int?(ex.ErrorCode);
				}
			}
			if (num != null)
			{
				WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.Forbidden;
				WebOperationContext.Current.OutgoingResponse.StatusDescription = "FORBIDDEN";
				SPStringCallback spstringCallback = new SPStringCallback();
				SPContext.Current.Web.Request.RenderFormDigest(SPContext.Current.Web.Url, spstringCallback);
				context.Response.Headers["X-RequestDigest"] = spstringCallback.StringResult;
				ClientServiceException ex2 = new ClientServiceException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]));
				ex2.ErrorInformation = new ErrorInformation();
				ex2.ErrorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Forbidden);
				ex2.ErrorInformation.ErrorCode = num.Value;
				SPException ex3 = new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "PageSecurityValidationFailed", new object[0]), ex2);
				throw ex3;
			}
		}

		// Token: 0x0600BF90 RID: 49040 RVA: 0x004D67D4 File Offset: 0x004D49D4
		private void InitSettings()
		{
			SPWebService contentService = SPWebService.ContentService;
			if (contentService != null)
			{
				this.m_restrictedTypes = contentService.RestrictedObjectModel.RestrictedTypes;
				this.m_needsCheckBlockedGetProperty = this.m_restrictedTypes.HasGetProperties;
				this.m_needsCheckBlockedSetProperty = this.m_restrictedTypes.HasSetProperties;
				this.m_needsCheckBlockedMethod = this.m_restrictedTypes.HasMethods;
			}
			SPClientCallableSettings clientCallableSettings = SPContext.Current.Site.WebApplication.ClientCallableSettings;
			this.m_anonymousRestrictedTypes = clientCallableSettings.AnonymousRestrictedTypes;
			if (this.m_anonymousRestrictedTypes != null)
			{
				this.m_anonymousNeedsCheckBlockedGetProperty = this.m_anonymousRestrictedTypes.HasGetProperties;
				this.m_anonymousNeedsCheckBlockedSetProperty = this.m_anonymousRestrictedTypes.HasSetProperties;
				this.m_anonymousNeedsCheckBlockedMethod = this.m_anonymousRestrictedTypes.HasMethods;
			}
			bool flag = false;
			try
			{
				flag = SafeModeSettings.SafeModeDefaults.CallStack;
			}
			catch (Exception ex)
			{
				if (SPUtility.FIsFatalException(ex))
				{
					throw;
				}
			}
			this.m_settings.MaxObjectPaths = clientCallableSettings.MaxObjectPaths;
			this.m_settings.EnableStackTrace = this.IsStackTraceEnabledForCurrentUser(clientCallableSettings, flag);
			this.m_settings.EnableXsdValidation = clientCallableSettings.EnableXsdValidation;
			this.m_settings.RequestXmlMaxDepth = clientCallableSettings.RequestXmlMaxDepth;
			this.m_sprequestResourcesScope = new SPMaxSPRequestResourcesScope(clientCallableSettings.MaxResourcesPerRequest);
		}

		// Token: 0x0600BF91 RID: 49041 RVA: 0x004D6914 File Offset: 0x004D4B14
		private bool IsStackTraceEnabledForCurrentUser(SPClientCallableSettings settings, bool webPartCallStack)
		{
			if (settings.EnableStackTrace || webPartCallStack)
			{
				ULS.SendTraceTag(3991700U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Enable stack trace. Settings.EnableStackTrace={0}, WebPartCallStack={1}", new object[] { settings.EnableStackTrace, webPartCallStack });
				return true;
			}
			string text = null;
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				IPrincipal user = httpContext.User;
				if (user != null)
				{
					IIdentity identity = user.Identity;
					if (identity != null && identity.IsAuthenticated)
					{
						text = identity.Name;
					}
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(3991701U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "No stack trace for anonymous user");
				return false;
			}
			if (settings.StackTraceEnabledUserLoginSet.Contains(text))
			{
				ULS.SendTraceTag(3991702U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Enable stack trace for user '{0}'", new object[] { text });
				return true;
			}
			ULS.SendTraceTag(3991703U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "The current user '{0}' is not in the StackTraceEnabledUsers", new object[] { text });
			return false;
		}

		// Token: 0x0600BF92 RID: 49042 RVA: 0x004D6A10 File Offset: 0x004D4C10
		private void OnEndRequestInternal()
		{
			ULS.SendTraceTag(5595654U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnEndRequest Begin");
			if (HttpContext.Current != null && ClientServiceOperationContext.Current != null)
			{
				IList<IDisposable> list = ClientServiceOperationContext.Current.ReleasePendingDisposableObjectsOwnership();
				foreach (IDisposable disposable in list)
				{
					SPRequestPendingDisposableObjectManager.AddPendingDisposableObject(disposable);
				}
			}
			if (this.m_stopwatch != null)
			{
				this.m_stopwatch.Stop();
				if (SPClientServiceHost.s_shouldChargeResource)
				{
					int num = (int)this.m_stopwatch.ElapsedMilliseconds;
					this.LogCustomCorrelationMarkers(num);
					if ((base.AggregatedResourceUsageHints & ResourceUsageHints.LongOperation) != ResourceUsageHints.None)
					{
						ULS.SendTraceTag(2359318U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "The request contains long operation, only charge half of the duration {0}", new object[] { num });
						num /= 2;
					}
					num /= Environment.ProcessorCount;
					if (num > 0)
					{
						SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ClientServiceRequestDuration, num);
					}
				}
				else
				{
					SPClientServiceHost.s_shouldChargeResource = true;
				}
			}
			if (this.m_previous != null)
			{
				this.m_previous.OnEndRequest();
			}
			SPSecurity.ClearApplicationPrincipal();
			if (this.m_catchAccessDeniedExceptionOrignalValue != null)
			{
				SPSecurity.CatchAccessDeniedException = this.m_catchAccessDeniedExceptionOrignalValue.Value;
			}
			if (this.m_sprequestResourcesScope != null)
			{
				this.m_sprequestResourcesScope.Dispose();
				this.m_sprequestResourcesScope = null;
			}
			if (this.m_stopwatch != null && WebOperationContext.Current != null)
			{
				WebOperationContext.Current.OutgoingResponse.Headers["SPClientServiceRequestDuration"] = this.m_stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture);
				try
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext != null && httpContext.Items["no-additional-http-header-at-end-request"] != null)
					{
						SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = SPMonitoredScope.Current as SPRequestUsageMonitoredScope;
						if (sprequestUsageMonitoredScope != null)
						{
							SPExecutionTimeCounter monitor = sprequestUsageMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
							if (monitor != null)
							{
								long num2 = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture);
								WebOperationContext.Current.OutgoingResponse.Headers["SPRequestDuration"] = num2.ToString(CultureInfo.InvariantCulture);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20043867U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Adding SPRequestDuration header failed with exception type {0}", new object[] { ex.GetType() });
				}
			}
			ULS.SendTraceTag(1664731U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "End CSOM Request. Duration={0} milliseconds.", new object[] { (this.m_stopwatch == null) ? "N/A" : this.m_stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture) });
			if (this.m_usageMonitorEnabled)
			{
				this.LogUsageData();
			}
			ULS.SendTraceTag(5595655U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "SPClientServiceHost.OnEndRequest End");
			using (new SPMonitoredScope("SPClientService.ULS.TraceCacheFlush", 10U, new ISPScopedPerformanceMonitor[0]))
			{
				ULS.TraceCacheFlush();
			}
		}

		// Token: 0x0600BF93 RID: 49043 RVA: 0x004D6CF4 File Offset: 0x004D4EF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void OnEndRequest()
		{
			using (ComponentTracer.Create(ComponentId.ClientSvcHostEndRequest, "OnEndRequest", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Core\\SPClientServiceHost.cs", 1444))
			{
				this.OnEndRequestInternal();
			}
		}

		// Token: 0x0600BF94 RID: 49044 RVA: 0x004D6D40 File Offset: 0x004D4F40
		private void LogCustomCorrelationMarkers(int durationMillis)
		{
			if (SPGlobal.IsSPO && this.IsFeatureEnabled(ClientServiceExpFeatureId.GraphSlaExceededMarker))
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && durationMillis > 150)
				{
					string text = httpContext.Request.Headers["X-MS-Gateway-Host"];
					if (!string.IsNullOrEmpty(text) && ("graph.microsoft.com".Equals(text, StringComparison.OrdinalIgnoreCase) || "graph.microsoft-ppe.com".Equals(text, StringComparison.OrdinalIgnoreCase)))
					{
						ULS.SendTraceTag(8721283U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Graph SLA exceeded: Duration={0}, Gateway='{1}'.", new object[] { durationMillis, text });
					}
				}
			}
		}

		// Token: 0x0600BF95 RID: 49045 RVA: 0x004D6DD4 File Offset: 0x004D4FD4
		private void LogUsageData()
		{
			if (this.m_usageEntry == null)
			{
				this.m_usageEntry = new SPClientServiceRequestUsageEntry();
			}
			HttpContext httpContext = HttpContext.Current;
			this.m_usageEntry.RequestId = this.m_requestId;
			this.m_usageEntry.CorrelationId = ULS.CorrelationGetVisibleID();
			if (httpContext != null && httpContext.Request != null)
			{
				this.m_usageEntry.ClientTag = SPUtility.GetUsageEntryClientTag(httpContext);
				this.m_usageEntry.UserAgent = httpContext.Request.UserAgent;
				this.m_usageEntry.RequestUrl = SPAlternateUrl.ContextUri.AbsoluteUri;
				if (SPAppRequestContext.Current != null)
				{
					this.m_usageEntry.AppId = SPAppRequestContext.Current.AppIdentifier;
					this.m_usageEntry.AppTitle = SPAppRequestContext.Current.GetAppPrincipalInfo(SPServiceContext.Current).Title;
					SPAppPrincipalInstallationMetadata appPrincipalInstallationMetadata = SPAppRequestContext.Current.GetAppPrincipalInstallationMetadata(SPServiceContext.Current);
					if (appPrincipalInstallationMetadata != null)
					{
						this.m_usageEntry.ProductId = appPrincipalInstallationMetadata.ProductId;
						this.m_usageEntry.AssetId = appPrincipalInstallationMetadata.AssetId;
						this.m_usageEntry.ContentMarket = appPrincipalInstallationMetadata.ContentMarket;
						this.m_usageEntry.AppSource = Convert.ToByte(appPrincipalInstallationMetadata.AppSource, CultureInfo.InvariantCulture);
					}
				}
				SPSite spsite = null;
				if (SPContext.Current != null)
				{
					spsite = SPContext.Current.Site;
				}
				if (spsite != null && spsite.SiteSubscription != null)
				{
					this.m_usageEntry.SiteSubscriptionId = spsite.SiteSubscription.Id;
				}
				else
				{
					this.m_usageEntry.SiteSubscriptionId = Guid.Empty;
				}
			}
			this.m_usageEntry.IsRestRequest = this.m_isRestRequest;
			if (this.m_usageEntry.IsRestRequest)
			{
				this.m_usageEntry.HttpMethod = WebOperationContext.Current.IncomingRequest.Method;
				this.m_usageEntry.ContentTypeHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.ContentType];
				this.m_usageEntry.AcceptHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.Accept];
				this.m_usageEntry.IfMatchHeader = WebOperationContext.Current.IncomingRequest.Headers[HttpRequestHeader.IfMatch];
			}
			this.m_usageEntry.StartTime = this.m_startTime;
			this.m_usageEntry.Duration = this.m_stopwatch.ElapsedMilliseconds;
			this.m_usageEntry.ActionCount = (long)this.m_actions.Count;
			this.m_usageEntry.ExceptionDetails = this.m_exceptionDetails;
			this.m_usageEntry.ErrorCode = this.m_errorCode;
			this.m_usageEntry.ApplicationName = this.m_applicationName;
			SPUsageManager local = SPUsageManager.Local;
			if (local != null)
			{
				local.LogUsage(this.m_usageEntry);
				this.m_usageEntry = null;
				if (this.m_stopwatch.ElapsedMilliseconds >= (long)this.m_executionTimeThreshold || (this.m_logActionsIfHasRequestException && !string.IsNullOrEmpty(this.m_exceptionDetails)))
				{
					for (int i = 0; i < this.m_actions.Count; i++)
					{
						local.LogUsage(this.m_actions[i]);
					}
				}
			}
		}

		// Token: 0x17003987 RID: 14727
		// (get) Token: 0x0600BF96 RID: 49046 RVA: 0x004D70E0 File Offset: 0x004D52E0
		public override TimeSpan ExecutionTimeout
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				SPWebApplication context = SPWebApplication.Context;
				if (context != null)
				{
					return context.ClientCallableSettings.ExecutionTimeout;
				}
				return SPClientCallableSettings.DefaultExecutionTimeout;
			}
		}

		// Token: 0x17003988 RID: 14728
		// (get) Token: 0x0600BF97 RID: 49047 RVA: 0x004D7110 File Offset: 0x004D5310
		public override Uri ServiceBaseUri
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_web != null)
				{
					string text = this.m_web.Url + "/_api/";
					return new Uri(text, UriKind.Absolute);
				}
				string text2 = SPAlternateUrl.ContextUri.ToString();
				int num = text2.IndexOf("/_vti_bin/", StringComparison.OrdinalIgnoreCase);
				if (num < 0)
				{
					num = text2.IndexOf("/_api", StringComparison.OrdinalIgnoreCase);
				}
				if (num < 0)
				{
					return new Uri(SPAlternateUrl.ContextUri, "/_api/");
				}
				text2 = text2.Substring(0, num);
				text2 += "/_api/";
				return new Uri(text2, UriKind.Absolute);
			}
		}

		// Token: 0x0600BF98 RID: 49048 RVA: 0x004D719C File Offset: 0x004D539C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ErrorInformation GetErrorInformation(Exception ex)
		{
			SPFieldValueException ex2 = ex as SPFieldValueException;
			if (ex2 != null)
			{
				return new ErrorInformation
				{
					ErrorCode = -2130575155,
					ErrorValue = ex2.ItemId.ToString(CultureInfo.InvariantCulture) + "," + ex2.FieldInternalName,
					HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest)
				};
			}
			SPResourceBudgetExceededException ex3 = ex as SPResourceBudgetExceededException;
			if (ex3 != null)
			{
				return new ErrorInformation
				{
					ErrorCode = -2130575144,
					HttpStatusCode = new HttpStatusCode?((HttpStatusCode)429)
				};
			}
			UnauthorizedAccessException ex4 = ex as UnauthorizedAccessException;
			if (ex4 != null)
			{
				return SPUtility.GetErrorInformationForUnauthorizedAccessException(ex4);
			}
			SPException ex5 = ex as SPException;
			if (ex5 != null && ex5.ErrorCode != 0)
			{
				ErrorInformation errorInformation = new ErrorInformation();
				errorInformation.ErrorCode = ex5.ErrorCode;
				bool flag = false;
				int errorCode = errorInformation.ErrorCode;
				if (errorCode <= -2130575320)
				{
					if (errorCode <= -2147018894)
					{
						if (errorCode == -2147352567)
						{
							errorInformation.ErrorCode = -2146232832;
							errorInformation.Message = SPResource.GetString("UnknownError", new object[0]);
							goto IL_0206;
						}
						if (errorCode != -2147018894)
						{
							goto IL_0206;
						}
					}
					else if (errorCode != -2147018887)
					{
						switch (errorCode)
						{
						case -2130575339:
							goto IL_01C6;
						case -2130575338:
							goto IL_01B0;
						default:
							switch (errorCode)
							{
							case -2130575322:
							case -2130575320:
								goto IL_01B0;
							case -2130575321:
								goto IL_0206;
							default:
								goto IL_0206;
							}
							break;
						}
					}
					errorInformation.HttpStatusCode = new HttpStatusCode?((HttpStatusCode)423);
					flag = true;
					goto IL_0206;
				}
				if (errorCode <= -2130575257)
				{
					if (errorCode == -2130575305)
					{
						goto IL_01C6;
					}
					if (errorCode == -2130575276)
					{
						goto IL_01B0;
					}
					if (errorCode != -2130575257)
					{
						goto IL_0206;
					}
				}
				else
				{
					if (errorCode == -2130575246)
					{
						goto IL_01B0;
					}
					if (errorCode != -2130575155)
					{
						if (errorCode != -2130246326)
						{
							goto IL_0206;
						}
						goto IL_01C6;
					}
				}
				errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.BadRequest);
				flag = true;
				goto IL_0206;
				IL_01B0:
				errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.NotFound);
				flag = true;
				goto IL_0206;
				IL_01C6:
				errorInformation.HttpStatusCode = new HttpStatusCode?(HttpStatusCode.Conflict);
				flag = true;
				IL_0206:
				if (!flag)
				{
					SPFileLockException ex6 = ex5 as SPFileLockException;
					if (ex6 != null)
					{
						errorInformation.HttpStatusCode = new HttpStatusCode?((HttpStatusCode)423);
						flag = true;
					}
				}
				if (!flag)
				{
					SPFileCheckOutException ex7 = ex5 as SPFileCheckOutException;
					if (ex7 != null)
					{
						errorInformation.HttpStatusCode = new HttpStatusCode?((HttpStatusCode)423);
					}
				}
				return errorInformation;
			}
			return null;
		}

		// Token: 0x17003989 RID: 14729
		// (get) Token: 0x0600BF99 RID: 49049 RVA: 0x004D7400 File Offset: 0x004D5600
		protected override bool IsAnonymousRequest
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				HttpContext httpContext = HttpContext.Current;
				bool flag2;
				if (httpContext != null)
				{
					bool flag = httpContext.User != null && httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated;
					flag2 = !flag;
				}
				else
				{
					flag2 = false;
				}
				if (!flag2 && SPSecurity.ApplicationPrincipal != null && SPSecurity.ApplicationPrincipal.DelegatedUserToken != null && SPSecurity.ApplicationPrincipal.DelegatedUserToken.BinaryToken == null)
				{
					flag2 = true;
				}
				return flag2;
			}
		}

		// Token: 0x0600BF9A RID: 49050 RVA: 0x004D7474 File Offset: 0x004D5674
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnCreatingBinding(Uri endpointAddress, Binding binding)
		{
			if (endpointAddress == null)
			{
				throw new ArgumentNullException("endpointAddress");
			}
			if (binding == null)
			{
				throw new ArgumentNullException("binding");
			}
			try
			{
				string text = null;
				string text2 = endpointAddress.GetComponents(UriComponents.Path, UriFormat.Unescaped);
				text2 = text2.ToLower(CultureInfo.InvariantCulture);
				int num = text2.IndexOf(".svc", StringComparison.Ordinal);
				if (num >= 0)
				{
					text2 = text2.Substring(0, num + ".svc".Length);
					num = text2.LastIndexOf('/');
					if (num >= 0)
					{
						text = text2.Substring(num + 1);
					}
					else
					{
						text = text2;
					}
				}
				ULS.SendTraceTag(1802057569U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Creating binding for service {0} and endpoint at {1}.", new object[]
				{
					text,
					endpointAddress.ToString()
				});
				SPWcfServiceSettings spwcfServiceSettings = null;
				if (!string.IsNullOrEmpty(text) && SPWebService.ContentService.WcfServiceSettings.TryGetValue(text, out spwcfServiceSettings) && spwcfServiceSettings != null)
				{
					ULS.SendTraceTag(1802057570U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Find configuration for service {0}, ReceiveTimeout={1}, OpenTimeout={2}, CloseTimeout={3}, MaxReceivedMessageSize={4}, MaxArrayLength={5}, MaxBytesPerRead={6}, MaxDepth={7}, MaxNameTableCharCount={8}, MaxStringContentLength={9}, TransferMode={10}, MessageEncoding={11}, MaxBufferSize={12}", new object[]
					{
						text,
						spwcfServiceSettings.ReceiveTimeout.ToString(),
						spwcfServiceSettings.OpenTimeout.ToString(),
						spwcfServiceSettings.CloseTimeout.ToString(),
						spwcfServiceSettings.MaxReceivedMessageSize,
						spwcfServiceSettings.ReaderQuotasMaxArrayLength,
						spwcfServiceSettings.ReaderQuotasMaxBytesPerRead,
						spwcfServiceSettings.ReaderQuotasMaxDepth,
						spwcfServiceSettings.ReaderQuotasMaxNameTableCharCount,
						spwcfServiceSettings.ReaderQuotasMaxStringContentLength,
						spwcfServiceSettings.TransferMode,
						spwcfServiceSettings.MessageEncoding,
						spwcfServiceSettings.MaxBufferSize
					});
					if (spwcfServiceSettings.ReceiveTimeout != TimeSpan.MinValue)
					{
						binding.ReceiveTimeout = spwcfServiceSettings.ReceiveTimeout;
					}
					if (spwcfServiceSettings.OpenTimeout != TimeSpan.MinValue)
					{
						binding.OpenTimeout = spwcfServiceSettings.OpenTimeout;
					}
					if (spwcfServiceSettings.CloseTimeout != TimeSpan.MinValue)
					{
						binding.CloseTimeout = spwcfServiceSettings.CloseTimeout;
					}
					XmlDictionaryReaderQuotas xmlDictionaryReaderQuotas = new XmlDictionaryReaderQuotas();
					if (spwcfServiceSettings.ReaderQuotasMaxArrayLength > 0)
					{
						xmlDictionaryReaderQuotas.MaxArrayLength = spwcfServiceSettings.ReaderQuotasMaxArrayLength;
					}
					if (spwcfServiceSettings.ReaderQuotasMaxBytesPerRead > 0)
					{
						xmlDictionaryReaderQuotas.MaxBytesPerRead = spwcfServiceSettings.ReaderQuotasMaxBytesPerRead;
					}
					if (spwcfServiceSettings.ReaderQuotasMaxDepth > 0)
					{
						xmlDictionaryReaderQuotas.MaxDepth = spwcfServiceSettings.ReaderQuotasMaxDepth;
					}
					if (spwcfServiceSettings.ReaderQuotasMaxNameTableCharCount > 0)
					{
						xmlDictionaryReaderQuotas.MaxNameTableCharCount = spwcfServiceSettings.ReaderQuotasMaxNameTableCharCount;
					}
					if (spwcfServiceSettings.ReaderQuotasMaxStringContentLength > 0)
					{
						xmlDictionaryReaderQuotas.MaxStringContentLength = spwcfServiceSettings.ReaderQuotasMaxStringContentLength;
					}
					BasicHttpBinding basicHttpBinding = binding as BasicHttpBinding;
					WebHttpBinding webHttpBinding = binding as WebHttpBinding;
					if (basicHttpBinding != null)
					{
						ULS.SendTraceTag(1802057571U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Update settings for BasicHttpBinding");
						if (spwcfServiceSettings.TransferMode != null)
						{
							basicHttpBinding.TransferMode = spwcfServiceSettings.TransferMode.Value;
						}
						if (spwcfServiceSettings.MaxReceivedMessageSize > 0)
						{
							basicHttpBinding.MaxReceivedMessageSize = (long)spwcfServiceSettings.MaxReceivedMessageSize;
						}
						if (basicHttpBinding.TransferMode != TransferMode.Buffered)
						{
							if (spwcfServiceSettings.MaxBufferSize > 0)
							{
								basicHttpBinding.MaxBufferSize = spwcfServiceSettings.MaxBufferSize;
							}
							if ((long)basicHttpBinding.MaxBufferSize > basicHttpBinding.MaxReceivedMessageSize)
							{
								ULS.SendTraceTag(1802057572U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Reset MaxBufferSize for service {0} as {1}.", new object[] { text, basicHttpBinding.MaxReceivedMessageSize });
								basicHttpBinding.MaxBufferSize = (int)basicHttpBinding.MaxReceivedMessageSize;
							}
						}
						basicHttpBinding.ReaderQuotas = xmlDictionaryReaderQuotas;
						if (spwcfServiceSettings.MessageEncoding != null)
						{
							basicHttpBinding.MessageEncoding = spwcfServiceSettings.MessageEncoding.Value;
						}
					}
					else if (webHttpBinding != null)
					{
						ULS.SendTraceTag(1802057573U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Update settings for WebHttpBinding");
						if (spwcfServiceSettings.TransferMode != null)
						{
							webHttpBinding.TransferMode = spwcfServiceSettings.TransferMode.Value;
						}
						if (spwcfServiceSettings.MaxReceivedMessageSize > 0)
						{
							webHttpBinding.MaxReceivedMessageSize = (long)spwcfServiceSettings.MaxReceivedMessageSize;
						}
						if (webHttpBinding.TransferMode != TransferMode.Buffered)
						{
							if (spwcfServiceSettings.MaxBufferSize > 0)
							{
								webHttpBinding.MaxBufferSize = spwcfServiceSettings.MaxBufferSize;
							}
							if ((long)webHttpBinding.MaxBufferSize > webHttpBinding.MaxReceivedMessageSize)
							{
								ULS.SendTraceTag(1802057574U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Reset MaxBufferSize for service {0} as {1}.", new object[] { text, webHttpBinding.MaxReceivedMessageSize });
								webHttpBinding.MaxBufferSize = (int)webHttpBinding.MaxReceivedMessageSize;
							}
						}
						webHttpBinding.ReaderQuotas = xmlDictionaryReaderQuotas;
						if (spwcfServiceSettings.MessageEncoding != null)
						{
							ULS.SendTraceTag(1802057575U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "MessageEncoding is ignored for WebHttpBinding.");
						}
					}
					else
					{
						ULS.SendTraceTag(1802057576U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Unknown binding whose type is {0}.", new object[] { binding.GetType().AssemblyQualifiedName });
					}
				}
				else
				{
					ULS.SendTraceTag(1802057577U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Cannot find configuration for service {0}", new object[] { text });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1802057578U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Error when creating binding for endpoint {0}, Error is: {1}", new object[]
				{
					endpointAddress,
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0600BF9B RID: 49051 RVA: 0x004D79E0 File Offset: 0x004D5BE0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnServiceHostOpening(ServiceHost serviceHost)
		{
			if (serviceHost != null)
			{
				SPUtility.ConfigServiceHostIfClaimsAuth(serviceHost);
				foreach (ServiceEndpoint serviceEndpoint in serviceHost.Description.Endpoints)
				{
					if (!serviceEndpoint.Behaviors.Contains(typeof(SPServiceDiagnosticsContextBehavior)))
					{
						serviceEndpoint.Behaviors.Add(SPServiceDiagnosticsContextBehavior.Instance);
					}
				}
			}
		}

		// Token: 0x0600BF9C RID: 49052 RVA: 0x004D7A5C File Offset: 0x004D5C5C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool IsGetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
		{
			if (this.m_previous != null && this.m_previous.IsGetPropertyBlocked(typeId, propName, currentUserIsAnonymous))
			{
				return true;
			}
			if (currentUserIsAnonymous && this.m_anonymousNeedsCheckBlockedGetProperty)
			{
				SPObjectModelType spobjectModelType = this.m_anonymousRestrictedTypes[typeId];
				if (spobjectModelType != null && spobjectModelType.GetPropertyNames.Contains(propName))
				{
					return true;
				}
			}
			if (this.m_needsCheckBlockedGetProperty)
			{
				SPObjectModelType spobjectModelType2 = this.m_restrictedTypes[typeId];
				if (spobjectModelType2 != null && spobjectModelType2.GetPropertyNames.Contains(propName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600BF9D RID: 49053 RVA: 0x004D7AD8 File Offset: 0x004D5CD8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool IsMethodBlocked(Guid typeId, string methodName, bool currentUserIsAnonymous)
		{
			if (this.m_previous != null && this.m_previous.IsMethodBlocked(typeId, methodName, currentUserIsAnonymous))
			{
				return true;
			}
			if (currentUserIsAnonymous && this.m_anonymousNeedsCheckBlockedMethod)
			{
				SPObjectModelType spobjectModelType = this.m_anonymousRestrictedTypes[typeId];
				if (spobjectModelType != null && spobjectModelType.MethodNames.Contains(methodName))
				{
					return true;
				}
			}
			if (this.m_needsCheckBlockedMethod)
			{
				SPObjectModelType spobjectModelType2 = this.m_restrictedTypes[typeId];
				if (spobjectModelType2 != null && spobjectModelType2.MethodNames.Contains(methodName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600BF9E RID: 49054 RVA: 0x004D7B54 File Offset: 0x004D5D54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool IsSetPropertyBlocked(Guid typeId, string propName, bool currentUserIsAnonymous)
		{
			if (this.m_previous != null && this.m_previous.IsSetPropertyBlocked(typeId, propName, currentUserIsAnonymous))
			{
				return true;
			}
			if (currentUserIsAnonymous && this.m_anonymousNeedsCheckBlockedSetProperty)
			{
				SPObjectModelType spobjectModelType = this.m_anonymousRestrictedTypes[typeId];
				if (spobjectModelType != null && spobjectModelType.SetPropertyNames.Contains(propName))
				{
					return true;
				}
			}
			if (this.m_needsCheckBlockedSetProperty)
			{
				SPObjectModelType spobjectModelType2 = this.m_restrictedTypes[typeId];
				if (spobjectModelType2 != null && spobjectModelType2.SetPropertyNames.Contains(propName))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600BF9F RID: 49055 RVA: 0x004D7BD0 File Offset: 0x004D5DD0
		protected internal override void CheckBlockedServerStubAssembly(Assembly serverStubAssembly)
		{
			if (serverStubAssembly == null)
			{
				throw new ArgumentNullException("serverStubAssembly");
			}
			if (SPAppRequestContext.Current != null)
			{
				HashSet<Assembly> hashSet = SPClientServiceHost.s_appAuthAssemblies;
				if (hashSet == null)
				{
					List<Assembly> list = new List<Assembly>();
					this.GetRegisteredClientCallableProxyLibrariesFromConfigDB(list);
					SPClientServiceHost.GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(null, list);
					hashSet = new HashSet<Assembly>(list);
					SPClientServiceHost.s_appAuthAssemblies = hashSet;
				}
				if (!hashSet.Contains(serverStubAssembly))
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "ServerStubNotSupportAppAuth", new object[] { serverStubAssembly.FullName }));
				}
			}
		}

		// Token: 0x1700398A RID: 14730
		// (get) Token: 0x0600BFA0 RID: 49056 RVA: 0x004D7C51 File Offset: 0x004D5E51
		protected internal override bool ShouldCheckRequiredResourceRight
		{
			get
			{
				return this.m_shouldAdditionallyCheckUseRemoteAPIs;
			}
		}

		// Token: 0x0600BFA1 RID: 49057 RVA: 0x004D7C5C File Offset: 0x004D5E5C
		protected internal override ServerStub GetLocalServerStubForEdmTypeName(string edmTypeName)
		{
			if (!SPClientServiceHost.s_flightalbeTypeHashSet.Contains(edmTypeName))
			{
				return null;
			}
			ServerStub serverStub = CompMgrRoot.CreateInstance(edmTypeName + "ServerStub") as ServerStub;
			if (serverStub == null)
			{
				return null;
			}
			Assembly assembly = serverStub.GetType().Assembly;
			if (this.m_assemblyToTypeMap.ContainsKey(assembly))
			{
				this.m_typeToServerProxyMap = this.m_assemblyToTypeMap[assembly];
			}
			else
			{
				foreach (Type type in assembly.GetTypes())
				{
					object obj = null;
					object[] customAttributes = type.GetCustomAttributes(typeof(ServerStubAttribute), false);
					if (customAttributes.Length > 0)
					{
						ServerStubAttribute serverStubAttribute = (ServerStubAttribute)customAttributes[0];
						if (serverStubAttribute.TargetType != null && typeof(ServerStub).IsAssignableFrom(type) && !string.IsNullOrEmpty(serverStubAttribute.TargetTypeId))
						{
							if (obj == null)
							{
								obj = Activator.CreateInstance(type);
							}
							ServerStub serverStub2 = (ServerStub)obj;
							this.m_typeToServerProxyMap[serverStubAttribute.TargetType] = serverStub2;
						}
					}
				}
				this.m_assemblyToTypeMap[assembly] = this.m_typeToServerProxyMap;
			}
			return serverStub;
		}

		// Token: 0x0600BFA2 RID: 49058 RVA: 0x004D7D80 File Offset: 0x004D5F80
		protected internal override ServerStub GetLocalStubFromType(Type type)
		{
			ServerStub serverStub = null;
			if (this.m_typeToServerProxyMap.TryGetValue(type, out serverStub))
			{
				return serverStub;
			}
			return null;
		}

		// Token: 0x0600BFA3 RID: 49059 RVA: 0x004D7DA4 File Offset: 0x004D5FA4
		protected internal override bool DoesRequestHaveRequiredResourceRight(ResourceRight right)
		{
			ULS.SendTraceTag(20992591U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Required ResourceRight = {0}", new object[] { right.ToString() });
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CheckApiForCrossTenantAllowed, null, null))
			{
				bool flag = SPClaimsUtility.IsCrossTenantCall();
				if (flag && (right & ResourceRight.AllowCrossTenantCall) == ResourceRight.Default)
				{
					ULS.SendTraceTag(20992592U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Cross tenant call. This API does not allow cross tenant access.");
					return false;
				}
			}
			if ((right & ResourceRight.None) == ResourceRight.None)
			{
				return true;
			}
			if ((right & ResourceRight.DefaultExceptAnonymous) == ResourceRight.DefaultExceptAnonymous)
			{
				return !this.m_shouldAdditionallyCheckUseRemoteAPIs || (!this.m_isSignInAnonymousUser && this.m_hasUseRemoteAPIs);
			}
			return !this.m_shouldAdditionallyCheckUseRemoteAPIs || this.m_hasUseRemoteAPIs;
		}

		// Token: 0x1700398B RID: 14731
		// (get) Token: 0x0600BFA4 RID: 49060 RVA: 0x004D7E4C File Offset: 0x004D604C
		public override IEnumerable<string> ProxyAssemblyNames
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				List<string> list = new List<string>();
				if (this.m_previous != null)
				{
					IEnumerable<string> proxyAssemblyNames = this.m_previous.ProxyAssemblyNames;
					if (proxyAssemblyNames != null)
					{
						list.AddRange(proxyAssemblyNames);
					}
				}
				SPWebApplication currentWebApplication = this.GetCurrentWebApplication();
				foreach (SPClientCallableProxyLibrary spclientCallableProxyLibrary in currentWebApplication.ClientCallableSettings.ProxyLibraries)
				{
					string assemblyName = spclientCallableProxyLibrary.AssemblyName;
					if (!string.IsNullOrEmpty(assemblyName))
					{
						list.Add(assemblyName);
					}
				}
				SPClientServiceHost.GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(list, null);
				return list;
			}
		}

		// Token: 0x0600BFA5 RID: 49061 RVA: 0x004D7EE8 File Offset: 0x004D60E8
		private void GetRegisteredClientCallableProxyLibrariesFromConfigDB(List<Assembly> appAuthAssemblies)
		{
			SPWebApplication currentWebApplication = this.GetCurrentWebApplication();
			foreach (SPClientCallableProxyLibrary spclientCallableProxyLibrary in currentWebApplication.ClientCallableSettings.ProxyLibraries)
			{
				string assemblyName = spclientCallableProxyLibrary.AssemblyName;
				if (!string.IsNullOrEmpty(assemblyName) && spclientCallableProxyLibrary.SupportAppAuthentication)
				{
					bool flag;
					Assembly assembly;
					SPClientServiceHost.LoadAssembly(assemblyName, out flag, out assembly);
					if (flag && assembly != null)
					{
						appAuthAssemblies.Add(assembly);
					}
				}
			}
		}

		// Token: 0x0600BFA6 RID: 49062 RVA: 0x004D7F78 File Offset: 0x004D6178
		private SPWebApplication GetCurrentWebApplication()
		{
			SPAlternateUrl spalternateUrl;
			ISPSiteLookupInfo ispsiteLookupInfo;
			bool flag;
			return SPWebApplication.Lookup(SPFarm.Local, SPAlternateUrl.ContextUri, true, out spalternateUrl, out ispsiteLookupInfo, out flag);
		}

		// Token: 0x0600BFA7 RID: 49063 RVA: 0x004D7FB4 File Offset: 0x004D61B4
		private static void GetRegisteredClientCallableProxyLibrariesFromSetupDirectory(List<string> libraryNames, List<Assembly> appAuthAssemblies)
		{
			List<SPClientServiceHost.ServerStubAssemblyInfo> libraryNamesFromSetup = new List<SPClientServiceHost.ServerStubAssemblyInfo>();
			SecurityContext.RunAsProcess(delegate
			{
				libraryNamesFromSetup = SPClientServiceHost.GetRegisteredClientCallableProxyLibrariesFromSetupDirectory();
			});
			foreach (SPClientServiceHost.ServerStubAssemblyInfo serverStubAssemblyInfo in libraryNamesFromSetup)
			{
				if (serverStubAssemblyInfo.IsFlightalbe)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						SPClientServiceHost.s_flightalbeTypeHashSet.Add(serverStubAssemblyInfo.Name);
						continue;
					}
				}
				string name = serverStubAssemblyInfo.Name;
				bool flag;
				Assembly assembly;
				SPClientServiceHost.LoadAssembly(name, out flag, out assembly);
				if (flag && assembly != null)
				{
					if (libraryNames != null)
					{
						libraryNames.Add(name);
					}
					if (appAuthAssemblies != null && serverStubAssemblyInfo.SupportAppAuth)
					{
						appAuthAssemblies.Add(assembly);
					}
				}
			}
		}

		// Token: 0x0600BFA8 RID: 49064 RVA: 0x004D809C File Offset: 0x004D629C
		private static void LoadAssembly(string libraryName, out bool canLoad, out Assembly azzembly)
		{
			canLoad = false;
			azzembly = null;
			try
			{
				azzembly = SPUtility.LoadAssembly(libraryName);
				canLoad = true;
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(1819948345U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", new object[]
				{
					libraryName,
					ex.ToString()
				});
			}
			catch (FileLoadException ex2)
			{
				ULS.SendTraceTag(1819948385U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", new object[]
				{
					libraryName,
					ex2.ToString()
				});
			}
			catch (BadImageFormatException ex3)
			{
				ULS.SendTraceTag(1819948386U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", new object[]
				{
					libraryName,
					ex3.ToString()
				});
			}
			catch (ArgumentException ex4)
			{
				ULS.SendTraceTag(1819948387U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot load assembly {0}, exception: {1}.", new object[]
				{
					libraryName,
					ex4.ToString()
				});
			}
		}

		// Token: 0x0600BFA9 RID: 49065 RVA: 0x004D83C8 File Offset: 0x004D65C8
		public static IEnumerable<string> GetAdditionalPathsFromRegistryKey()
		{
			string additionalFoldersList = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer, "AdditionalClientcallableProxyLibraries");
			if (!string.IsNullOrWhiteSpace(additionalFoldersList))
			{
				foreach (string subFolder in additionalFoldersList.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries))
				{
					string resultPath = SPUtility.GetCurrentGenericSetupPath("config\\ClientCallable\\" + subFolder.TrimStart(new char[] { '\\' }));
					ULS.SendTraceTag(2757402U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Additional client callable proxy library path found: {0}", new object[] { resultPath });
					yield return resultPath;
				}
			}
			yield break;
		}

		// Token: 0x0600BFAA RID: 49066 RVA: 0x004D83E0 File Offset: 0x004D65E0
		private static List<SPClientServiceHost.ServerStubAssemblyInfo> GetRegisteredClientCallableProxyLibrariesFromSetupDirectory()
		{
			List<SPClientServiceHost.ServerStubAssemblyInfo> list = new List<SPClientServiceHost.ServerStubAssemblyInfo>();
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config\\clientcallable");
			list.AddRange(SPClientServiceHost.GetRegisteredClientCallableProxyLibrariesFromFolder(currentGenericSetupPath));
			foreach (string text in SPClientServiceHost.GetAdditionalPathsFromRegistryKey())
			{
				list.AddRange(SPClientServiceHost.GetRegisteredClientCallableProxyLibrariesFromFolder(text));
			}
			return list;
		}

		// Token: 0x0600BFAB RID: 49067 RVA: 0x004D863C File Offset: 0x004D683C
		private static IEnumerable<SPClientServiceHost.ServerStubAssemblyInfo> GetRegisteredClientCallableProxyLibrariesFromFolder(string folder)
		{
			if (Directory.Exists(folder))
			{
				DirectoryInfo dir = new DirectoryInfo(folder);
				foreach (FileInfo fi in dir.GetFiles("proxylibrary.*.xml"))
				{
					SPClientServiceHost.ServerStubAssemblyInfo stubInfo;
					if (SPClientServiceHost.TryGetServerStubAssemblyInfo(fi.FullName, out stubInfo))
					{
						yield return stubInfo;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(1819948391U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Directory {0} does not exist.", new object[] { folder });
			}
			yield break;
		}

		// Token: 0x0600BFAC RID: 49068 RVA: 0x004D865C File Offset: 0x004D685C
		private static bool TryGetServerStubAssemblyInfo(string fileName, out SPClientServiceHost.ServerStubAssemblyInfo stubInfo)
		{
			ULS.SendTraceTag(1819948388U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Reading client callable proxy library name from {0}.", new object[] { fileName });
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlReader xmlReader = XmlReader.Create(fileName))
				{
					xmlDocument.Load(xmlReader);
				}
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(2757403U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Failed to parse the XML file {0}: {1}.", new object[]
				{
					fileName,
					ex.ToString()
				});
				stubInfo = null;
				return false;
			}
			XmlNode xmlNode = xmlDocument.DocumentElement.SelectSingleNode("AssemblyName");
			if (xmlNode != null)
			{
				ULS.SendTraceTag(1819948389U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Get the client callable proxy library name {0} from file {1}.", new object[] { xmlNode.InnerText, fileName });
				stubInfo = new SPClientServiceHost.ServerStubAssemblyInfo();
				stubInfo.Name = xmlNode.InnerText.Trim();
				if (xmlNode.Attributes["SupportAppAuth"] != null)
				{
					string value = xmlNode.Attributes["SupportAppAuth"].Value;
					bool flag;
					if (bool.TryParse(value, out flag))
					{
						stubInfo.SupportAppAuth = flag;
					}
					else
					{
						ULS.SendTraceTag(1073686U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot parse SupportAppAuth attribute value {0} in file {1}.", new object[] { value, fileName });
					}
				}
				if (xmlNode.Attributes["IsFlightalbe"] != null)
				{
					string value2 = xmlNode.Attributes["IsFlightalbe"].Value;
					bool flag2;
					if (bool.TryParse(value2, out flag2))
					{
						stubInfo.IsFlightalbe = flag2;
					}
					else
					{
						ULS.SendTraceTag(19202708U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot parse IsFlightable attribute value {0} in file {1}.", new object[] { value2, fileName });
					}
				}
				return true;
			}
			ULS.SendTraceTag(1819948390U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Unexpected, "Cannot find AssemblyName element in file {0}.", new object[] { fileName });
			stubInfo = null;
			return false;
		}

		// Token: 0x1700398C RID: 14732
		// (get) Token: 0x0600BFAD RID: 49069 RVA: 0x004D8868 File Offset: 0x004D6A68
		public override ClientCallableSettings ClientCallableSettings
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_settings;
			}
		}

		// Token: 0x1700398D RID: 14733
		// (get) Token: 0x0600BFAE RID: 49070 RVA: 0x004D8870 File Offset: 0x004D6A70
		public override ClientRequestServiceSettings ClientRequestServiceSettings
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this.m_serviceSettings == null)
				{
					this.m_serviceSettings = new ClientRequestServiceSettings();
					int num = SPWebService.ContentService.ClientRequestServiceSettings.MaxReceivedMessageSize;
					if (SPWebApplication.Context != null)
					{
						int num2 = Math.Min(SPWebApplication.Context.MaximumFileSize, 250);
						int num3 = num2 * 1024 * 1024;
						if (num <= 0 || num > num3)
						{
							num = num3;
						}
					}
					this.m_serviceSettings.MaxReceivedMessageSize = num;
					this.m_serviceSettings.MaxParseMessageSize = SPWebService.ContentService.ClientRequestServiceSettings.MaxParseMessageSize;
				}
				return this.m_serviceSettings;
			}
		}

		// Token: 0x0600BFAF RID: 49071 RVA: 0x004D8908 File Offset: 0x004D6B08
		internal override bool IsFeatureEnabled(ClientServiceExpFeatureId featureId)
		{
			switch (featureId)
			{
			case ClientServiceExpFeatureId.GraphSlaExceededMarker:
				return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomGraphSlaExceededMarker, null, null);
			case ClientServiceExpFeatureId.CheckBaseClassRestful:
				return !SPKillSwitch.IsActivated(SPClientServiceHost.s_CheckBaseClassRestfulKillSwitch, "4/6/2016", "OEP_CsomRest_CheckBaseClassRestful");
			case ClientServiceExpFeatureId.ExpandoFieldQuery:
				return !SPKillSwitch.IsActivated(SPClientServiceHost.s_ExpandoFieldQueryKillSwitch, "4/19/2016", "OEP_CsomRest_ExpandoFieldQuery");
			case ClientServiceExpFeatureId.MultiValueNullToEmptyArray:
				return DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.CsomRestMultiValueNullToEmptyArray, null, null) || SPClientServiceHost.ClientExpectsMultiValueNullToEmptyArray();
			case ClientServiceExpFeatureId.MicroService:
				return true;
			default:
				return base.IsFeatureEnabled(featureId);
			}
		}

		// Token: 0x0600BFB0 RID: 49072 RVA: 0x004D8990 File Offset: 0x004D6B90
		internal static bool ClientExpectsMultiValueNullToEmptyArray()
		{
			if (!SPKillSwitch.IsActivated(SPClientServiceHost.s_ClientExpectMultiValueNullToEmptyArrayKillSwitch, "11/15/2016", "OEP_CsomRest_ClientExpectEmptyArray"))
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Request != null)
				{
					if (httpContext.Request.Headers != null && string.Equals(httpContext.Request.Headers["ODataCompliant"], "1", StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
					string userAgent = httpContext.Request.UserAgent;
					if (userAgent != null)
					{
						foreach (string text in SPClientServiceHost.s_clientUserAgentsExpectingEmptyArray)
						{
							if (userAgent.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
							{
								return true;
							}
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600BFB1 RID: 49073 RVA: 0x004D8A3C File Offset: 0x004D6C3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void SendTraceTag(uint tagId, TraceLevel traceLevel, string message)
		{
			if (traceLevel == TraceLevel.Off)
			{
				return;
			}
			ULSTraceLevel ulstraceLevel = this.GetULSTraceLevel(traceLevel);
			ULS.SendTraceTag(tagId, ULSCat.msoulscat_WSS_Csom, ulstraceLevel, message);
		}

		// Token: 0x0600BFB2 RID: 49074 RVA: 0x004D8A64 File Offset: 0x004D6C64
		public override void SendQosMessage(string message, bool failed, bool cumulative)
		{
			ULS.SendTraceTag(24174741U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Medium, "Message={0},Failed={1},Cumulative={2}", new object[] { message, failed, cumulative });
			ExperimentDownloadLog experimentDownloadLog = new ExperimentDownloadLog(message, !failed, cumulative);
			experimentDownloadLog.WriteLog();
		}

		// Token: 0x0600BFB3 RID: 49075 RVA: 0x004D8AB8 File Offset: 0x004D6CB8
		private ULSTraceLevel GetULSTraceLevel(TraceLevel traceLevel)
		{
			ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
			switch (traceLevel)
			{
			case TraceLevel.Error:
				ulstraceLevel = ULSTraceLevel.High;
				break;
			case TraceLevel.Warning:
				ulstraceLevel = ULSTraceLevel.Medium;
				break;
			case TraceLevel.Info:
				ulstraceLevel = ULSTraceLevel.Medium;
				break;
			}
			return ulstraceLevel;
		}

		// Token: 0x0600BFB4 RID: 49076 RVA: 0x004D8AF0 File Offset: 0x004D6CF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool ShouldTrace(TraceLevel traceLevel)
		{
			ULSTraceLevel ulstraceLevel = this.GetULSTraceLevel(traceLevel);
			return ULS.ShouldTrace(ULSCat.msoulscat_WSS_Csom, ulstraceLevel);
		}

		// Token: 0x1700398E RID: 14734
		// (get) Token: 0x0600BFB5 RID: 49077 RVA: 0x004D8B10 File Offset: 0x004D6D10
		protected internal override string TraceCorrelationId
		{
			get
			{
				return ULS.CorrelationGetVisibleID().ToString();
			}
		}

		// Token: 0x0600BFB6 RID: 49078 RVA: 0x004D8B30 File Offset: 0x004D6D30
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType monitoredScopeType)
		{
			return this.CreateMonitoredScope(name, monitoredScopeType, null);
		}

		// Token: 0x0600BFB7 RID: 49079 RVA: 0x004D8B3C File Offset: 0x004D6D3C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override IClientServiceMonitoredScope CreateMonitoredScope(string name, MonitoredScopeType monitoredScopeType, string description)
		{
			using (new SPMonitoredScope("Initializing IO Completion Scope"))
			{
			}
			if (monitoredScopeType != MonitoredScopeType.AzureTelemetry)
			{
				int num = SPWebService.ContentService.ClientRequestServiceSettings.ExecutionTimeVerboseLoggingThreshold;
				if (num <= 0)
				{
					num = 50;
				}
				int num2 = SPWebService.ContentService.ClientRequestServiceSettings.SqlQueryVerboseLoggingThreshold;
				if (num2 <= 0)
				{
					num2 = 10;
				}
				return new SPClientServiceHost.SPClientServiceActionMonitoredScope(monitoredScopeType, name, (uint)num, this, description, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(num2),
					new SPExecutionTimeCounter((uint)num)
				});
			}
			if (SPGlobal.IsSPO)
			{
				ULS.SendTraceTag(7376931U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] SPO - ENABLED.");
				return new SPAzureTelemetryMonitoredScope("Microsoft_FileServices", "SPO-SPClientServiceHost", name);
			}
			ULS.SendTraceTag(7376960U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] On-prem - NOT enabled.");
			return base.CreateMonitoredScope(name, MonitoredScopeType.Default);
		}

		// Token: 0x0600BFB8 RID: 49080 RVA: 0x004D8C14 File Offset: 0x004D6E14
		internal void AddActionUsageEntry(SPClientServiceActionUsageEntry usageEntry)
		{
			if (usageEntry != null)
			{
				this.m_actions.Add(usageEntry);
			}
		}

		// Token: 0x0600BFB9 RID: 49081 RVA: 0x004D8C28 File Offset: 0x004D6E28
		protected internal override void LogRequestScopeException(Exception ex)
		{
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ULSRunTimeTraceCacheCsomRest, null, null) && SPUtility.CheckTraceCacheFilter())
			{
				ULS.MarkNeedFlushTraceCacheOnError();
			}
			if (this.UsageMonitorEnabled)
			{
				this.m_exceptionDetails = ex.ToString();
				ErrorInformation errorInformation = ClientMethodsProcessor.GetErrorInformation(ex, this);
				if (errorInformation != null)
				{
					this.m_errorCode = errorInformation.ErrorCode;
				}
			}
		}

		// Token: 0x0600BFBA RID: 49082 RVA: 0x004D8C7A File Offset: 0x004D6E7A
		internal override void SetServiceRequestApplicationName(string applicationName)
		{
			this.m_applicationName = applicationName;
		}

		// Token: 0x040070C8 RID: 28872
		private const string XNameSupportAppAuth = "SupportAppAuth";

		// Token: 0x040070C9 RID: 28873
		private const string XNameIsFlightable = "IsFlightalbe";

		// Token: 0x040070CA RID: 28874
		private const string ServerStubName = "ServerStub";

		// Token: 0x040070CB RID: 28875
		private const string ClientTagHeaderName = "X-ClientService-ClientTag";

		// Token: 0x040070CC RID: 28876
		private const string ServerStateHeaderName = "X-SP-SERVERSTATE";

		// Token: 0x040070CD RID: 28877
		private const int HttpStatusCodeLocked = 423;

		// Token: 0x040070CE RID: 28878
		private const int HttpStatusCodeTooManyRequests = 429;

		// Token: 0x040070CF RID: 28879
		private const string HttpStatusTooManyRequests = "Too Many Requests";

		// Token: 0x040070D0 RID: 28880
		private const string ADDITIONALCLIENTCALLABLEPROXYLIBRARIES = "AdditionalClientcallableProxyLibraries";

		// Token: 0x040070D1 RID: 28881
		private const int MinExecutionDurationMillisecond = 1;

		// Token: 0x040070D2 RID: 28882
		private const int MaximumFileSizeLimitInMB = 250;

		// Token: 0x040070D3 RID: 28883
		private const string ODataCompliantHeaderName = "ODataCompliant";

		// Token: 0x040070D4 RID: 28884
		private static readonly string[] BypassOpenWebPermissionCheckUriWhiteList = new string[] { "sp.oauth.nativeclient/authenticate", "GroupSiteManager/Create", "GroupSiteManager/GetSiteStatus", "GroupSiteManager/Notebook", "SPHomeService/Context" };

		// Token: 0x040070D5 RID: 28885
		private static readonly string[] BypassOpenWebPermissionCheckPrefixWhiteList = new string[] { "v2.0/" };

		// Token: 0x040070D6 RID: 28886
		private static readonly string[] BypassOpenWebPermissionCheckPrefixWhiteList_KillSwitchOnly = new string[] { "v2.0/drives/", "v2.0/drives(", "v2.0/sites/", "v2.0/sites(", "v2.0/sharePoint:", "v2.0/sharePoint/sites/", "v2.0/sharePoint/sites(", "v2.0/shares/", "v2.0/shares(" };

		// Token: 0x040070D7 RID: 28887
		private static readonly Regex RenderListDataRegex = new Regex(".*/RenderListDataAsStream");

		// Token: 0x040070D8 RID: 28888
		private ClientServiceHost m_previous;

		// Token: 0x040070D9 RID: 28889
		private SPObjectModelTypeCollection m_restrictedTypes;

		// Token: 0x040070DA RID: 28890
		private bool m_needsCheckBlockedGetProperty;

		// Token: 0x040070DB RID: 28891
		private bool m_needsCheckBlockedSetProperty;

		// Token: 0x040070DC RID: 28892
		private bool m_needsCheckBlockedMethod;

		// Token: 0x040070DD RID: 28893
		private SPObjectModelTypeCollection m_anonymousRestrictedTypes;

		// Token: 0x040070DE RID: 28894
		private bool m_anonymousNeedsCheckBlockedGetProperty;

		// Token: 0x040070DF RID: 28895
		private bool m_anonymousNeedsCheckBlockedSetProperty;

		// Token: 0x040070E0 RID: 28896
		private bool m_anonymousNeedsCheckBlockedMethod;

		// Token: 0x040070E1 RID: 28897
		private ClientCallableSettings m_settings;

		// Token: 0x040070E2 RID: 28898
		private ClientRequestServiceSettings m_serviceSettings;

		// Token: 0x040070E3 RID: 28899
		private bool? m_catchAccessDeniedExceptionOrignalValue;

		// Token: 0x040070E4 RID: 28900
		private SPMaxSPRequestResourcesScope m_sprequestResourcesScope;

		// Token: 0x040070E5 RID: 28901
		private string m_restPath;

		// Token: 0x040070E6 RID: 28902
		private SPWeb m_web;

		// Token: 0x040070E7 RID: 28903
		private static HashSet<Assembly> s_appAuthAssemblies;

		// Token: 0x040070E8 RID: 28904
		private static bool s_shouldChargeResource;

		// Token: 0x040070E9 RID: 28905
		private Stopwatch m_stopwatch;

		// Token: 0x040070EA RID: 28906
		private List<SPClientServiceActionUsageEntry> m_actions;

		// Token: 0x040070EB RID: 28907
		private Guid m_requestId;

		// Token: 0x040070EC RID: 28908
		private bool m_usageMonitorEnabled;

		// Token: 0x040070ED RID: 28909
		private int m_executionTimeThreshold;

		// Token: 0x040070EE RID: 28910
		private string m_exceptionDetails = "";

		// Token: 0x040070EF RID: 28911
		private int m_errorCode;

		// Token: 0x040070F0 RID: 28912
		private bool m_isRestRequest;

		// Token: 0x040070F1 RID: 28913
		private bool m_logActionsIfHasRequestException;

		// Token: 0x040070F2 RID: 28914
		private DateTime m_startTime;

		// Token: 0x040070F3 RID: 28915
		private string m_applicationName = "";

		// Token: 0x040070F4 RID: 28916
		private SPClientServiceRequestUsageEntry m_usageEntry;

		// Token: 0x040070F5 RID: 28917
		private bool m_hasUseRemoteAPIs;

		// Token: 0x040070F6 RID: 28918
		private bool m_isSignInAnonymousUser;

		// Token: 0x040070F7 RID: 28919
		private bool m_shouldAdditionallyCheckUseRemoteAPIs;

		// Token: 0x040070F8 RID: 28920
		internal static readonly Guid ClearWwwAuthenticateHeaderNtlm = new Guid("c811fd89-f309-43f2-9cf6-1ca762c73ae3");

		// Token: 0x040070F9 RID: 28921
		internal static readonly Guid VroomXGeoKillSwitch_WebPermissionCheck = new Guid("9ABA1BB7-02DC-45C5-942C-49D72836174F");

		// Token: 0x040070FA RID: 28922
		private static readonly Guid LogMissedCorsProcessingKillSwitch = Guid.Parse("85bc6a9c-4a94-4536-93f7-d3f6dcf3b362");

		// Token: 0x040070FB RID: 28923
		private static char[] s_commaSeparator = new char[] { ',' };

		// Token: 0x040070FC RID: 28924
		private static char[] s_equalsSeparator = new char[] { '=' };

		// Token: 0x040070FD RID: 28925
		private Dictionary<Type, ServerStub> m_typeToServerProxyMap = new Dictionary<Type, ServerStub>();

		// Token: 0x040070FE RID: 28926
		private Dictionary<Assembly, Dictionary<Type, ServerStub>> m_assemblyToTypeMap = new Dictionary<Assembly, Dictionary<Type, ServerStub>>();

		// Token: 0x040070FF RID: 28927
		private static HashSet<string> s_flightalbeTypeHashSet = new HashSet<string>();

		// Token: 0x04007100 RID: 28928
		private static readonly Guid s_CheckBaseClassRestfulKillSwitch = new Guid("824dee49-4c00-4ab4-8453-75c52b543b01");

		// Token: 0x04007101 RID: 28929
		private static readonly Guid s_ExpandoFieldQueryKillSwitch = new Guid("c0dd8130-b38a-4fba-bafe-fe1912d7eca0");

		// Token: 0x04007102 RID: 28930
		private static readonly Guid s_ClientExpectMultiValueNullToEmptyArrayKillSwitch = new Guid("9475a37f-9d99-4986-8c27-19b0ff0e1bfd");

		// Token: 0x04007103 RID: 28931
		private static string[] s_clientUserAgentsExpectingEmptyArray = new string[] { "Microsoft.Data.Mashup" };

		// Token: 0x020012EE RID: 4846
		private class SPClientServiceActionMonitoredScope : SPMonitoredScope, IClientServiceMonitoredScope, IDisposable
		{
			// Token: 0x0600BFBC RID: 49084 RVA: 0x004D8DE4 File Offset: 0x004D6FE4
			public SPClientServiceActionMonitoredScope(MonitoredScopeType monitoredScopeType, string name, uint maximumExecutionTime, SPClientServiceHost clientServiceHost, string description, params ISPScopedPerformanceMonitor[] monitors)
				: base(name, maximumExecutionTime, monitors)
			{
				this.m_monitoredScopeType = monitoredScopeType;
				this.m_name = name;
				this.m_description = description;
				if (clientServiceHost == null)
				{
					throw new ArgumentNullException("clientServiceHost");
				}
				this.m_clientServiceHost = clientServiceHost;
				this.m_usageEntry = new SPClientServiceActionUsageEntry();
				int num = ((this.m_clientServiceHost.m_actions != null) ? this.m_clientServiceHost.m_actions.Count : 0);
				this.m_usageEntry.ActionOrder = num + 1;
				if (monitoredScopeType == MonitoredScopeType.Api)
				{
					ULS.SendTraceTag(1664732U, ULSCat.msoulscat_WSS_CsomApi, ULSTraceLevel.Verbose, "Entering " + name);
					return;
				}
				ULS.SendTraceTag(2185099U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Entering " + name);
			}

			// Token: 0x0600BFBD RID: 49085 RVA: 0x004D8EA0 File Offset: 0x004D70A0
			public void LogException(Exception ex)
			{
				ULS.SendTraceTag(1872923U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.High, "Exception occured in scope {0}. Exception={1}", new object[]
				{
					this.m_name,
					ex.ToString()
				});
				if (this.m_clientServiceHost.UsageMonitorEnabled)
				{
					this.m_usageEntry.ExceptionDetails = ex.ToString();
					ErrorInformation errorInformation = ClientMethodsProcessor.GetErrorInformation(ex, this.m_clientServiceHost);
					if (errorInformation != null)
					{
						this.m_usageEntry.ErrorCode = errorInformation.ErrorCode;
					}
				}
			}

			// Token: 0x0600BFBE RID: 49086 RVA: 0x004D8F1C File Offset: 0x004D711C
			protected override void OnDisposing()
			{
				base.OnDisposing();
				if (this.m_monitoredScopeType == MonitoredScopeType.Api)
				{
					ULS.SendTraceTag(1664733U, ULSCat.msoulscat_WSS_CsomApi, ULSTraceLevel.Verbose, "Leaving " + this.m_name);
				}
				else
				{
					ULS.SendTraceTag(2185100U, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Leaving " + this.m_name);
				}
				if (this.m_clientServiceHost.UsageMonitorEnabled && this.m_monitoredScopeType == MonitoredScopeType.Api)
				{
					this.m_usageEntry.RequestId = this.m_clientServiceHost.RequestId;
					this.m_usageEntry.ActionName = this.m_name.ToLowerInvariant();
					ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = base.GetMonitor<SPExecutionTimeCounter>();
					this.m_usageEntry.Duration = Convert.ToInt64(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					this.m_usageEntry.StartTime = ((SPExecutionTimeCounter)ispscopedPerformanceMonitor).StartTime;
					ispscopedPerformanceMonitor = base.GetMonitor<SPSqlQueryCounter>();
					this.m_usageEntry.QueryCount = Convert.ToInt32(ispscopedPerformanceMonitor.Value, CultureInfo.InvariantCulture);
					this.m_usageEntry.QueryDurationSum = Convert.ToInt64((ispscopedPerformanceMonitor as SPSqlQueryCounter).TotalDuration);
					ispscopedPerformanceMonitor = base.GetMonitor<SPCPUCycleCounter>();
					this.m_usageEntry.CPUDuration = Convert.ToInt64((ispscopedPerformanceMonitor as SPCPUCycleCounter).ValueInMS);
					ispscopedPerformanceMonitor = base.GetMonitor<SPMemoryCounter>();
					if (ispscopedPerformanceMonitor != null)
					{
						this.m_usageEntry.ManagedMemoryBytes = (ispscopedPerformanceMonitor as SPMemoryCounter).ManagedBytes;
						this.m_usageEntry.ManagedMemoryBytesLOH = (ispscopedPerformanceMonitor as SPMemoryCounter).ManagedBytesLOH;
					}
					if (!string.IsNullOrEmpty(this.m_description))
					{
						this.m_usageEntry.Description = this.m_description;
					}
					this.m_clientServiceHost.AddActionUsageEntry(this.m_usageEntry);
				}
			}

			// Token: 0x04007104 RID: 28932
			private MonitoredScopeType m_monitoredScopeType;

			// Token: 0x04007105 RID: 28933
			private string m_name;

			// Token: 0x04007106 RID: 28934
			private string m_description;

			// Token: 0x04007107 RID: 28935
			private SPClientServiceActionUsageEntry m_usageEntry;

			// Token: 0x04007108 RID: 28936
			private SPClientServiceHost m_clientServiceHost;
		}

		// Token: 0x020012EF RID: 4847
		private class ServerStubAssemblyInfo
		{
			// Token: 0x04007109 RID: 28937
			public string Name;

			// Token: 0x0400710A RID: 28938
			public bool SupportAppAuth;

			// Token: 0x0400710B RID: 28939
			public bool IsFlightalbe;
		}
	}
}
