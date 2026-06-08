using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Security;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Cobalt;
using Microsoft.Exchange.OfficeGraph.SpoolsScaleOutMapper.MailboxMapper;
using Microsoft.Office.Audit;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Activities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.UserLicensing;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.AzureTelemetry;
using Microsoft.SharePoint.CilHelper;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Services;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Instrumentation.DataContract;
using Microsoft.SharePoint.Instrumentation.Utilities;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FD3 RID: 4051
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPRequestModule : IHttpModule
	{
		// Token: 0x0600A44A RID: 42058 RVA: 0x0042733C File Offset: 0x0042553C
		static SPRequestModule()
		{
			CallContext.Slot.Current = CallContext.Slot.Chain.Create(new AspCallContextSlot(), CallContext.Slot.Current);
		}

		// Token: 0x1700320C RID: 12812
		// (get) Token: 0x0600A44B RID: 42059 RVA: 0x004279CC File Offset: 0x00425BCC
		private bool EnabledRecordingFirstChanceException
		{
			get
			{
				bool flag = false;
				string text = Path.Combine(SPAdministrationServiceUtilities.ConfigurationDirectoryPath, "EnabledRecordingExceptions.ini");
				try
				{
					if (global::System.IO.File.Exists(text))
					{
						using (StreamReader streamReader = new StreamReader(text))
						{
							while (!streamReader.EndOfStream)
							{
								string text2 = streamReader.ReadLine().Trim();
								if (!string.IsNullOrEmpty(text2))
								{
									string[] array = text2.Split("=".ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
									int num;
									string text3;
									if (array.Length == 2 && int.TryParse(array[1].Trim(), out num) && (text3 = array[0].Trim()) != null)
									{
										if (!(text3 == "TooManyExceptionsThreshold"))
										{
											if (text3 == "FirstChanceExceptionSamplingInterval")
											{
												this.c_FirstChanceExceptionSamplingInterval = num;
											}
										}
										else
										{
											this.c_TooManyExceptionsThreshold = num;
										}
									}
								}
							}
						}
						flag = true;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7164056U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Cannot find flag file for recording exceptions due to {0}", new object[] { ex });
				}
				return flag;
			}
		}

		// Token: 0x1700320D RID: 12813
		// (get) Token: 0x0600A44C RID: 42060 RVA: 0x00427AE0 File Offset: 0x00425CE0
		internal static string[] PathsToRewrite
		{
			get
			{
				return SPRequestModule.s_PathsToRewrite;
			}
		}

		// Token: 0x1700320E RID: 12814
		// (get) Token: 0x0600A44D RID: 42061 RVA: 0x00427AE7 File Offset: 0x00425CE7
		internal static SPPerformanceInspector PerformanceInspector
		{
			get
			{
				return SPRequestModule._PerformanceInspector;
			}
		}

		// Token: 0x0600A44E RID: 42062 RVA: 0x00427AF0 File Offset: 0x00425CF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IHttpModule.Init(HttpApplication app)
		{
			if (app is SPHttpApplication)
			{
				if (!SPRequestModule.s_virtualPathProviderInitialized)
				{
					lock (SPRequestModule.s_virtualServerDataInitializedSyncObject)
					{
						if (!SPRequestModule.s_virtualPathProviderInitialized)
						{
							Dictionary<string, SPRequestModule.ExclusionAttributes> dictionary = new Dictionary<string, SPRequestModule.ExclusionAttributes>(StringComparer.OrdinalIgnoreCase);
							dictionary["/app_themes"] = SPRequestModule.ExclusionAttributes.Folder;
							dictionary["/app_browsers"] = SPRequestModule.ExclusionAttributes.Folder;
							dictionary["/defaultwsdlhelpgenerator.aspx"] = SPRequestModule.ExclusionAttributes.File;
							dictionary["/clientaccesspolicy.xml"] = SPRequestModule.ExclusionAttributes.File;
							dictionary["/crossdomain.xml"] = SPRequestModule.ExclusionAttributes.File;
							VirtualPathProvider virtualPathProvider = HostingEnvironment.VirtualPathProvider;
							if (virtualPathProvider != null && virtualPathProvider.DirectoryExists("/"))
							{
								VirtualDirectory directory = virtualPathProvider.GetDirectory("/");
								if (directory != null)
								{
									IEnumerable children = directory.Children;
									if (children != null)
									{
										foreach (object obj2 in children)
										{
											VirtualFileBase virtualFileBase = (VirtualFileBase)obj2;
											string text = virtualFileBase.VirtualPath;
											text = text.TrimEnd(new char[] { '/' });
											SPRequestModule.ExclusionAttributes exclusionAttributes = (SPRequestModule.ExclusionAttributes)0;
											if (virtualFileBase.IsDirectory)
											{
												exclusionAttributes |= SPRequestModule.ExclusionAttributes.Folder;
											}
											else
											{
												exclusionAttributes |= SPRequestModule.ExclusionAttributes.File;
											}
											dictionary[text] = exclusionAttributes;
										}
									}
								}
							}
							SPRequestModule.s_excludedFileList = dictionary;
							SPVirtualPathProvider spvirtualPathProvider = new SPVirtualPathProvider();
							HostingEnvironment.RegisterVirtualPathProvider(spvirtualPathProvider);
							SPRequestModule.s_virtualPathProviderInitialized = true;
						}
						SPTemplateFileSystemWatcher.Local.Initialize();
						SPPerformanceCounterAgent spperformanceCounterAgent = SPPerformanceCounterAgent.Current;
						SPAudit.Initialize();
					}
				}
				if (!SPGlobal.IsSPO)
				{
					ULS.SendTraceTag(7376929U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] On-prem - NOT enabled.");
					app.BeginRequest += RequestInstrumentationScopeManager.WrapBeginRequestEventHandler(new EventHandler(this.BeginRequestHandler));
					app.PostAuthenticateRequest += this.PostAuthenticateRequestHandler;
					app.PostAuthorizeRequest += this.PostAuthorizeRequestHandler;
					app.PostResolveRequestCache += this.PostResolveRequestCacheHandler;
					app.AcquireRequestState += this.AcquireRequestStateHandler;
					app.PostAcquireRequestState += this.PostAcquireRequestStateHandler;
					app.PreRequestHandlerExecute += this.PreRequestExecuteAppHandler;
					app.PreSendRequestHeaders += this.PreSendRequestHeaders;
					app.Error += this.ErrorAppHandler;
					app.PostLogRequest += this.PostLogRequestHandler;
					app.EndRequest += RequestInstrumentationScopeManager.WrapEndRequestEventHandler(new EventHandler(this.EndRequestHandler));
				}
				else
				{
					ULS.SendTraceTag(7376930U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Verbose, "[Azure Telemetry] SPO - enabled.");
					app.BeginRequest += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.BeginRequestHandler", RequestInstrumentationScopeManager.WrapBeginRequestEventHandler(new EventHandler(this.BeginRequestHandler)));
					app.PostAuthenticateRequest += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PostAuthenticateRequestHandler", new EventHandler(this.PostAuthenticateRequestHandler));
					app.PostAuthorizeRequest += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PostAuthorizeRequestHandler", new EventHandler(this.PostAuthorizeRequestHandler));
					app.PostResolveRequestCache += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PostResolveRequestCacheHandler", new EventHandler(this.PostResolveRequestCacheHandler));
					app.AcquireRequestState += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.AcquireRequestStateHandler", new EventHandler(this.AcquireRequestStateHandler));
					app.PostAcquireRequestState += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PostAcquireRequestStateHandler", new EventHandler(this.PostAcquireRequestStateHandler));
					app.PreRequestHandlerExecute += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PreRequestExecuteAppHandler", new EventHandler(this.PreRequestExecuteAppHandler));
					app.PreSendRequestHeaders += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PreSendRequestHeaders", new EventHandler(this.PreSendRequestHeaders));
					app.Error += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.ErrorAppHandler", new EventHandler(this.ErrorAppHandler));
					app.PostLogRequest += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.PostLogRequestHandler", new EventHandler(this.PostLogRequestHandler));
					app.EndRequest += SPAzureTelemetryMonitoredScope.WrapEventHandler("Microsoft_FileServices", "SPO-SPRequestModule", "Http.EndRequestHandler", RequestInstrumentationScopeManager.WrapEndRequestEventHandler(new EventHandler(this.EndRequestHandler)));
				}
				ULS.SendTraceTag(5306048U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Initialized http module in app domain {0} ({1})", new object[]
				{
					AppDomain.CurrentDomain.FriendlyName,
					AppDomain.CurrentDomain.Id
				});
			}
		}

		// Token: 0x0600A44F RID: 42063 RVA: 0x00427F94 File Offset: 0x00426194
		private void EnsureInitialize()
		{
			if (!SPRequestModule.s_UnhandledExceptionHandlerInitialized)
			{
				lock (SPRequestModule.s_virtualServerDataInitializedSyncObject)
				{
					if (!SPRequestModule.s_UnhandledExceptionHandlerInitialized)
					{
						AppDomain currentDomain = AppDomain.CurrentDomain;
						if (currentDomain != null)
						{
							currentDomain.UnhandledException += this.UnhandledExceptionHandler;
							SPRequestModule.s_UnhandledExceptionHandlerInitialized = true;
							if (this.EnabledRecordingFirstChanceException)
							{
								currentDomain.FirstChanceException += this.FirstChanceExceptionHandler;
							}
						}
					}
				}
			}
			if (!SPRequestModule.s_UnobservedTaskExceptionInitialized)
			{
				lock (SPRequestModule.s_virtualServerDataInitializedSyncObject)
				{
					if (!SPRequestModule.s_UnobservedTaskExceptionInitialized)
					{
						TaskScheduler.UnobservedTaskException += this.UnobservedTaskExceptionHandler;
						SPRequestModule.s_UnobservedTaskExceptionInitialized = true;
					}
				}
			}
			if (!SPRequestModule.s_virtualServerDataInitialized)
			{
				lock (SPRequestModule.s_virtualServerDataInitializedSyncObject)
				{
					if (!SPRequestModule.s_virtualServerDataInitialized)
					{
						if (!SPFarm.Joined || !(null != SPFarm.Local))
						{
							throw new WebPartPageUserException(SPResource.GetString("NoConfigurationDatabaseFound", new object[0]));
						}
						SPAlternateUrl spalternateUrl;
						ISPSiteLookupInfo ispsiteLookupInfo;
						bool flag4;
						SPWebApplication spwebApplication = SPWebApplication.Lookup(SPFarm.Local, SPAlternateUrl.ContextUri, true, out spalternateUrl, out ispsiteLookupInfo, out flag4);
						if (null != spwebApplication)
						{
							SPRequestModule._WebApplicationId = spwebApplication.Id;
							SPRequestModule.s_LoginUrl = FormsAuthentication.LoginUrl;
							SPRequestModule.s_KeepSessionAuthenticatedCookieValue = spwebApplication.Id.ToString("B");
							if (spwebApplication is SPAdministrationWebApplication)
							{
								SPRequestModule.s_isAdminWebApp = true;
							}
							else
							{
								SPSecurity.s_AdministrationAllowedInCurrentProcess = new bool?(!spwebApplication.WebService.RemoteAdministratorAccessDenied);
								SPRequestModule._PerformanceInspector = SPPerformanceInspector.GetInspector(spwebApplication);
								if (spwebApplication.RequestManagementSettings == null)
								{
									ULS.SendTraceTag(106527U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Unexpected, "[SPRequestManagement] RequestManagementSettings was not found for application '{0}'", new object[] { spwebApplication.Name });
								}
								else
								{
									ULS.SendTraceTag(106528U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.Verbose, "[SPRequestManagement] RequestManagementSettings was found for application '{0}'", new object[] { spwebApplication.Name });
									SPRequestModule._RequestManagementSettingsId = spwebApplication.RequestManagementSettings.Id;
								}
							}
						}
						int num = SPProvisioningAssistant.s_AnonymousVtiBinDirectorySettings.Length;
						SPRequestModule.s_AnonymousVtiBinDirectories = new string[num];
						for (int i = 0; i < num; i++)
						{
							SPRequestModule.s_AnonymousVtiBinDirectories[i] = SPProvisioningAssistant.s_AnonymousVtiBinDirectorySettings[i].RequestPath;
						}
						num = SPProvisioningAssistant.s_AnonymousLayoutsDirectorySettings.Length;
						SPRequestModule.s_AnonymousLayoutsDirectories = new string[num];
						for (int j = 0; j < num; j++)
						{
							SPRequestModule.s_AnonymousLayoutsDirectories[j] = SPProvisioningAssistant.s_AnonymousLayoutsDirectorySettings[j].RequestPath;
						}
						SPRequestModule.s_virtualServerDataInitialized = true;
					}
				}
			}
			if (SPRequestModule.s_virtualServerDataInitialized && !this._moduleIntanceInitialized)
			{
				this._layoutsApp = new LayoutsApplication();
				this._soapApp = new SoapApplication();
				if (SPRequestModule.s_isAdminWebApp)
				{
					this._adminApp = new AdminApplication();
				}
				try
				{
					SQM.DpIncrementOne(SQMDP.DATAID_SERVERAPPLICATIONCOUNT);
					SQM.SetDpBitsOr(SQMDP.DATAID_SERVERAPPLICATION, 1U);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303600U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
				}
				try
				{
					if (SPGlobal.IsSPO)
					{
						new SPTagToCilHelper();
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(22057564U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Exception thrown while initializing SPTagToCilHelper: {0}", new object[] { ex2 });
				}
				this._moduleIntanceInitialized = true;
			}
			SPFarm local = SPFarm.Local;
			if (null != local && !local.ServerDebugFlags.Contains(53022))
			{
				if (SPFarm.Joined)
				{
					SPAlternateUrl spalternateUrl2;
					ISPSiteLookupInfo ispsiteLookupInfo2;
					bool flag5;
					SPWebApplication spwebApplication2 = SPWebApplication.Lookup(SPFarm.Local, SPAlternateUrl.ContextUri, true, out spalternateUrl2, out ispsiteLookupInfo2, out flag5);
					if (spwebApplication2 != null)
					{
						MachineKeyPersistedConfiguration.EnsureViewstateKeyUpgrade(spwebApplication2);
						return;
					}
					ULS.SendTraceTag(506222745U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Web application lookup returned null, skipping viewstate key upgrade.");
					return;
				}
				else
				{
					ULS.SendTraceTag(506222747U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Skip viewstate key upgrade due to virtual server may not be configured or the configDb may be down");
				}
			}
		}

		// Token: 0x0600A450 RID: 42064 RVA: 0x004283F0 File Offset: 0x004265F0
		private void WarmUpDistributedCaches()
		{
			try
			{
				string text = "DummyKeyForCacheWarmUp";
				SPUnifiedAppsDistributedCache.GetCacheObject(text, string.Empty);
				bool flag;
				SPCertificateValidatorCache.Current.TryGet(text, out flag);
				SPOAuth2SecurityTokenManager.RawSecurityToken rawSecurityToken;
				SPOAuthTokenDistributedCache.GetCacheObject(text, out rawSecurityToken);
				SPAnalyticsMailboxMappingCache.Current.GetObject<IMailboxMapper>(text);
				ULS.SendTraceTag(24663761U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Medium, "WarmUpDistributedCaches: Successfully warmed up the caches...");
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24663762U, ULSCat.msoulscat_WSS_DistributedCache, ULSTraceLevel.Unexpected, "WarmUpDistributedCaches: failed with exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0600A451 RID: 42065 RVA: 0x00428488 File Offset: 0x00426688
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IHttpModule.Dispose()
		{
		}

		// Token: 0x0600A452 RID: 42066 RVA: 0x0042848C File Offset: 0x0042668C
		internal static bool IsExcludedPath(string virtualPath, bool checkFullPath = false)
		{
			bool flag = false;
			if (virtualPath == null || virtualPath.StartsWith("~/"))
			{
				throw new ArgumentException("virtualPath");
			}
			if (checkFullPath)
			{
				if (SPRequestModule.s_excludedFileList != null)
				{
					using (Dictionary<string, SPRequestModule.ExclusionAttributes>.KeyCollection.Enumerator enumerator = SPRequestModule.s_excludedFileList.Keys.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							string text = enumerator.Current;
							if (virtualPath.Contains(text))
							{
								flag = true;
								break;
							}
						}
						return flag;
					}
				}
				flag = true;
			}
			else
			{
				virtualPath += '/';
				virtualPath = virtualPath.Substring(0, virtualPath.IndexOf('/', 1));
				if (SPRequestModule.s_excludedFileList == null || SPRequestModule.s_excludedFileList.ContainsKey(virtualPath))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A453 RID: 42067 RVA: 0x0042854C File Offset: 0x0042674C
		internal static bool IsUntrustedLayoutsPath(string virtualPath)
		{
			return SPRequestModule.IsExcludedPath(virtualPath, false) && (global::System.Web.HttpContext.Current == null || global::System.Web.HttpContext.Current.Items["PageControlAddUntrusted"] != null) && (string.Compare(virtualPath, "/_layouts/sharedwfform.aspx", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(virtualPath, "/_layouts/15/sharedwfform.aspx", StringComparison.OrdinalIgnoreCase) == 0);
		}

		// Token: 0x0600A454 RID: 42068 RVA: 0x00428604 File Offset: 0x00426804
		private void PreRequestExecuteAppHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595604U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PreRequestExecuteAppHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				ULS.SendTraceTag(2470539U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PreRequestExecuteAppHandler End");
				return;
			}
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext httpContext = ((httpApplication == null) ? null : httpApplication.Context);
			if (this.RequestPathIndex == SPRequestModule.PathIndex._layouts)
			{
				this._layoutsApp.Application_PreRequestHandlerExecute(oSender, ea);
			}
			else if (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._admin)
			{
				this._adminApp.Application_PreRequestHandlerExecute(oSender, ea);
			}
			else if (httpContext != null && httpContext.Request.ServerVariables["USE_ISAPI_MODULE"] == "1")
			{
				bool flag = false;
				bool flag2 = false;
				string text = SPHttpUtility.UrlPathEncode(httpContext.Request.RawUrl, flag2, true, ref flag);
				SPRequestModule.s_headerManager.AddIsapiHeaders(httpContext, text, httpContext.Request.Headers);
			}
			if (httpContext != null)
			{
				if (SPKillSwitch.IsActivated(SPRequestModule.EfficientThrottlingKillSwitchId, "5/5/2018", "More efficient throttling"))
				{
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
					{
						SPAggregateResourceTally.CheckCurrent(SPResourceKind.FrontEndCPU, 0);
					}, httpContext);
					if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(httpContext))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
						{
							SPAggregateResourceTally.CheckCurrent(SPResourceKind.AnonymousPageViews, 0);
						}, httpContext);
					}
					if (!SPKillSwitch.IsActivated(SPRequestModule.AnonymousRequestCountThrottlingHandlerKillSwitchId, "5/5/2017", "AnonymousRequestCountThrottlingHandler") && SPAnonymousResourceTallyCache.IsAnonymousRequest(httpContext))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
						{
							SPAggregateResourceTally.CheckCurrent(SPResourceKind.AnonymousRequests, 0);
						}, httpContext);
					}
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
					{
						SPAggregateResourceTally.CheckCurrent(SPResourceKind.NetworkIngressKB, 0);
					}, httpContext);
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
					{
						SPAggregateResourceTally.CheckCurrent(SPResourceKind.NetworkEgressKB, 0);
					}, httpContext);
				}
				else
				{
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.FrontEndCPU, 0), httpContext);
					if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(httpContext))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.AnonymousPageViews, 0), httpContext);
					}
					if (!SPKillSwitch.IsActivated(SPRequestModule.AnonymousRequestCountThrottlingHandlerKillSwitchId, "5/5/2017", "AnonymousRequestCountThrottlingHandler") && SPAnonymousResourceTallyCache.IsAnonymousRequest(httpContext))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.AnonymousRequests, 0), httpContext);
					}
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.NetworkIngressKB, 0), httpContext);
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.NetworkEgressKB, 0), httpContext);
					if (httpContext.Items.Contains("CompleteRequestWasCalled"))
					{
						return;
					}
				}
			}
			ULS.SendTraceTag(5595605U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PreRequestExecuteAppHandler End");
		}

		// Token: 0x0600A455 RID: 42069 RVA: 0x004288E0 File Offset: 0x00426AE0
		private void ErrorAppHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595606U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.ErrorAppHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			HttpApplication httpApplication = oSender as HttpApplication;
			if (httpApplication == null)
			{
				return;
			}
			global::System.Web.HttpContext context = httpApplication.Context;
			if (context == null)
			{
				return;
			}
			Exception ex = context.Error;
			if (ex == null)
			{
				return;
			}
			SPPageViewedAuditEntryTracker.SuppressPageViewed();
			HttpException ex2 = ex as HttpException;
			if (ex2 != null && 404 == ex2.GetHttpCode() && context.Request != null && context.Request.PhysicalPath != null && SystemWebFileUtil.IsSuspiciousPhysicalPath(context.Request.PhysicalPath))
			{
				ULS.SendTraceTag(22594691U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "ASP.NET raised 404 due to the path being suspicious. Returning, so that a standard 404 can be served.");
				return;
			}
			if (SPRequestModule.IsCsomRestRequest(context) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ULSRunTimeTraceCacheCsomRest, null, null) && SPUtility.CheckTraceCacheFilter())
			{
				ULS.MarkNeedFlushTraceCacheOnError();
			}
			Exception ex3 = ex;
			context.Items["HttpHandlerException"] = "1";
			while (ex.InnerException != null)
			{
				ex = ex.InnerException;
			}
			if (ex is UnauthorizedAccessException)
			{
				Page page = context.Handler as Page;
				if (page == null || ScriptManager.GetCurrent(page) == null || !ScriptManager.GetCurrent(page).IsInAsyncPostBack)
				{
					ULS.SendTraceTag(1112286U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "UnauthorizedAccessException for the request. 403 Forbidden will be returned. Error={0}", new object[] { ex3.Message + ex3.StackTrace });
					SPUtilityInternal.Send403(context, false);
				}
			}
			if (ex is HttpParseException || ex3 is HttpParseException)
			{
				bool flag = ex3 is HttpParseException;
				ULS.SendTraceTag(592233858U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Parse exception occured on {0}: {1}", new object[]
				{
					flag ? "original" : "innerEx",
					flag ? ex3.Message : ex.Message
				});
			}
			ULS.SendTraceTag(946758497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Application error when access {0}, Error={1}", new object[]
			{
				context.Request.FilePath,
				ex.Message + ex.StackTrace
			});
			if (ex is ViewStateException)
			{
				string text = "SPRequestModule encountered a ViewStateException";
				ULS.SendExceptionTag(7635712U, ULSCat.msoulscat_WSS_General, ex, text, new object[0]);
				SPReliabilityMonitorBase.WriteFailureTag(7635713U, text, null, default(Guid), SPLogType.Diagnostic, null, null, null, null, null);
			}
			bool flag2 = false;
			if (this.RequestPathIndex == SPRequestModule.PathIndex._layouts)
			{
				global::System.Web.HttpRequest request = context.Request;
				if (request != null && request.CurrentExecutionFilePath != null)
				{
					string text2 = request.CurrentExecutionFilePath.ToUpperInvariant();
					if (SPUtilityInternal.StsBinaryCompareIndexOf(text2, "ERROR.ASPX") != -1)
					{
						flag2 = true;
					}
					string text3 = SPThreadContext.Items["PageNeedsHighReliability"] as string;
					if (text3 != null)
					{
						string text4 = SPThreadContext.Items["RecoverFromMasterPageErrors"] as string;
						if (text4 == null)
						{
							try
							{
								SPThreadContext.Items["RecoverFromMasterPageErrors"] = "true";
								SPWeb contextWeb = SPControl.GetContextWeb(context);
								if (contextWeb != null)
								{
									SPWebPartManager webPartManager = contextWeb.WebPartManager;
									if (webPartManager != null)
									{
										webPartManager.Dispose();
										contextWeb.WebPartManager = null;
									}
								}
								httpApplication.Response.Clear();
								httpApplication.Server.ClearError();
								httpApplication.Server.Transfer(request.CurrentExecutionFilePath, true);
								return;
							}
							catch
							{
								SPThreadContext.Items["RecoverFromMasterPageErrors"] = null;
								SPThreadContext.Items["Recover_ErrorMessage"] = ex;
								goto IL_0372;
							}
						}
						if (text4 == "false")
						{
							SPThreadContext.Items["RecoverFromMasterPageErrors"] = null;
						}
						IL_0372:
						SPThreadContext.Items["PageNeedsHighReliability"] = null;
					}
				}
			}
			if (SPRequestModule.IsCsomRestRequest(context))
			{
				SoapApplication.HandleError(httpApplication, false);
			}
			else if (!this._exclusion || this.RequestPathIndex == SPRequestModule.PathIndex._layouts || (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._admin))
			{
				this.ErrorHandler(httpApplication, flag2);
			}
			else if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin || (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._vti_adm && this._soapApp != null))
			{
				this._soapApp.Application_Error(httpApplication);
			}
			ULS.SendTraceTag(5595607U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.ErrorAppHandler End");
		}

		// Token: 0x0600A456 RID: 42070 RVA: 0x00428D00 File Offset: 0x00426F00
		internal static bool IsCsomRestRequest(global::System.Web.HttpContext context)
		{
			return context != null && context.Request != null && context.Request.FilePath != null && (context.Request.FilePath.IndexOf("/_vti_bin/client.svc", StringComparison.OrdinalIgnoreCase) >= 0 || context.Request.FilePath.IndexOf("/_api", StringComparison.OrdinalIgnoreCase) >= 0);
		}

		// Token: 0x0600A457 RID: 42071 RVA: 0x00428D60 File Offset: 0x00426F60
		private static SPRequestModule.ClientSvcCallType DetermineClientSvcCallType(global::System.Web.HttpContext context)
		{
			SPRequestModule.ClientSvcCallType clientSvcCallType;
			if (SPRequestModule.IsCsomRestRequest(context))
			{
				if (context.Request.Path.IndexOf("/ProcessQuery", StringComparison.OrdinalIgnoreCase) >= 0 && SPUtility.StsCompareStrings(context.Request.RequestType, "POST"))
				{
					clientSvcCallType = SPRequestModule.ClientSvcCallType.CSOM;
				}
				else
				{
					clientSvcCallType = SPRequestModule.ClientSvcCallType.REST;
				}
			}
			else
			{
				clientSvcCallType = SPRequestModule.ClientSvcCallType.None;
			}
			return clientSvcCallType;
		}

		// Token: 0x0600A458 RID: 42072 RVA: 0x00428DB0 File Offset: 0x00426FB0
		internal void RewriteAndStorePath(global::System.Web.HttpContext context, string newFilePath)
		{
			this._originalPath = context.Request.FilePath;
			this._newPath = newFilePath;
			SPRequestModule.RewritePath(context, newFilePath);
			try
			{
				HttpRuntimeSection httpRuntimeSection = context.GetSection("system.web/httpRuntime") as HttpRuntimeSection;
				if (httpRuntimeSection != null)
				{
					context.Server.ScriptTimeout = (int)httpRuntimeSection.ExecutionTimeout.TotalSeconds;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(960000630U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "Application error when reset script timeout for {0}, Error={1}", new object[]
				{
					newFilePath,
					ex.ToString()
				});
			}
		}

		// Token: 0x0600A459 RID: 42073 RVA: 0x00428E4C File Offset: 0x0042704C
		private static void RewritePath(global::System.Web.HttpContext context, string newFilePath)
		{
			string pathInfo = context.Request.PathInfo;
			string text = context.Request.ServerVariables["QUERY_STRING"];
			if (newFilePath.EndsWith("shtml.dll", true, CultureInfo.InvariantCulture) && !string.IsNullOrEmpty(pathInfo))
			{
				context.RewritePath(newFilePath + pathInfo, true);
				return;
			}
			context.RewritePath(newFilePath, pathInfo, text, true);
		}

		// Token: 0x0600A45A RID: 42074 RVA: 0x00428EB0 File Offset: 0x004270B0
		private bool IsAnonymousVtiBinRequest(string path)
		{
			if (this.RequestPathIndex != SPRequestModule.PathIndex._vti_bin)
			{
				return false;
			}
			foreach (string text in SPProvisioningAssistant.s_AnonymousVtiBinRequests)
			{
				if (path.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			foreach (string text2 in SPRequestModule.s_AnonymousVtiBinDirectories)
			{
				if (path.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700320F RID: 12815
		// (get) Token: 0x0600A45B RID: 42075 RVA: 0x00428F24 File Offset: 0x00427124
		internal static int ContextCompatibilityLevel
		{
			get
			{
				return SPRequestModule.GetContextCompatibilityLevel(SPAlternateUrl.ContextUri);
			}
		}

		// Token: 0x17003210 RID: 12816
		// (get) Token: 0x0600A45C RID: 42076 RVA: 0x00428F30 File Offset: 0x00427130
		private static bool InSharepointApplication
		{
			get
			{
				return SPRequestModule.s_virtualPathProviderInitialized;
			}
		}

		// Token: 0x0600A45D RID: 42077 RVA: 0x00428F38 File Offset: 0x00427138
		internal static int GetContextCompatibilityLevel(Uri requestUri)
		{
			int num = 15;
			try
			{
				if (requestUri == null)
				{
					return num;
				}
				string text = null;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				bool flag;
				Guid guid;
				Guid guid2;
				Guid guid3;
				Guid guid4;
				SPUrlZone spurlZone;
				string text5;
				bool flag2;
				bool flag3;
				Uri uri;
				SPSite.LookupSiteInfo(SPFarm.Local, true, false, ref requestUri, out flag, out guid, out guid2, out guid3, out guid4, out spurlZone, out text5, out flag2, out flag3, out text, out text2, out text3, out text4, out uri);
				SPSiteLookupInfo spsiteLookupInfo = SPSiteCache.LookupById(guid3, SPFarm.Local);
				if (spsiteLookupInfo == null)
				{
					return num;
				}
				SPSiteCollectionPropertyCache cache = ((ISPSiteLookupInfo)spsiteLookupInfo).Cache;
				object obj = cache["compatibilityLevel"];
				if (obj != null)
				{
					num = (int)obj;
				}
				else
				{
					using (SPSite spsite = new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, false))
					{
						num = spsite.CompatibilityLevel;
					}
				}
			}
			catch (Exception ex)
			{
				if (SPRequestModule.InSharepointApplication && ULS.ShouldTrace(ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1112285U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Exception trying get context compatibility level: {0}", new object[] { ex.ToString() });
				}
			}
			return num;
		}

		// Token: 0x0600A45E RID: 42078 RVA: 0x0042905C File Offset: 0x0042725C
		internal static Guid GetRequestSiteSubscriptionId(Uri requestUri)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableSSIDResolutionInPostAuth))
			{
				return Guid.Empty;
			}
			Guid guid = Guid.Empty;
			try
			{
				if (requestUri != null)
				{
					string text = null;
					string text2 = null;
					string text3 = null;
					string text4 = null;
					bool flag;
					Guid guid2;
					Guid guid3;
					Guid guid4;
					Guid guid5;
					SPUrlZone spurlZone;
					string text5;
					bool flag2;
					bool flag3;
					Uri uri;
					SPSite.LookupSiteInfo(SPFarm.Local, true, false, ref requestUri, out flag, out guid2, out guid3, out guid4, out guid5, out spurlZone, out text5, out flag2, out flag3, out text, out text2, out text3, out text4, out uri);
					guid = guid5;
				}
			}
			catch (Exception ex)
			{
				if (SPRequestModule.InSharepointApplication)
				{
					ULS.SendTraceTag(8226188U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception trying get fetch site subscription id: {0}", new object[] { ex.ToString() });
				}
			}
			return guid;
		}

		// Token: 0x0600A45F RID: 42079 RVA: 0x0042910C File Offset: 0x0042730C
		private static void RedirectForLayoutsPage(global::System.Web.HttpContext context)
		{
			global::System.Web.HttpRequest request = context.Request;
			string filePath = request.FilePath;
			if (string.Compare(request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return;
			}
			Match match = SPRequestModule.s_LayoutsAspxPageRegex.Match(filePath);
			if (match == null || !match.Success || match.Groups.Count < 3)
			{
				return;
			}
			int contextCompatibilityLevel = SPRequestModule.ContextCompatibilityLevel;
			string text = string.Empty;
			if (contextCompatibilityLevel != 14)
			{
				text = contextCompatibilityLevel.ToString(CultureInfo.InvariantCulture) + "/";
			}
			int num = 14;
			string value = match.Groups[1].Value;
			if (!string.IsNullOrEmpty(value))
			{
				num = int.Parse(value.Substring(0, value.Length - 1), CultureInfo.InvariantCulture);
			}
			string text2 = string.Empty;
			if (num == contextCompatibilityLevel)
			{
				if (global::System.IO.File.Exists(HostingEnvironment.MapPath(match.Groups[0].Value)))
				{
					return;
				}
				text2 = SPWacOldLinksManager.FindRedirectUrl(SPAlternateUrl.ContextUri);
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
			}
			string rawUrl = request.RawUrl;
			if (!rawUrl.StartsWith(filePath, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			if (string.IsNullOrEmpty(text2))
			{
				string text3 = SPRequestModule.s_LayoutsAspxPageRegex.Replace(filePath, "/_layouts/" + text + "$2");
				string text4 = text3.Substring(SPUtilityInternal.StsBinaryCompareIndexOf(text3, "/_layouts/"));
				if (num < contextCompatibilityLevel && !global::System.IO.File.Exists(HostingEnvironment.MapPath(text4)))
				{
					text2 = SPWacOldLinksManager.FindRedirectUrl(SPAlternateUrl.ContextUri);
					if (string.IsNullOrEmpty(text2))
					{
						ULS.SendTraceTag(800406U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "redirect cancelled. New VirtualPath doesn't exist: {0}", new object[] { text4 });
						return;
					}
				}
				else
				{
					text2 = text3 + rawUrl.Substring(filePath.Length);
				}
			}
			ULS.SendTraceTag(800407U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "redirecting {0} to {1}", new object[] { rawUrl, text2 });
			SPUtility.Redirect(text2, SPRedirectFlags.Static, context);
		}

		// Token: 0x0600A460 RID: 42080 RVA: 0x004292F8 File Offset: 0x004274F8
		private static bool IsAnonymousStaticRequest(string requestVirtualPath)
		{
			if (requestVirtualPath.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
			{
				foreach (string text in SPRequestModule.s_AnonymousLayoutsDirectories)
				{
					if (requestVirtualPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				foreach (string text2 in SPProvisioningAssistant.s_AnonymousLayoutsRequests)
				{
					if (requestVirtualPath.StartsWith(text2, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
				if (requestVirtualPath.EndsWith(".js", StringComparison.OrdinalIgnoreCase) || (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.SideBySideAuthFix, null, null) && requestVirtualPath.EndsWith(".css", StringComparison.OrdinalIgnoreCase)) || LayoutsApplication.IsLcidPath(requestVirtualPath))
				{
					return true;
				}
			}
			else
			{
				foreach (string text3 in SPProvisioningAssistant.s_AnonymousRootRequests)
				{
					if (requestVirtualPath.StartsWith(text3, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600A461 RID: 42081 RVA: 0x004293DC File Offset: 0x004275DC
		private bool IsAnonymousDynamicRequest(global::System.Web.HttpContext context)
		{
			if (this.RequestPathIndex != SPRequestModule.PathIndex._layouts)
			{
				return false;
			}
			string path = context.Request.Path;
			foreach (string text in SPRequestModule.s_AnonymousLayoutsDynamicPages)
			{
				if (path.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600A462 RID: 42082 RVA: 0x00429430 File Offset: 0x00427630
		private bool IsShareByLinkPage(global::System.Web.HttpContext context)
		{
			if (this.RequestPathIndex != SPRequestModule.PathIndex._layouts)
			{
				return false;
			}
			string path = context.Request.Path;
			foreach (string text in SPRequestModule.s_shareByLinkLayoutsPages)
			{
				if (path.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					using (SPSharingLinkHandler spsharingLinkHandler = SPSharingLinkHandler.Create(context))
					{
						return spsharingLinkHandler.IsShareByLinkRequest;
					}
				}
			}
			return false;
		}

		// Token: 0x0600A463 RID: 42083 RVA: 0x004294AC File Offset: 0x004276AC
		private bool IsAnonymousVtiBinPage(global::System.Web.HttpContext context)
		{
			if (this.RequestPathIndex != SPRequestModule.PathIndex._vti_bin)
			{
				return false;
			}
			string path = context.Request.Path;
			foreach (string text in SPRequestModule.s_vtiBinAnonymousPages)
			{
				if (path.StartsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600A464 RID: 42084 RVA: 0x00429500 File Offset: 0x00427700
		private static bool ShouldSkipAuth(string path)
		{
			if (CultureInfo.InvariantCulture.CompareInfo.IndexOf(path, "sharedaccess.asmx", CompareOptions.OrdinalIgnoreCase) > -1)
			{
				if (global::System.Web.HttpContext.Current != null)
				{
					global::System.Web.HttpContext.Current.Items[SPRequestModule.s_SkipAuthKey] = true;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0600A465 RID: 42085 RVA: 0x00429550 File Offset: 0x00427750
		public static bool SkipAuthForThisRequest()
		{
			bool flag = false;
			if (global::System.Web.HttpContext.Current != null && global::System.Web.HttpContext.Current.Items.Contains(SPRequestModule.s_SkipAuthKey))
			{
				flag = (bool)global::System.Web.HttpContext.Current.Items[SPRequestModule.s_SkipAuthKey];
			}
			return flag;
		}

		// Token: 0x0600A466 RID: 42086 RVA: 0x00429598 File Offset: 0x00427798
		public static bool IsLayoutsVersionRedirect()
		{
			bool flag = false;
			try
			{
				if (global::System.Web.HttpContext.Current != null && global::System.Web.HttpContext.Current.Items != null && global::System.Web.HttpContext.Current.Items.Contains(SPRequestModule.s_IsLayoutsVersionRedirectKey))
				{
					flag = (bool)global::System.Web.HttpContext.Current.Items[SPRequestModule.s_IsLayoutsVersionRedirectKey];
					ULS.SendTraceTag(8263500U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.VerboseEx, "Successfully got if this is a layouts version redirect. Value: '{0}'.", new object[] { flag });
				}
				else
				{
					ULS.SendTraceTag(8263501U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Unexpected, "Tried to check that this is a layouts version redirect but HttpContext is missing or corrupt.");
					flag = false;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8263502U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Unexpected, "Tried to check that this is a layouts version redirect but got exception. Exception: '{0}'.", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600A467 RID: 42087 RVA: 0x00429668 File Offset: 0x00427868
		private static bool IsStaticPageRequest(string requestVirtualPath)
		{
			if (SPRequestModule.IsAnonymousStaticRequest(requestVirtualPath))
			{
				return true;
			}
			if (requestVirtualPath.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase))
			{
				foreach (string text in SPRequestModule.s_StaticExtensions)
				{
					if (requestVirtualPath.EndsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600A468 RID: 42088 RVA: 0x004296D4 File Offset: 0x004278D4
		public void BeginRequestHandler(object oSender, EventArgs ea)
		{
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext httpContext = ((httpApplication == null) ? null : httpApplication.Context);
			global::System.Web.HttpRequest req = httpContext.Request;
			SPHeaderManager.SetNativeRequestModuleServerVariables(req);
			if (SPAppRequestDiagnosticSettings.Local.TraceCacheSampleNumber > 0 && SPUtility.RandomGenerator.Next(SPAppRequestDiagnosticSettings.Local.TraceCacheSampleNumber) == 0 && SPRequestModule.IsCsomRestRequest(httpContext) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ULSRunTimeTraceCacheCsomRest, null, null) && SPUtility.CheckTraceCacheFilter())
			{
				ULS.TurnOnThreadCache();
			}
			else
			{
				ULS.TurnOffThreadCache();
			}
			ULS.SendTraceTag(5595608U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.BeginRequestHandler Begin");
			this.EnsureInitialize();
			SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = null;
			this._isAnonymousStaticRequest = false;
			if (!httpContext.Items.Contains("Microsoft.SharePoint.Client.RequestId"))
			{
				httpContext.Items.Add("Microsoft.SharePoint.Client.RequestId", Guid.NewGuid());
			}
			this._isPingRequest = SPRequestPing.IsPingRequest(req);
			if (this._isPingRequest)
			{
				ULS.SendTraceTag(6612555U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Start to processing SPPING request.");
				if (SPRequestModule._PerformanceInspector != null && SPRequestModule._PerformanceInspector.IsInThrottling())
				{
					ULS.SendTraceTag(8263503U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.BeginRequestHandler: SPPerformanceInspector is throttling. Sending 503.");
					if (SPRequestUsageMonitoredScope.Local != null)
					{
						SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"HealthScorePingThrottling\", ThrottleLevel=\"{0}\"", SPRequestModule.PerformanceInspector.CurrentServerThrottleLevel);
					}
					SPUtilityInternal.SendResponse(httpContext, 503, string.Empty, null, null, false);
				}
				ULS.SendTraceTag(6612556U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Start to do SPPING works.");
				SPRequestPing.DoPingWork(httpContext);
				ULS.SendTraceTag(6612557U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished SPPING works.");
				int pingReturnCode = SPRequestPing.GetPingReturnCode(SPFarm.LocalOrThrow.GetObject(SPRequestModule._WebApplicationId) as SPWebApplication);
				ULS.SendTraceTag(6612558U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Start to send response.");
				ULS.SendTraceTag(8263504U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.BeginRequestHandler: SPRequestPing sending response. Sending '{0}'.", new object[] { pingReturnCode });
				SPUtilityInternal.SendResponse(httpContext, pingReturnCode, string.Empty, null, null, false);
				ULS.SendTraceTag(6612559U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Finished sending response, start to complete the request.");
				httpApplication.CompleteRequest();
				return;
			}
			if (SPRequestModule._RequestManagementSettingsId != Guid.Empty)
			{
				try
				{
					SPRequestManagementSettings sprequestManagementSettings = (SPRequestManagementSettings)SPFarm.LocalOrThrow.GetObject(SPRequestModule._RequestManagementSettingsId);
					if (sprequestManagementSettings != null && sprequestManagementSettings.IsRequestManagementEnabledForRequest(req))
					{
						this._isRequestManagementRequest = true;
						sprequestUsageMonitoredScope = new SPRequestUsageMonitoredScope(SPRequestModule.BuildRequestUsageScopeName(req, req.Url.ToString()));
						SPRequestManagementProcessResult sprequestManagementProcessResult = sprequestManagementSettings.ProcessRequest(httpContext);
						SPRequestManagementCounter monitor = sprequestUsageMonitoredScope.GetMonitor<SPRequestManagementCounter>();
						if (monitor != null)
						{
							if (sprequestManagementProcessResult.RouteTarget != null)
							{
								monitor.RequestManagementRoutedServerUrl = sprequestManagementProcessResult.RouteTarget.Name;
							}
							monitor.RequestManagementThrottled = sprequestManagementProcessResult.IsThrottled;
							monitor.RequestManagementUploadDuration = sprequestManagementProcessResult.UploadDuration;
							monitor.RequestManagementResponseDuration = sprequestManagementProcessResult.ResponseDuration;
							monitor.RequestManagementDownloadDuration = sprequestManagementProcessResult.DownloadDuration;
						}
						if (sprequestManagementProcessResult.IsThrottled || sprequestManagementProcessResult.IsFailedRequest)
						{
							bool flag = !SPKillSwitch.IsActivated(SPRequestModule.EfficientThrottlingKillSwitchId2, "5/5/2018", "More efficient throttling part 2");
							SPUtilityInternal.SendResourceThrottledResponse(httpContext, 120, flag);
							if (flag && httpContext.Items.Contains("CompleteRequestWasCalled"))
							{
								return;
							}
						}
						else
						{
							if (sprequestManagementProcessResult.RouteTarget != null)
							{
								ULS.SendTraceTag(5830794U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "BeginRequestHandler Completing request early due to RouteTarget!=null");
								httpApplication.CompleteRequest();
								return;
							}
							this._isRequestManagementRequest = false;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25014408U, ULSCat.msoulscat_WSS_RequestManagement, ULSTraceLevel.High, "Request management failed. {0}", new object[] { ex.Message });
				}
			}
			if (!string.IsNullOrEmpty(req.PathInfo) && req.PathInfo.EndsWith(".css", StringComparison.OrdinalIgnoreCase))
			{
				if (SPKillSwitch.IsActivated(new Guid("{8F87BED3-8A6C-4A6F-84AA-BFDA40B858F5}"), "07/18/2016", "Allow CSS download in publiccdn.ashx"))
				{
					ULS.SendTraceTag(19670491U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "BeginRequestHandler Completing request prematurely due to potential spoof .css issue");
					httpApplication.CompleteRequest();
					return;
				}
				if (!SPRequestModule.s_AllowCssDownloadWithNonEmptyPathInfo.Any<string>((string p) => req.FilePath.EndsWith(p, StringComparison.OrdinalIgnoreCase)))
				{
					ULS.SendTraceTag(5830795U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "BeginRequestHandler Completing request prematurely due to potential spoof .css issue");
					httpApplication.CompleteRequest();
					return;
				}
			}
			string filePath = req.FilePath;
			string text = filePath.ToLowerInvariant();
			this._isAnonymousStaticRequest = SPRequestModule.IsAnonymousStaticRequest(text);
			if (this._isAnonymousStaticRequest)
			{
				ULS.SendTraceTag(5830796U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "BeginRequestHandler Returning due to request for anonymous static content IIS can serve w/o SharePoint");
				return;
			}
			this._aggregateResourceTally = SPAggregateResourceTally.EstablishNew(httpContext);
			try
			{
				SPRequestModule.RedirectForLayoutsPage(httpContext);
			}
			catch (ThreadAbortException)
			{
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(800408U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Exception when trying redirect for {0}: {1}", new object[]
				{
					text,
					ex2.ToString()
				});
			}
			if (sprequestUsageMonitoredScope == null)
			{
				this._isRequestManagementRequest = false;
				sprequestUsageMonitoredScope = new SPRequestUsageMonitoredScope(SPRequestModule.BuildRequestUsageScopeName(req, req.Url.ToString()));
			}
			SPUtility.GetAuditingSpecificHttpHeaderData(false, out sprequestUsageMonitoredScope.m_RequestUserAgent, out sprequestUsageMonitoredScope.m_RequestClientIP);
			using (new SPMonitoredScope("BeginRequestHandler", 100U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				SPRequestsProfiler.Local.RequestBegin();
				try
				{
					HttpCapabilitiesBase browser = httpContext.Request.Browser;
					if (browser != null)
					{
						string preferredRequestEncoding = browser.PreferredRequestEncoding;
						if (!string.IsNullOrEmpty(preferredRequestEncoding))
						{
							Encoding encoding = Encoding.GetEncoding(preferredRequestEncoding);
							httpContext.Request.ContentEncoding = encoding;
						}
						this._isMobileRequest = SPMobileUtility.IsMobilePageRequest(httpContext, browser);
						if (SPUtility.IsAccessibilityMode(httpContext.Request))
						{
							httpContext.Request.ServerVariables["VTI_IS_ACCESSIBILITY_MODE"] = "1";
						}
						if (browser.Crawler)
						{
							httpContext.Request.ServerVariables["VTI_IS_CRAWLER"] = "1";
						}
					}
				}
				catch
				{
				}
				string text2 = req.Headers["Translate"];
				SQM.DpIncrementOne(SQMDP.DATAID_REQUESTALLPAGE);
				bool flag2 = true;
				string text3 = null;
				if (text2 != null && text2.Length > 0 && (text2[0] == 'F' || text2[0] == 'f'))
				{
					flag2 = false;
				}
				httpContext.Items["HTTP_VTI_SCRIPT_NAME"] = req.RawUrl;
				int num = -1;
				int num2 = 0;
				this.RequestPathIndex = SPRequestModule.PathIndex.Other;
				foreach (string text4 in SPRequestModule.s_PathsToRewrite)
				{
					if ((num = SPUtilityInternal.StsBinaryCompareIndexOf(text, text4)) != -1)
					{
						break;
					}
					num2++;
				}
				string text5 = string.Empty;
				if (num >= 0)
				{
					this.RequestPathIndex = num2 + SPRequestModule.PathIndex._vti_bin;
					string text6 = null;
					string text7 = null;
					string text8 = null;
					if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin || this.RequestPathIndex == SPRequestModule.PathIndex._api || (this.RequestPathIndex == SPRequestModule.PathIndex._layouts && (req.Path.IndexOf("/_api/", StringComparison.OrdinalIgnoreCase) > 0 || req.Path.IndexOf("/_vti_bin/", StringComparison.OrdinalIgnoreCase) > 0)))
					{
						SPPageViewedAuditEntryTracker.SuppressPageViewed();
					}
					if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && text.EndsWith("asmx", StringComparison.OrdinalIgnoreCase))
					{
						int num3 = req.RawUrl.IndexOf('?');
						if (num3 > 0)
						{
							num3++;
							string text9 = req.RawUrl.Substring(num3);
							if (text9.StartsWith("wsdl", true, CultureInfo.InvariantCulture))
							{
								text3 = "/_vti_bin/wswsdl.aspx";
							}
							else if (text9.StartsWith("disco", true, CultureInfo.InvariantCulture))
							{
								text3 = "/_vti_bin/wsdisco.aspx";
							}
						}
					}
					else if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && text.EndsWith("/cellstorage.svc"))
					{
						text8 = "/_vti_bin/cobalt.ashx";
						if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && httpContext.Response != null && httpContext.Response.Filter != null)
						{
							httpContext.Response.Filter = new HttpOutputInspectionStream(httpContext.Response.Filter, httpContext);
							httpContext.Items["PerfNetInfo"] = "1";
						}
					}
					else if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && text.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
					{
						if (httpContext.Request.Url.AbsolutePath.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
						{
							ULS.SendTraceTag(5830797U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "BeginRequestHandler Returning early with 403 Forbidden due to SOAP method sent to a json endpoint");
							httpApplication.Response.Clear();
							httpApplication.Response.StatusCode = 403;
							httpApplication.CompleteRequest();
							return;
						}
					}
					else if (this.RequestPathIndex == SPRequestModule.PathIndex._api)
					{
						int num4 = text.IndexOf("/_api/", StringComparison.OrdinalIgnoreCase);
						text7 = "/_vti_bin/client.svc/";
						if (num4 >= 0)
						{
							text7 += filePath.Substring(num4 + "/_api/".Length);
						}
						this.RequestPathIndex = SPRequestModule.PathIndex._vti_bin;
					}
					else if (this.RequestPathIndex == SPRequestModule.PathIndex._metadata_v1_json)
					{
						int num5 = text.IndexOf("/_layouts/15/metadata/json/1", StringComparison.OrdinalIgnoreCase);
						text5 = SPUtility.LAYOUTS_LATESTVERSION + "jsonmetadata.ashx";
						if (num5 >= 0)
						{
							text5 += filePath.Substring(num5 + "/_layouts/15/metadata/json/1".Length);
						}
						this.RequestPathIndex = SPRequestModule.PathIndex._layouts;
					}
					else if (this.RequestPathIndex == SPRequestModule.PathIndex._root_metadata_v1_json)
					{
						int num6 = text.IndexOf("/_layouts/15/metadata/json/1/rootcertificate", StringComparison.OrdinalIgnoreCase);
						text5 = SPUtility.LAYOUTS_LATESTVERSION + "jsonmetadata.ashx";
						if (num6 >= 0)
						{
							string text10 = filePath.Substring(num6 + "/_layouts/15/metadata/json/1".Length);
							if (!string.IsNullOrWhiteSpace(text10))
							{
								text5 += text10;
							}
						}
						this.RequestPathIndex = SPRequestModule.PathIndex._layouts;
					}
					if (flag2 && text3 != null)
					{
						Uri contextUri = SPAlternateUrl.ContextUri;
						this.RewriteAndStorePath(httpContext, text3);
					}
					else if (text6 != null)
					{
						Uri contextUri2 = SPAlternateUrl.ContextUri;
						this.RewriteAndStorePath(httpContext, text6);
					}
					else if (text7 != null)
					{
						if (!SPKillSwitch.IsActivated(SPRequestModule.EvaluateCorsInRequestModuleKillSwitch, "20180215", "EvaluateCorsInRequestModuleKillSwitch"))
						{
							HttpContextWrapper httpContextWrapper = new HttpContextWrapper(httpContext);
							if ((CrossOriginResourceSharingUtil.IsPreflightRequest(httpContextWrapper.Request) || httpContextWrapper.Request.Headers["authorization"] != null || httpContextWrapper.Request.QueryString["access_token"] != null || httpContextWrapper.Request.QueryString["tempauth"] != null) && CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(httpContextWrapper, true))
							{
								httpApplication.CompleteRequest();
								return;
							}
						}
						Uri contextUri3 = SPAlternateUrl.ContextUri;
						this.RewriteAndStorePath(httpContext, text7);
					}
					else if (text8 != null)
					{
						Uri contextUri4 = SPAlternateUrl.ContextUri;
						this.RewriteAndStorePath(httpContext, text8);
					}
					else if (!string.IsNullOrWhiteSpace(text5))
					{
						Uri contextUri5 = SPAlternateUrl.ContextUri;
						this.RewriteAndStorePath(httpContext, text5);
					}
					else
					{
						bool flag3 = SPRequestModule.ShouldSkipAuth(httpContext.Request.FilePath);
						if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SharedAccessSpeedup))
						{
							ULS.SendTraceTag(6304770U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Fast Shared Access flight disabled, we will server.TransferRequest if necessary.");
							flag3 = false;
						}
						if (num > 0)
						{
							Uri contextUri6 = SPAlternateUrl.ContextUri;
							string text11 = httpContext.Request.FilePath.Substring(num);
							if (this.IsAnonymousVtiBinRequest(text11) && !flag3)
							{
								bool flag4 = false;
								string text12 = SPHttpUtility.UrlPathEncode(httpContext.Request.RawUrl, true, true, ref flag4);
								httpContext.Request.Headers.Add("VTI_ANONSVC_PATH", text12);
								httpContext.Server.TransferRequest(text11 + httpContext.Request.PathInfo, true, null, httpContext.Request.Headers);
								ULS.SendTraceTag(22147274U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPRequestModule.BeginRequestHandler: Ending HttpResponse object.");
								httpContext.Response.End();
							}
							this.RewriteAndStorePath(httpContext, text11);
						}
						SPUtilityInternal.SetLayoutsFlag(global::System.Web.HttpContext.Current, true);
					}
					string text13 = httpContext.Request.FilePath.ToLowerInvariant();
					if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin || (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._vti_adm))
					{
						SPContext.SetShouldInitThreadCultureWhenContextWebIsInited(httpContext);
					}
					if (!SPRequestModule.IsStaticPageRequest(text13) && SPUtility.IsAppWebUrl1(SPAlternateUrl.ContextUri, true))
					{
						if (text13.StartsWith("/_vti_bin/client.svc", StringComparison.Ordinal))
						{
							text13 = "/_vti_bin/client.svc";
						}
						SPRequestModule.InitValidEndpointsForApps();
						if (SPRequestModule.s_validEndpointsForApps == null || (!SPRequestModule.s_validEndpointsForApps.ContainsKey(text13) && !text13.Equals("/_layouts/15/lightbox.aspx", StringComparison.Ordinal)) || AppManagementService.DoesAppDeniedEndPointExist(text13))
						{
							ULS.SendTraceTag(1413465U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Endpoint {0}, is not accessible in the scope of an app. Returning a 403.", new object[] { text });
							httpApplication.Response.Clear();
							httpApplication.Response.StatusCode = 403;
							httpApplication.Response.Output.Write(SPEncode.HtmlEncode(SPResource.GetString("FileNotAccessibleInApps", new object[] { text })));
							httpApplication.CompleteRequest();
							return;
						}
					}
				}
				else if (num == -1)
				{
					string originalServerRelativeRequestUrl = SPUtility.OriginalServerRelativeRequestUrl;
				}
				if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && (text.IndexOf("/client.svc", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("/_api", StringComparison.OrdinalIgnoreCase) >= 0))
				{
					httpContext.SetSessionStateBehavior(SessionStateBehavior.Disabled);
				}
				if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && req.FilePath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
				{
					SPRequestParameterUtility.MarkFormBodyProtected();
				}
				if (!flag2 && text3 == null && (SPUtility.StsCompareStrings(req.RequestType, "GET") || SPUtility.StsCompareStrings(req.RequestType, "HEAD") || SPUtility.StsCompareStrings(req.RequestType, "POST")))
				{
					httpContext.Request.ServerVariables["VTI_USE_OWSSVR"] = "1";
					SPRequestParameterUtility.MarkFormBodyProtected();
				}
				if (SPUtility.StsCompareStrings(req.RequestType, "OPTIONS") || SPUtility.StsCompareStrings(req.RequestType, "MKCOL") || SPUtility.StsCompareStrings(req.RequestType, "PUT") || SPUtility.StsCompareStrings(req.RequestType, "PROPFIND") || SPUtility.StsCompareStrings(req.RequestType, "PROPPATCH") || SPUtility.StsCompareStrings(req.RequestType, "DELETE") || SPUtility.StsCompareStrings(req.RequestType, "MOVE") || SPUtility.StsCompareStrings(req.RequestType, "COPY") || SPUtility.StsCompareStrings(req.RequestType, "GETLIB") || SPUtility.StsCompareStrings(req.RequestType, "LOCK") || SPUtility.StsCompareStrings(req.RequestType, "UNLOCK"))
				{
					httpContext.Request.ServerVariables["VTI_USE_OWSSVR"] = "1";
					SPRequestParameterUtility.MarkFormBodyProtected();
				}
				this._exclusion = SPRequestModule.IsExcludedPath(req.FilePath, false);
				if (SPWebService.ContentService.SiteRedirectionEnabled)
				{
					SPSite spsite = null;
					string text14 = null;
					try
					{
						spsite = new SPSite(SPFarm.Local, SPAlternateUrl.ContextUri, true);
					}
					catch (FileNotFoundException ex3)
					{
						ULS.SendTraceTag(5256704U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Site at [{0}] is not found in the current farm, the request is being redirect to [{1}]", new object[] { text14, ex3.FileName });
						text14 = ex3.FileName;
					}
					finally
					{
						if (spsite != null)
						{
							spsite.Close();
						}
					}
					if (!string.IsNullOrEmpty(text14))
					{
						httpContext.Response.Redirect(text14, true);
					}
				}
				this.RestoreOriginalPath();
			}
			ULS.SendTraceTag(5595609U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.BeginRequestHandler End, SP Build Version: '{0}'", new object[] { SPVersion.FullBuildVersion });
			return;
		}

		// Token: 0x0600A469 RID: 42089 RVA: 0x0042A738 File Offset: 0x00428938
		private static string BuildRequestUsageScopeName(global::System.Web.HttpRequest req, string uri)
		{
			string text = uri;
			if (uri != null)
			{
				text = Uri.EscapeUriString(uri);
				text = ULSSanitizer.SanitizeValidAbsoluteUriString(text);
			}
			string text2 = req.Headers["SOAPAction"];
			if (!string.IsNullOrEmpty(text2))
			{
				int num = text2.LastIndexOf('/');
				if (num > 0)
				{
					string text3 = text2.Substring(num + 1);
					if (!string.IsNullOrWhiteSpace(text3))
					{
						text2 = text3;
					}
				}
				return string.Format(CultureInfo.InvariantCulture, "Request ({0}:{1}:{2})", new object[] { req.HttpMethod, text, text2 });
			}
			return string.Format(CultureInfo.InvariantCulture, "Request ({0}:{1})", new object[] { req.HttpMethod, text });
		}

		// Token: 0x0600A46A RID: 42090 RVA: 0x0042A7E8 File Offset: 0x004289E8
		private static bool IsDatabaseAspxOrFolderPageRequest(global::System.Web.HttpContext context, bool exclusion, string filePath, SPRequestModule.DatabaseASPX requestType)
		{
			bool flag = false;
			if (!exclusion && context != null && filePath != null)
			{
				if (context.Items["ErrorText"] != null)
				{
					return false;
				}
				bool flag2 = false;
				switch (requestType)
				{
				case SPRequestModule.DatabaseASPX.Aspx:
					flag2 = filePath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
					break;
				case SPRequestModule.DatabaseASPX.Folder:
					flag2 = SPRequestModule.IsBrowserPageRequest(context.Request) && !filePath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase);
					break;
				case SPRequestModule.DatabaseASPX.AspxOrFolder:
					flag2 = SPRequestModule.IsBrowserPageRequest(context.Request);
					break;
				}
				if (flag2)
				{
					global::System.Web.HttpRequest request = context.Request;
					if (SPUtility.StsCompareStrings(request.RequestType, "GET") || SPUtility.StsCompareStrings(request.RequestType, "POST") || SPUtility.StsCompareStrings(request.RequestType, "HEAD"))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A46B RID: 42091 RVA: 0x0042A8C0 File Offset: 0x00428AC0
		private static bool IsLayoutsAspxPageGetRequest(global::System.Web.HttpContext context, string filePath)
		{
			bool flag = false;
			if (context != null && context.Request != null && !string.IsNullOrEmpty(filePath))
			{
				if (context.Items["ErrorText"] != null)
				{
					return false;
				}
				if (filePath.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && filePath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
				{
					string requestType = context.Request.RequestType;
					if (SPUtility.StsCompareStrings(requestType, "GET"))
					{
						flag = true;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600A46C RID: 42092 RVA: 0x0042A930 File Offset: 0x00428B30
		private static bool IsMobileAspxPageRequest(global::System.Web.HttpContext context, string filePath)
		{
			bool flag = false;
			if (context != null && !string.IsNullOrEmpty(filePath))
			{
				if (context.Items["ErrorText"] != null)
				{
					return false;
				}
				if (SPRequestModule._layoutsMobileDirectoryRegex.IsMatch(filePath) && SPMobileUtility.GetCorrespondedPcPageUrl(filePath) != null)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600A46D RID: 42093 RVA: 0x0042A978 File Offset: 0x00428B78
		private static void InitValidEndpointsForApps()
		{
			if (SPRequestModule.s_validEndpointsForApps == null)
			{
				lock (SPRequestModule.s_virtualServerDataInitializedSyncObject)
				{
					if (SPRequestModule.s_validEndpointsForApps == null)
					{
						using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
						{
							string text = "validAppEndpoints*.xml";
							string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("Template\\xml", 15);
							DirectoryInfo directoryInfo = new DirectoryInfo(versionedGenericSetupPath);
							FileInfo[] files = directoryInfo.GetFiles(text);
							if (files.Length != 0)
							{
								Dictionary<string, bool> dictionary = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
								foreach (FileInfo fileInfo in files)
								{
									try
									{
										FileStream fileStream = fileInfo.OpenRead();
										using (XmlTextReader xmlTextReader = new XmlTextReader(fileStream))
										{
											xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
											xmlTextReader.MoveToContent();
											while (xmlTextReader.Read())
											{
												if (xmlTextReader.LocalName == "Endpoint")
												{
													string text2 = xmlTextReader.ReadInnerXml();
													dictionary[text2] = true;
												}
											}
										}
										fileStream.Close();
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(1413466U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Failed to read validEndpoints xml file named {0}, exception {1}", new object[]
										{
											fileInfo.Name,
											ex.ToString()
										});
									}
								}
								SPRequestModule.s_validEndpointsForApps = dictionary;
							}
						}
					}
				}
			}
		}

		// Token: 0x17003211 RID: 12817
		// (get) Token: 0x0600A46E RID: 42094 RVA: 0x0042AB38 File Offset: 0x00428D38
		internal static bool PageServerRedirectFeatureEnabled
		{
			get
			{
				return !SPKillSwitch.IsActivated(SPRequestModule.SPPageServerRedirectKillSwitchId, "9/22/2016", "OCW - sharepoint page server redirect") && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPPageServerRedirect);
			}
		}

		// Token: 0x0600A46F RID: 42095 RVA: 0x0042AB5C File Offset: 0x00428D5C
		internal static void InitContextWeb(global::System.Web.HttpContext context, SPWeb web, bool autoFolderRedirect = false, bool allowCompleteRequest = false)
		{
			global::System.Web.HttpRequest request = context.Request;
			if (context != null && request != null)
			{
				string text = request.FilePath;
				bool flag = SPRequestModule.IsExcludedPath(text, false);
				string pathInfo = request.PathInfo;
				if (SPRequestModule.PageServerRedirectFeatureEnabled && autoFolderRedirect)
				{
					ULS.SendTraceTag(20985733U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.InitContextWeb should do folder redirect");
					SPResourcePath spresourcePath = null;
					string text2 = null;
					if (SPRequestModule.IsDatabaseAspxOrFolderPageRequest(context, flag, text, SPRequestModule.DatabaseASPX.Folder))
					{
						ULS.SendTraceTag(20985734U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.InitContextWeb before GetFileForRequestWithMonitoredScope");
						SPRequestModule.GetFileForRequestWithMonitoredScope(context, request, web, true, out spresourcePath, out text2, allowCompleteRequest);
						if (context.Items.Contains("CompleteRequestWasCalled"))
						{
							return;
						}
						if (SPResourcePath.IsNullOrEmpty(spresourcePath))
						{
							context.Items["ServerRedirectShouldFallBack"] = "1";
							ULS.SendTraceTag(20718858U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Server side redirection for folder request with filepath {0} does not have redirect url, fallback to native handler.", new object[] { text });
							return;
						}
						ULS.SendTraceTag(20465352U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "Server side redirection from url {0}", new object[] { request.RawUrl });
						ULS.SendTraceTag(20465353U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "Server side redirection to path: {0}, pathInfo: {1}, queryString: {2}", new object[] { spresourcePath.DecodedUrl, pathInfo, text2 });
						string text3 = (text2 ?? "").TrimStart(new char[] { '?' });
						string[] array;
						NameValueCollection nameValueCollection = SPUtility.Concat(request.QueryString, HttpUtility.ParseQueryString(text3), out array);
						if (array != null && array.Length > 0)
						{
							ULS.SendTraceTag(21869983U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Unexpected, "Duplicated query strings found when combining redirect query parameters: {0}", new object[] { string.Join(",", array) });
						}
						string text4 = SPUtility.BuildQueryString(nameValueCollection);
						string text5 = ((request.Url != null) ? request.Url.AbsoluteUri : string.Empty);
						context.RewritePath(spresourcePath.DecodedUrl, pathInfo, text4, true);
						if (!SPKillSwitch.IsActivated(SPRequestModule.EncodeServerRedirectUrl, "4/13/2017", "use encoded ServerRedirectUrl to set page context info"))
						{
							string text6 = ((request.Url != null && request.Url.AbsoluteUri != null) ? request.Url.AbsoluteUri : string.Empty);
							if (!SPKillSwitch.IsActivated(SPRequestModule.RedirectUrlLoggingKillSwitchId, "4/28/2017", "log redirect url scheme infomation") && SPGlobal.IsSPO && text6 != null && text6.StartsWith("http://"))
							{
								ULS.SendTraceTag(22816260U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Rewritten URL has http scheme, origin url: {0}", new object[] { text5 });
								ULS.SendTraceTag(22816261U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Rewritten URL has http scheme, rewritten url: {0}", new object[] { text6 });
							}
							request.ServerVariables["ServerRedirectUrl"] = text6;
						}
						else
						{
							request.ServerVariables["ServerRedirectUrl"] = ((request.Url == null) ? string.Empty : request.Url.ToString());
						}
						SPAlternateUrl.ResetContextUri();
						text = request.FilePath;
						flag = SPRequestModule.IsExcludedPath(text, false);
					}
					spresourcePath = null;
					text2 = null;
					if (SPRequestModule.IsDatabaseAspxOrFolderPageRequest(context, flag, text, SPRequestModule.DatabaseASPX.Aspx))
					{
						SPRequestModule.GetFileForRequestWithMonitoredScope(context, request, web, false, out spresourcePath, out text2, allowCompleteRequest);
						if (context.Items.Contains("CompleteRequestWasCalled"))
						{
							return;
						}
					}
				}
				else if (SPRequestModule.IsDatabaseAspxOrFolderPageRequest(context, flag, text, SPRequestModule.DatabaseASPX.Aspx))
				{
					SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(context, true);
					SPResourcePath spresourcePath2 = null;
					string text7 = null;
					using (new SPMonitoredScope("MondoSproc Request. It might hit template cache miss which could be slow.", 50U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPRequestUsageCounter()
					}))
					{
						requestData.GetFileForRequest(context, web, SPResourcePath.FromDecodedUrl(text), false, out spresourcePath2, out text7, allowCompleteRequest);
						if (context.Items.Contains("CompleteRequestWasCalled"))
						{
						}
					}
				}
			}
		}

		// Token: 0x0600A470 RID: 42096 RVA: 0x0042AF38 File Offset: 0x00429138
		internal static bool ShouldDoServerRedirect(global::System.Web.HttpContext context, string redirectPath, string redirectParams)
		{
			global::System.Web.HttpRequest request = context.Request;
			bool flag = SPRequestModule.IsExcludedPath(redirectPath, true);
			return request != null && SPUtility.StsCompareStrings(request.RequestType, "GET") && !SPUtility.IsSearchCrawlerRequest(request) && SPUtility.IsValidVirtualPath(redirectPath) && SPRequestModule.IsDatabaseAspxOrFolderPageRequest(context, flag, redirectPath, SPRequestModule.DatabaseASPX.Aspx) && (string.IsNullOrEmpty(redirectParams) || redirectParams.StartsWith("?"));
		}

		// Token: 0x0600A471 RID: 42097 RVA: 0x0042AF9C File Offset: 0x0042919C
		private static void GetFileForRequestWithMonitoredScope(global::System.Web.HttpContext context, global::System.Web.HttpRequest request, SPWeb web, bool doServerRedirect, out SPResourcePath serverRedirectedPath, out string redirectUrlParams, bool allowCompleteRequest = false)
		{
			serverRedirectedPath = null;
			redirectUrlParams = null;
			if (context != null && request != null)
			{
				string filePath = request.FilePath;
				ULS.SendTraceTag(20985735U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.GetFileForRequestWithMonitoredScope before GetRequestData, filePath: {0}", new object[] { filePath });
				SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(context, true);
				ULS.SendTraceTag(20288656U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "InitContextWeb before calling mondo.");
				using (new SPMonitoredScope("MondoSproc Request. It might hit template cache miss which could be slow.", 50U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter(),
					new SPRequestUsageCounter()
				}))
				{
					requestData.GetFileForRequest(context, web, SPResourcePath.FromDecodedUrl(filePath), doServerRedirect, out serverRedirectedPath, out redirectUrlParams, allowCompleteRequest);
				}
			}
		}

		// Token: 0x0600A472 RID: 42098 RVA: 0x0042B060 File Offset: 0x00429260
		private static bool IsBrowserPageRequest(global::System.Web.HttpRequest request)
		{
			return request != null && request.Browser != null && !string.IsNullOrEmpty(request.Browser.Type) && !string.IsNullOrEmpty(request.FilePath) && (!request.FilePath.Contains(".") || request.FilePath.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase));
		}

		// Token: 0x0600A473 RID: 42099 RVA: 0x0042B0C0 File Offset: 0x004292C0
		private void InitCurrentAppPrincipalToken(global::System.Web.HttpContext context)
		{
			if (context == null)
			{
				return;
			}
			SPAppPrincipalToken spappPrincipalToken = null;
			SPAppRequestContext.InitCurrent(context);
			if (SPAppRequestContext.Current != null)
			{
				spappPrincipalToken = SPAppRequestContext.Current.CreateAppPrincipalToken();
			}
			SPSecurity.SetCurrentAppPrincipalToken(spappPrincipalToken);
		}

		// Token: 0x0600A474 RID: 42100 RVA: 0x0042B118 File Offset: 0x00429318
		private void PostResolveRequestCacheHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595610U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostResolveRequestCacheHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext httpContext = ((httpApplication == null) ? null : httpApplication.Context);
			if (httpContext != null)
			{
				IHttpHandler handler = httpContext.Handler;
			}
			if (httpContext != null && httpContext.Request != null)
			{
				using (new SPMonitoredScope("PostResolveRequestCacheHandler", 100U, new ISPScopedPerformanceMonitor[]
				{
					new SPSqlQueryCounter()
				}))
				{
					global::System.Web.HttpResponse response = httpContext.Response;
					if (SPRequestModule._PerformanceInspector != null)
					{
						response.AddHeader("X-SharePointHealthScore", Convert.ToString(SPRequestModule._PerformanceInspector.HealthScore, CultureInfo.InvariantCulture));
						if (SPRequestModule._RequestManagementSettingsId != Guid.Empty)
						{
							SPRequestManagementSettings sprequestManagementSettings = (SPRequestManagementSettings)SPFarm.LocalOrThrow.GetObject(SPRequestModule._RequestManagementSettingsId);
							if (sprequestManagementSettings != null && sprequestManagementSettings.IsRequestManagementServiceOnline())
							{
								sprequestManagementSettings.RoutingMachineHealth.SetHealthForMachine(SPServer.LocalOrThrow.Address, SPRequestModule._PerformanceInspector.HealthScore);
							}
						}
					}
					if (SPRequestModule._PerformanceInspector != null && SPRequestModule._PerformanceInspector.IsInThrottling() && SPRequestModule._PerformanceInspector.ShouldThrottleRequest(httpContext.Request) && !SPRequestModule.IsIgnoreThrottling(httpContext.Request.Url.LocalPath))
					{
						if (SPRequestUsageMonitoredScope.Local != null)
						{
							SPRequestUsageMonitoredScope.Local.UsageLimitData = string.Format("Type=\"HealthScoreTenThrottling\", ThrottleLevel=\"{0}\"", SPRequestModule.PerformanceInspector.CurrentServerThrottleLevel);
						}
						httpContext.Items[SPRequestModule.RequestIsThrottledFlag] = 1;
						SPRequestsProfiler.Local.RequestReject();
						SPMonitoredScope parent = SPMonitoredScope.Current.Parent;
						if (parent != null && !SPUtilityInternal.TrySendVroom429IfVroomRequest(httpContext, false, 0))
						{
							ULS.SendTraceTag(8263505U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostResolveRequestCacheHandler: Request being throttled. Sending 503.");
							SPUtilityInternal.SendResponse(httpContext, 503, SPPerformanceInspector.CreateServerBusyPage(parent.Id), "text/html", null, false);
						}
					}
					string filePath = httpContext.Request.FilePath;
					SPRequestModule.HandleRedirectToIsolatedDomainForAppWebIfNeeded(httpContext);
					if (this._isMobileRequest)
					{
						SPRequestModule.HandleMobilePageRequest(httpContext);
					}
					if (!this._isMobileRequest && SPRequestModule.IsMobileAspxPageRequest(httpContext, filePath))
					{
						SPRequestModule.HandleMobileRedirect(httpContext);
					}
					bool flag;
					bool flag2;
					bool flag4;
					if (!SPKillSwitch.IsActivated(SPRequestModule.RedirectUnsuccessFallBackKillSwitchId, "1/19/2017", "OCW - sharepoint page server redirect fallback if mondo failed"))
					{
						flag = SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.Folder);
						flag2 = SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.Aspx);
						bool flag3 = flag || flag2;
						flag4 = (SPRequestModule.PageServerRedirectFeatureEnabled && flag3) || (!SPRequestModule.PageServerRedirectFeatureEnabled && flag2);
					}
					else
					{
						flag = SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.AspxOrFolder) && !SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.Aspx);
						flag2 = SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.Aspx);
						flag4 = (SPRequestModule.PageServerRedirectFeatureEnabled && SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.AspxOrFolder)) || (!SPRequestModule.PageServerRedirectFeatureEnabled && SPRequestModule.IsDatabaseAspxOrFolderPageRequest(httpContext, this._exclusion, filePath, SPRequestModule.DatabaseASPX.Aspx));
					}
					if (flag4)
					{
						ULSTraceLevel ulstraceLevel = (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SiteSubscriptionContextLogging) ? ULSTraceLevel.Medium : ULSTraceLevel.Verbose);
						SPServiceContext cachedContext = SPServiceContext.CachedContext;
						ULS.SendTraceTag(18411780U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ulstraceLevel, "SPRequestModule.PostResolveRequestCacheHandler: Cached context exists: '{0}'. Cached site subscription id: '{1}'. Correlation Id: '{2}'.", new object[]
						{
							cachedContext != null,
							(cachedContext != null && cachedContext.SiteSubscriptionId != null) ? cachedContext.SiteSubscriptionId.Id.ToString() : "N/A",
							(cachedContext != null) ? cachedContext.CorrelationId.ToString() : "N/A"
						});
						SPWeb spweb = null;
						try
						{
							ULS.SendTraceTag(20985736U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.PostResolveRequestCacheHandler: before GetContextWeb");
							bool flag5 = !SPKillSwitch.IsActivated(SPRequestModule.CompleteRequestAccessDeniedNonBrowsersKillSwitchId, "2018-04-05", "Stop excessive thread aborts");
							spweb = SPRequestModule.GetContextWeb(httpContext, true, flag5);
							ULS.SendTraceTag(20985737U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.PostResolveRequestCacheHandler: after GetContextWeb, content is {0} null", new object[] { (spweb != null) ? "NOT" : "" });
							if (httpContext.Items.Contains("CompleteRequestWasCalled"))
							{
								if (!string.IsNullOrEmpty(filePath) && flag)
								{
									httpContext.Items["ServerRedirectShouldFallBack"] = "1";
									ULS.SendTraceTag(20718859U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Server side redirection for request with filepath {0} should fallback because CompleteRequest was called", new object[] { filePath });
								}
								return;
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(20985738U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.PostResolveRequestCacheHandler: GetContextWeb throws: {0}", new object[] { ex.ToString() });
							if (string.IsNullOrEmpty(filePath) || !flag)
							{
								throw;
							}
							httpContext.Items["ServerRedirectShouldFallBack"] = "1";
							ULS.SendTraceTag(34710689U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Server side redirection for request with filepath {0} should fallback because of error: {1}", new object[] { filePath, ex });
						}
						if (string.IsNullOrEmpty(httpContext.Items["ServerRedirectShouldFallBack"] as string))
						{
							if (!this._isMobileRequest && SPTouchAppHelper.IsClientSupportedByTouchApp(httpContext, spweb) && !string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(spweb, httpContext.Request)))
							{
								SPRequestModule.HandleMobilePageRequest(httpContext);
							}
							if (SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "contents", "1", StringComparison.OrdinalIgnoreCase))
							{
								SPRequestModule.HandleContentsRequest(httpContext, spweb);
							}
							SPUser currentUser = spweb.CurrentUser;
							if (SPUtility.ContextCompatibilityLevel >= 15 && currentUser != null && !SPUtility.IsUserAnonymous && currentUser.RegionalSettings != null && spweb.Site.WebApplication.UserSettingsProvider != null && spweb.Site.WebApplication.UserSettingsProvider.IsValid() && !currentUser.IsUserSettingsSyncedWithProvider)
							{
								SPRequestModule.HandleUserSettingsNotInitialized(httpContext, spweb);
							}
							this._SPRequestModuleData = SPRequestModuleData.GetRequestData(httpContext, false);
							if (this._SPRequestModuleData == null || this._SPRequestModuleData.RequestedFile == null)
							{
								if (SPKillSwitch.IsActivated(SPRequestModule.RedirectUnsuccessFallBackKillSwitchId, "1/19/2017", "OCW - sharepoint page server redirect fallback if mondo failed"))
								{
									ULS.SendTraceTag(8263506U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostResolveRequestCacheHandler: Could not get SPRequestModuleData. Sending 404.");
									SPUtilityInternal.Send404(httpContext);
								}
								else
								{
									if (flag2)
									{
										ULS.SendTraceTag(21499972U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostResolveRequestCacheHandler: Could not get SPRequestModuleData. Sending 404.");
										SPUtilityInternal.Send404(httpContext);
									}
									if (flag)
									{
										httpContext.Items["ServerRedirectShouldFallBack"] = "1";
										ULS.SendTraceTag(21499973U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.High, "Server side redirection for folder request {0} has unsuccessful mondo call, should fallback to native owssvr.dll", new object[] { filePath });
									}
								}
							}
						}
					}
					if ((!filePath.StartsWith("/_layouts/", StringComparison.OrdinalIgnoreCase) && !SPRequestModule.IsExcludedPath(filePath, false)) || (SPRequestModule.PageServerRedirectFeatureEnabled && flag4 && string.CompareOrdinal(httpContext.Items["ServerRedirectShouldFallBack"] as string, "1") == 0))
					{
						httpContext.Request.ServerVariables["VTI_IS_INCLUDED_PATH"] = "1";
					}
					if (SPKillSwitch.IsActivated(SPRequestModule.EfficientThrottlingKillSwitchId, "5/5/2018", "More efficient throttling"))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
						{
							SPAggregateResourceTally.CheckCurrent(SPResourceKind.FrontEndCPU, 0);
						}, httpContext);
						if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(httpContext))
						{
							SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
							{
								SPAggregateResourceTally.CheckCurrent(SPResourceKind.AnonymousPageViews, 0);
							}, httpContext);
						}
					}
					else
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.FrontEndCPU, 0), httpContext);
						if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(httpContext))
						{
							SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.AnonymousPageViews, 0), httpContext);
						}
						if (httpContext.Items.Contains("CompleteRequestWasCalled"))
						{
							return;
						}
					}
				}
			}
			ULS.SendTraceTag(5595611U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostResolveRequestCacheHandler End");
		}

		// Token: 0x0600A475 RID: 42101 RVA: 0x0042B91C File Offset: 0x00429B1C
		internal static SPWeb GetContextWeb(global::System.Web.HttpContext context, bool autoFolderRedirect = false, bool allowCompleteRequest = false)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			SPWeb contextWeb = SPControl.GetContextWeb(context, autoFolderRedirect, allowCompleteRequest);
			if (context.Items.Contains("CompleteRequestWasCalled"))
			{
				return null;
			}
			if (contextWeb == null)
			{
				ULS.SendTraceTag(8263507U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "Could not get SPWeb from context so sending 404/503.");
				context.Response.StatusCode = 503;
				context.Response.StatusDescription = "server error";
				SPUtilityInternal.Send404(context);
			}
			return contextWeb;
		}

		// Token: 0x0600A476 RID: 42102 RVA: 0x0042B994 File Offset: 0x00429B94
		internal static void SetUseDefaultCachePolicy(global::System.Web.HttpContext context, bool value)
		{
			if (context == null)
			{
				throw new InvalidOperationException();
			}
			if (!string.IsNullOrEmpty(context.Items["CacheHeadersSet"] as string))
			{
				throw new InvalidOperationException();
			}
			if (!value)
			{
				context.Items["DisableSettingBrowserCacheHeaders"] = "1";
				return;
			}
			context.Items["DisableSettingBrowserCacheHeaders"] = null;
		}

		// Token: 0x0600A477 RID: 42103 RVA: 0x0042B9F6 File Offset: 0x00429BF6
		internal static bool IsUsingDefaultCachePolicy(global::System.Web.HttpContext context)
		{
			return context == null || string.IsNullOrEmpty(context.Items["DisableSettingBrowserCacheHeaders"] as string);
		}

		// Token: 0x0600A478 RID: 42104 RVA: 0x0042BA18 File Offset: 0x00429C18
		internal static void SetBrowserCacheHeaders(Page page, global::System.Web.HttpContext context)
		{
			bool flag = SPRequestModule.IsUsingDefaultCachePolicy(context);
			if (flag && context != null && !page.IsPostBack)
			{
				SPUtility.SetBrowserCacheHeaders(context);
				context.Items["CacheHeadersSet"] = "1";
			}
		}

		// Token: 0x0600A479 RID: 42105 RVA: 0x0042BA58 File Offset: 0x00429C58
		internal static void SetBrowserNoCacheHeaders(global::System.Web.HttpContext context, bool disableBrowsingHistory)
		{
			HttpCachePolicy cache = context.Response.Cache;
			cache.SetNoStore();
			cache.SetCacheability(HttpCacheability.NoCache);
			cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
			if (disableBrowsingHistory)
			{
				cache.SetAllowResponseInBrowserHistory(false);
			}
		}

		// Token: 0x0600A47A RID: 42106 RVA: 0x0042BA8F File Offset: 0x00429C8F
		private void AcquireRequestStateHandler(object oSender, EventArgs ea)
		{
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			ULS.SendTraceTag(2470541U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.AcquireRequestStateHandler");
		}

		// Token: 0x0600A47B RID: 42107 RVA: 0x0042BAB0 File Offset: 0x00429CB0
		private void PostAcquireRequestStateHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595612U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostAcquireRequestStateHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext httpContext = ((httpApplication == null) ? null : httpApplication.Context);
			try
			{
				if (httpContext != null && httpContext.Session != null && httpContext.Session.Mode != SessionStateMode.Off)
				{
					if (httpContext.Session.SessionID != null)
					{
						SPThreadContext.Items["HttpSessionState.SessionID"] = httpContext.Session.SessionID;
					}
					else
					{
						httpContext.Session.Add("LogSession", true);
					}
				}
			}
			catch
			{
			}
			ULS.SendTraceTag(5595613U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostAcquireRequestStateHandler End");
		}

		// Token: 0x0600A47C RID: 42108 RVA: 0x0042BB74 File Offset: 0x00429D74
		private void EnsureXMoveHeader(global::System.Web.HttpResponse response, SPMoveState moveState)
		{
			if (moveState != SPMoveState.NotStarted && response.Headers["X-MoveState"] == null)
			{
				response.AppendHeader("X-MoveState", moveState.ToString());
			}
		}

		// Token: 0x0600A47D RID: 42109 RVA: 0x0042BBA4 File Offset: 0x00429DA4
		private void PreSendRequestHeaders(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595614U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.PreSendRequestHeaders Begin");
			if (this._isAnonymousStaticRequest || this._isPingRequest)
			{
				return;
			}
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext httpContext = ((httpApplication == null) ? null : httpApplication.Context);
			Page page = ((httpContext == null) ? null : (httpContext.Handler as Page));
			if (httpContext == null || httpContext.Items.Contains("SPRequestHeadersAdded"))
			{
				return;
			}
			if (httpContext.Items["SPRequestManagementRouted"] != null)
			{
				return;
			}
			httpContext.Items["SPRequestHeadersAdded"] = true;
			using (new SPMonitoredScope("PreSendRequestHeaders", 100U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				try
				{
					SPMonitoredScope spmonitoredScope2 = SPMonitoredScope.Current;
					if (spmonitoredScope2 != null)
					{
						string text = spmonitoredScope2.Id.ToString();
						httpContext.Response.AddHeader("SPRequestGuid", text);
						httpContext.Response.AddHeader("request-id", text);
					}
					else
					{
						ULS.SendTraceTag(1622691U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Monitorable, "Cannot get SPRequestUsageMonitoredScope");
					}
					SPWeb spweb = SPControl.TryGetContextWeb(httpContext);
					if (spweb != null)
					{
						this.EnsureXMoveHeader(httpContext.Response, spweb.Site.MoveState);
					}
					string text2 = httpContext.Response.Headers["Access-Denied"];
					if (!string.IsNullOrEmpty(text2) && text2.Equals("REQUEST_ACCESS_DENIED_RESPONSE", StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(1718903609U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Access Denied: PreSendRequestHeaders, insufficient permission.");
						httpContext.Response.Headers.Remove("Access-Denied");
						SPUtility.HandleAccessDenied(httpContext, false);
					}
					if (this._SPRequestModuleData != null && this._SPRequestModuleData.RequestedFile != null)
					{
						spweb = SPControl.GetContextWeb(httpContext);
						if (spweb != null)
						{
							SPControl.SetResponseCookies(httpContext, spweb);
						}
					}
					if (page != null && this._SPRequestModuleData != null && this._SPRequestModuleData.RequestedFile != null)
					{
						SPRequestModule.SetBrowserCacheHeaders(page, httpContext);
					}
					if (httpContext.Items["CanaryValidationFailure"] != null)
					{
						httpContext.Response.StatusCode = 403;
						httpContext.Response.StatusDescription = "FORBIDDEN";
					}
					SPUtility.AddCanaryHeaderToResponse(httpContext);
					SPUtility.AddHstsHeaderToResponse(httpContext);
					if (!httpContext.Items.Contains(SPRequestModule.AllowFramingFlag) && SPRequestModule.ContextCompatibilityLevel != 14 && !SharePointDesktopUtilities.IsSharePointDesktop(httpContext.Request))
					{
						httpContext.Response.AddHeader("X-FRAME-OPTIONS", "SAMEORIGIN");
						StringBuilder stringBuilder = new StringBuilder("frame-ancestors 'self'", 1024);
						stringBuilder.Append(" teams.microsoft.com *.teams.microsoft.com *.skype.com *.teams.microsoft.us local.teams.office.com");
						stringBuilder.Append(" *.powerapps.com");
						stringBuilder.Append(" *.yammer.com");
						stringBuilder.Append(" *.officeapps.live.com");
						stringBuilder.Append(" *.office.com");
						stringBuilder.Append(" *.stream.azure-test.net *.microsoftstream.com");
						stringBuilder.Append(" *.dynamics.com");
						stringBuilder.Append(" *.microsoft.com");
						stringBuilder.Append(" onedrive.live.com *.onedrive.live.com");
						if (null != SPFarm.Local)
						{
							ReadOnlyCollection<string> readOnlyCollection = SPFarm.Local.GetGenericAllowedListValues(SPFarm.AllowIframeAppAuthorizePageDomainsListName);
							if (readOnlyCollection == null)
							{
								readOnlyCollection = SPFarm.Local.GetGenericAllowedListValues("AllowIframeAppAuthorizePageDomains2");
							}
							if (readOnlyCollection != null)
							{
								foreach (string text3 in readOnlyCollection)
								{
									stringBuilder.Append(" " + text3);
								}
							}
						}
						stringBuilder.Append(";");
						if (null != SPFarm.Local && SPFarm.Local.EnableCSPHeaderForPage)
						{
							httpContext.Response.AppendHeader("Content-Security-Policy", stringBuilder.ToString());
						}
					}
					string text4 = httpContext.Items["client-request-id"] as string;
					if (!string.IsNullOrEmpty(text4))
					{
						httpContext.Response.AddHeader("client-request-id", text4);
					}
					if (SPGlobal.IsSPO && SPEdgeHeaderManager.IsRequestFromEdge(httpContext) && SPContext.IsCurrentContextInitialized && SPContext.Current.Site.DatabaseReadOnly)
					{
						SPEdgeHeaderManager.HandleEdgeCacheFlushHeader(httpContext, null);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2121946U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "An Exception occurred when setting the headers in PreSendRequestHeaders. This is error is ignorable in most cases. Error: {0}", new object[] { ex.ToString() });
				}
				if (httpContext != null && httpContext.Items.Contains(SPRequestModule.RequestIsThrottledFlag))
				{
					int num = SPRequestModule._PerformanceInspector.Interval / 1000;
					httpContext.Response.AddHeader("Retry-After", num.ToString(CultureInfo.InvariantCulture));
					httpContext.Response.AddHeader(SPConstants.SharePointErrorHeader, "2");
				}
				if (httpContext != null && httpContext.Items["Send401ForceAuthenticationContextItemKey"] != null && (bool)httpContext.Items["Send401ForceAuthenticationContextItemKey"] && httpContext.Response.StatusCode != 401)
				{
					ULS.SendTraceTag(2376602U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Updating StatusCode from {0} to 401", new object[] { httpContext.Response.StatusCode });
					httpContext.Response.StatusCode = 401;
					httpContext.ApplicationInstance.CompleteRequest();
				}
				if (SPGlobal.IsSPO)
				{
					SPUnifiedAppsDistributedCacheUtils.AddWopiDiagnosticsHeader(httpContext);
				}
			}
			ULS.SendTraceTag(5595615U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PreSendRequestHeaders End");
		}

		// Token: 0x0600A47E RID: 42110 RVA: 0x0042C13C File Offset: 0x0042A33C
		private void RestoreOriginalPath()
		{
			if (this._newPath != null && !this._originalPathRestored)
			{
				string text = this._originalPath;
				if (string.IsNullOrEmpty(text))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					text = ((contextUri == null) ? null : contextUri.AbsolutePath);
				}
				if (!string.IsNullOrEmpty(text))
				{
					SPRequestModule.RewritePath(global::System.Web.HttpContext.Current, text);
					this._originalPathRestored = true;
				}
			}
		}

		// Token: 0x0600A47F RID: 42111 RVA: 0x0042C19C File Offset: 0x0042A39C
		private string UsageRequestTitle(SPContext spcontext)
		{
			string text = string.Empty;
			if (spcontext != null)
			{
				string peekDisplayName = spcontext.PeekDisplayName;
				if (!string.IsNullOrEmpty(peekDisplayName))
				{
					text = peekDisplayName;
				}
				else
				{
					string peekRootFolderUrl = spcontext.PeekRootFolderUrl;
					string peekListTitle = spcontext.PeekListTitle;
					if (!string.IsNullOrEmpty(peekRootFolderUrl))
					{
						string text2 = peekRootFolderUrl;
						if (text2.EndsWith("/", StringComparison.OrdinalIgnoreCase))
						{
							text2 = text2.Substring(0, text2.LastIndexOf('/'));
						}
						int num = text2.LastIndexOf('/');
						if (-1 == num)
						{
							if (text2.Length > 0)
							{
								text = (('/' == text2[0]) ? text2.Substring(1) : text2);
							}
							else if (peekListTitle != null)
							{
								text = peekListTitle;
							}
						}
						else
						{
							text = text2.Substring(num + 1);
						}
					}
					else if (peekListTitle != null)
					{
						text = peekListTitle;
					}
				}
			}
			return text;
		}

		// Token: 0x0600A480 RID: 42112 RVA: 0x0042C258 File Offset: 0x0042A458
		private bool CheckIsInSignOutRefererAllowList(string path)
		{
			ULS.SendTraceTag(505004102U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "[SPRequestModule.CheckIsInSignOutRefererAllowList]Begin check allowlist. Path: {0}", new object[] { path });
			if (SPConstants.SignoutRefererSystemPredefinedAllowList.Contains(path))
			{
				ULS.SendTraceTag(505004100U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "[SPRequestModule.CheckIsInSignOutRefererAllowList] Path {0} is in the system predefined allow list.", new object[] { path });
				return true;
			}
			if (SPFarm.Local.ContainsGenericAllowedListValue(SPFarm.SignOutRefererAllowListName, path))
			{
				ULS.SendTraceTag(505004099U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "[SPRequestModule.CheckIsInSignOutRefererAllowList] Path {0} is in the farm admin configurable allow list.", new object[] { path });
				return true;
			}
			ULS.SendTraceTag(505004098U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "[SPRequestModule.CheckIsInSignOutRefererAllowList]Rejected this one. Path: {0}", new object[] { path });
			return false;
		}

		// Token: 0x0600A481 RID: 42113 RVA: 0x0042C37C File Offset: 0x0042A57C
		private void PostAuthenticateRequestHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595616U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler Begin");
			HttpApplication httpApplication = oSender as HttpApplication;
			global::System.Web.HttpContext context = httpApplication.Context;
			string currentUserName = SPCurrentUsernameMonitor.GetCurrentUserName();
			if (!string.IsNullOrEmpty(currentUserName))
			{
				DeveloperDashboard.MatchUserULSConditions(currentUserName);
			}
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			this.InitCurrentAppPrincipalToken(context);
			SPUserResourceTallyCache.ApplyToThread(context);
			SPAppResourceTallyCache.ApplyToThread(context);
			if (!SPKillSwitch.IsActivated(SPRequestManagementRule.AppNameThrottling, "10/24/2017", "AppName Throttling"))
			{
				if (SPRequestModule._PerformanceInspector != null)
				{
					bool flag = !SPKillSwitch.IsActivated(SPRequestModule.EfficientThrottlingKillSwitchId2, "5/5/2018", "More efficient throttling part 2");
					SPRequestManagementSettings.CheckThrottlingRules(context, SPRequestModule._PerformanceInspector.HealthScore, SPRequestModule._RequestManagementSettingsId, flag);
					if (flag && context.Items.Contains("CompleteRequestWasCalled"))
					{
						return;
					}
				}
				else
				{
					ULS.SendTraceTag(25262045U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "PerformanceInspector does not exist.");
				}
			}
			if ((context != null) & (context.Request != null))
			{
				if (SPKillSwitch.IsActivated(SPRequestModule.EfficientThrottlingKillSwitchId, "5/5/2018", "More efficient throttling"))
				{
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
					{
						SPAggregateResourceTally.CheckCurrent(SPResourceKind.FrontEndCPU, 0);
					}, context);
					if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(context))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
						{
							SPAggregateResourceTally.CheckCurrent(SPResourceKind.AnonymousPageViews, 0);
						}, context);
					}
					if ("true".Equals(context.Request.QueryString["Test429"], StringComparison.OrdinalIgnoreCase))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededException(delegate
						{
							throw new SPResourceBudgetExceededException(SPResourceTallyType.User, SPResourceKind.ThrottlingTest, 1, 1, false);
						}, context);
					}
				}
				else
				{
					SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.FrontEndCPU, 0), context);
					if (SPAnonymousResourceTallyCache.IsAnonymousPageViewRequest(context))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => SPAggregateResourceTally.CheckCurrentButDoNotThrow(SPResourceKind.AnonymousPageViews, 0), context);
					}
					if ("true".Equals(context.Request.QueryString["Test429"], StringComparison.OrdinalIgnoreCase))
					{
						SPAggregateResourceTallyHelper.Send429ThrottledHttpResponseOnResourceBudgetExceededExceptionEfficiently(() => new SPResourceTallySnapshot(SPResourceTallyType.User, SPResourceKind.ThrottlingTest, 1, 1, false), context);
					}
					if (context.Items.Contains("CompleteRequestWasCalled"))
					{
						return;
					}
				}
				SPAggregateResourceTallyHelper.Send503HttpResponseOnResourceBudgetExceededException(delegate
				{
					if (!SPRequestModule.IsReadRequest(context.Request))
					{
						SPAggregateResourceTally.CheckCurrent(SPResourceKind.FileStreamBytesWritten, 0);
					}
					SPAggregateResourceTally.CheckCurrent(SPResourceKind.FileStreamBytesRead, 0);
				}, context, new Func<int>(SPRequestModule.GetRetryAfterInterval), "Throttled : Too much I/O consumed.");
			}
			if (context == null || context.Request == null || context.Request.Browser == null || context.Request.Browser.Browser == null)
			{
				return;
			}
			SPUtility.CacheThreadIdentity();
			if (!SPKillSwitch.IsActivated(SPRequestModule.SharesRedirectKillSwitchId, "6/23/2017", "RedirectToSharesQueryParam"))
			{
				global::System.Web.HttpRequest request = context.Request;
				string text = request.QueryString["api"];
				if (text != null)
				{
					string absoluteUri = request.Url.AbsoluteUri;
					string text2 = SPHttpUtility.Base64UrlEncode(absoluteUri);
					UriBuilder uriBuilder = new UriBuilder(request.Url.Scheme, request.Url.Host, request.Url.Port, "/_api/v2.0/shares/u!" + text2 + "/root");
					string absoluteUri2 = uriBuilder.Uri.AbsoluteUri;
					ULS.SendTraceTag(23392279U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "/shares/ redirect query param detected: 'api={0}'", new object[] { text });
					if (text.Equals("sr", StringComparison.OrdinalIgnoreCase))
					{
						if (!SPKillSwitch.IsActivated(SPRequestModule.SharesRedirectHandleCORSKillSwitchId, "9/12/2017", "SharesRedirectHandleCORSKillSwitchId"))
						{
							CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(new HttpContextWrapper(context), true);
						}
						SPUtilityInternal.SendResponse(context, 301, null, "text/plain", new Dictionary<string, string> { { "Location", absoluteUri2 } }, false);
					}
					else if (text.Equals("srt", StringComparison.OrdinalIgnoreCase))
					{
						if (!SPKillSwitch.IsActivated(SPRequestModule.SharesRedirectHandleCORSKillSwitchId, "9/12/2017", "SharesRedirectHandleCORSKillSwitchId"))
						{
							CrossOriginResourceSharingUtil.ProcessCrossOriginRequest(new HttpContextWrapper(context), true);
						}
						SPUtilityInternal.SendResponse(context, 200, absoluteUri2, "text/plain", null, false);
					}
				}
			}
			SPRequestUsageMonitoredScope.CheckDevDashboardForUser(context);
			using (new SPMonitoredScope("PostAuthenticateRequestHandler", 100U, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0)
			}))
			{
				global::System.Web.HttpResponse response = context.Response;
				SPWebApplication.Lookup(SPAlternateUrl.ContextUri);
				if (response != null && SPRequestModule._PerformanceInspector != null && context.Request.FilePath.EndsWith("debugthrottle", StringComparison.OrdinalIgnoreCase) && SPRequestModule._PerformanceInspector.ShowDebugPage)
				{
					if (SPFarm.CurrentUserIsBoxAdministrator())
					{
						response.Write(SPRequestModule._PerformanceInspector.CreateDebugPage());
						response.StatusCode = 200;
					}
					else
					{
						response.StatusCode = 403;
					}
					ULS.SendTraceTag(22147275U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler: Ending HttpResponse object.");
					response.End();
					return;
				}
				if (this._originalPathRestored)
				{
					SPRequestModule.RewritePath(context, this._newPath);
					this._originalPathRestored = false;
				}
				if (this.IsAnonymousVtiBinRequest(context.Request.Path))
				{
					string text3 = context.Request.Headers["VTI_ANONSVC_PATH"];
					if (!string.IsNullOrEmpty(text3))
					{
						Uri uri = new Uri(SPAlternateUrl.ContextUri, text3);
						SPAlternateUrl.SetContextUri(uri);
					}
					return;
				}
				bool flag2 = context.Request.Browser.Browser.ToUpper(CultureInfo.InvariantCulture).IndexOf("IE") > -1;
				bool flag3 = false;
				bool flag4 = false;
				Uri contextUri = SPAlternateUrl.ContextUri;
				SPIisSettings settingsForContext = SPClaimProviderManager.GetSettingsForContext(contextUri);
				if (settingsForContext != null && settingsForContext.OnlyUseWindowsClaimsAuthenticationProvider)
				{
					flag3 = true;
				}
				if (settingsForContext != null)
				{
					flag4 = settingsForContext.AllowAnonymous;
					ULS.SendTraceTag(2373642U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Value for isAnonymousAllowed is : {0}", new object[] { flag4 });
				}
				bool flag5 = SPSecurity.AuthenticationMode == AuthenticationMode.Forms && !flag3;
				bool flag6 = !flag5;
				ULS.SendTraceTag(2373643U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Value for checkAuthenticationCookie is : {0}", new object[] { flag6 });
				bool flag7 = false;
				string text4 = context.Request.FilePath.ToLowerInvariant();
				if (flag6)
				{
					Uri uri2 = null;
					try
					{
						uri2 = context.Request.UrlReferrer;
					}
					catch (UriFormatException)
					{
					}
					bool flag8 = uri2 != null && (SPUtility.StsCompareStrings(uri2.AbsolutePath, this.signoutPathRoot) || SPUtility.StsCompareStrings(uri2.AbsolutePath, this.signoutPathPrevious) || SPUtility.StsCompareStrings(uri2.AbsolutePath, this.signoutPathCurrent));
					bool flag9 = !SPFarm.CheckFlag(ServerDebugFlags.DisableSignOutRefererHeaderBypassLimit);
					bool flag10 = false;
					if (flag8)
					{
						if (flag9)
						{
							if (this.CheckIsInSignOutRefererAllowList(context.Request.Path))
							{
								flag10 = true;
							}
							else
							{
								ULS.SendTraceTag(505004036U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "[SPRequestModule.PostAuthenticateRequestHandler]Risky signout bypass limited (Access Denied). request path: '{0}'.", new object[] { context.Request.Path });
							}
						}
						else
						{
							flag10 = true;
						}
					}
					if (this.IsShareByLinkPage(context) || this.IsAnonymousVtiBinPage(context) || this.IsAnonymousDynamicRequest(context) || context.Request.Path.StartsWith(this.signoutPathRoot) || context.Request.Path.StartsWith(this.signoutPathPrevious) || context.Request.Path.StartsWith(this.signoutPathCurrent) || context.Request.Path.StartsWith(this.startPathRoot) || context.Request.Path.StartsWith(this.startPathPrevious) || context.Request.Path.StartsWith(this.startPathCurrent) || flag10)
					{
						flag6 = false;
						flag7 = true;
					}
				}
				if (!context.User.Identity.IsAuthenticated)
				{
					if (flag5)
					{
						if (this.RequestPathIndex == SPRequestModule.PathIndex._layouts)
						{
							Uri uri3 = null;
							try
							{
								uri3 = context.Request.UrlReferrer;
							}
							catch (UriFormatException)
							{
							}
							if (uri3 != null)
							{
								string absolutePath = uri3.AbsolutePath;
								if (SPRequestModule.s_LoginUrl == null)
								{
									ULS.SendTraceTag(2470943U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "LoginUrl is unset for request to '{0}'.", new object[] { SPAlternateUrl.ContextUri });
								}
								else if (absolutePath.EndsWith(SPRequestModule.s_LoginUrl, StringComparison.OrdinalIgnoreCase) && (text4.EndsWith(".css", StringComparison.OrdinalIgnoreCase) || text4.EndsWith(".js", StringComparison.OrdinalIgnoreCase)))
								{
									context.SkipAuthorization = true;
								}
							}
						}
					}
					else if (!flag7 && settingsForContext != null && settingsForContext.UseClaimsAuthentication && !settingsForContext.AllowAnonymous)
					{
						if (flag3)
						{
							ULS.SendTraceTag(1431306U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Claims Windows Sign-In: Sending 401 for request '{0}' because the user is not authenticated and resource requires authentication.", new object[] { SPAlternateUrl.ContextUri });
						}
						SPUtility.SendAccessDeniedHeader(new UnauthorizedAccessException());
					}
					else if (flag6)
					{
						HttpCookie httpCookie = context.Request.Cookies[SPSecurity.CookieWssKeepSessionAuthenticated];
						HttpCookie httpCookie2 = context.Request.Cookies[SPSecurity.CookieWssKeepAuthenticated];
						if ((httpCookie != null && SPUtility.StsCompareStrings(httpCookie.Value, SPRequestModule.s_KeepSessionAuthenticatedCookieValue)) || (httpCookie2 != null && SPUtility.StsCompareStrings(httpCookie2.Value, SPRequestModule.s_KeepSessionAuthenticatedCookieValue) && !flag2))
						{
							SPUtility.SendAccessDeniedHeader(new UnauthorizedAccessException());
						}
					}
				}
				else
				{
					if (flag6 && flag4)
					{
						HttpCookie httpCookie3 = context.Request.Cookies[SPSecurity.CookieWssKeepSessionAuthenticated];
						HttpCookie httpCookie4 = context.Request.Cookies[SPSecurity.CookieWssKeepAuthenticated];
						ULS.SendTraceTag(2373644U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "ExistingCookie is {0}", new object[] { (httpCookie3 == null) ? "null" : httpCookie3.ToString() });
						if (httpCookie3 == null)
						{
							HttpCookie httpCookie5 = new HttpCookie(SPSecurity.CookieWssKeepSessionAuthenticated, SPRequestModule.s_KeepSessionAuthenticatedCookieValue);
							if (context.Request.IsSecureConnection)
							{
								httpCookie5.Secure = true;
							}
							context.Response.Cookies.Add(httpCookie5);
							ULS.SendTraceTag(2373645U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "cookie is {0} added.", new object[] { httpCookie5.ToString() });
						}
						if (flag2 && httpCookie4 == null)
						{
							HttpCookie httpCookie6 = new HttpCookie(SPSecurity.CookieWssKeepAuthenticated, SPRequestModule.s_KeepSessionAuthenticatedCookieValue);
							if (context.Request.IsSecureConnection)
							{
								httpCookie6.Secure = true;
							}
							httpCookie6.Expires = DateTime.Now.AddMinutes((double)SPSecurity.CookieExpirationMinutes);
							context.Response.Cookies.Add(httpCookie6);
						}
					}
					if (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._admin && SPUtility.StsCompareStrings(context.Request.RequestType, "POST"))
					{
						SPUtility.ValidateFormDigest();
					}
					if (SPRequestModule.s_isUalEnabled)
					{
						try
						{
							SPRequestModule.ReportToUal(context);
						}
						catch (Exception)
						{
							SPRequestModule.s_isUalEnabled = false;
						}
					}
				}
				string text5 = context.Request.PathInfo.ToLower();
				string text6 = context.Request.ServerVariables["QUERY_STRING"];
				bool flag11 = SPUtilityInternal.StsBinaryCompareIndexOf(text4, "/_vti_bin/cellstorage.svc") != -1 || (SPUtilityInternal.StsBinaryCompareIndexOf(text4, "/_vti_bin/cellstorage.https.svc") != -1 && SPUtilityInternal.StsCompareStrings(text5, "/cellstorageservice"));
				bool flag12 = SPUtilityInternal.StsBinaryCompareIndexOf(text4, "/_vti_bin/cobalt.ashx") != -1;
				if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && (flag11 || flag12))
				{
					string text7;
					if (flag11 && (text7 = context.Request.LogonUserIdentity.AuthenticationType.ToUpper(CultureInfo.InvariantCulture)) != null)
					{
						if (!(text7 == "NTLM"))
						{
							if (!(text7 == "DIGEST"))
							{
								if (text7 == "BASIC")
								{
									text5 += "basic";
								}
							}
							else
							{
								text5 += "digest";
							}
						}
						else
						{
							text5 += "ntlm";
						}
					}
					string originalString = SPAlternateUrl.ContextUri.OriginalString;
					string rawUrl = context.Request.RawUrl;
					int num = SPUtilityInternal.StsBinaryCompareIndexOf(originalString, "/_vti_bin/cellstorage.svc");
					int num2 = SPUtilityInternal.StsBinaryCompareIndexOf(rawUrl, "/_vti_bin/cellstorage.svc");
					if (num == -1)
					{
						num = SPUtilityInternal.StsBinaryCompareIndexOf(originalString, "/_vti_bin/cellstorage.https.svc");
						num2 = SPUtilityInternal.StsBinaryCompareIndexOf(rawUrl, "/_vti_bin/cellstorage.https.svc");
					}
					if (num != -1)
					{
						string text8 = rawUrl.Substring(0, num2);
						string text9 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text8, false);
						string urlFileName = SPUtility.GetUrlFileName(text9);
						if (!string.IsNullOrEmpty(urlFileName) && urlFileName.IndexOf('.') != -1)
						{
							string text10 = originalString.Substring(0, num);
							string text11 = Microsoft.SharePoint.WebPartPages.Utility.CanonicalizeFullOrRelativeUrl(text10, false);
							string text12;
							if (context.Request.Url.Scheme == "https")
							{
								text12 = "/_vti_bin/cellstorage.https.svc";
							}
							else
							{
								text12 = originalString.Substring(num);
							}
							string webUrlFromPageUrl = SPWeb.GetWebUrlFromPageUrl(text11);
							if (webUrlFromPageUrl != null)
							{
								StringBuilder stringBuilder = new StringBuilder(webUrlFromPageUrl);
								if (webUrlFromPageUrl.EndsWith("/") && text12.StartsWith("/"))
								{
									stringBuilder.Append(text12.Substring(1));
								}
								else
								{
									stringBuilder.Append(text12);
								}
								Uri uri4 = new Uri(stringBuilder.ToString());
								SPAlternateUrl.SetContextUri(uri4);
							}
						}
					}
					context.RewritePath(text4, text5, text6);
				}
				if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && SPUtilityInternal.StsBinaryCompareIndexOf(text4, "/_vti_bin/BDCResolverPickerService.svc") != -1 && SPUtilityInternal.StsCompareStrings(text5, "/resolverpicker"))
				{
					string text7;
					if ((text7 = context.Request.LogonUserIdentity.AuthenticationType.ToUpper(CultureInfo.InvariantCulture)) != null)
					{
						if (!(text7 == "NTLM"))
						{
							if (!(text7 == "DIGEST"))
							{
								if (text7 == "BASIC")
								{
									text5 += "basic";
								}
							}
							else
							{
								text5 += "digest";
							}
						}
						else
						{
							text5 += "ntlm";
						}
					}
					SPRequestModule.GetContextWeb(context, false, false);
					context.RewritePath(text4, text5, text6);
				}
				if (this.RequestPathIndex == SPRequestModule.PathIndex._vti_bin && (text4.EndsWith(".svc", StringComparison.Ordinal) || text4.EndsWith(".svc/", StringComparison.Ordinal)) && !"/mex".Equals(text5, StringComparison.OrdinalIgnoreCase) && SPRequestModule.ShouldRewritePathInfoUsingAuthScheme(text4, context.Request.PhysicalPath))
				{
					text5 = context.Request.PathInfo;
					bool flag13 = false;
					global::System.Web.HttpContext.Current.Items["Microsoft.SharePoint.Linq.DataService.OriginalPathAndQuery"] = global::System.Web.HttpContext.Current.Request.Url.PathAndQuery;
					if (SPSecurity.AuthenticationMode == AuthenticationMode.Windows)
					{
						string text13 = context.Request.LogonUserIdentity.AuthenticationType;
						if (string.IsNullOrEmpty(text13))
						{
							text5 = "/anonymous" + text5;
							flag13 = true;
						}
						else
						{
							text13 = text13.ToUpperInvariant();
							string text7;
							if ((text7 = text13) != null)
							{
								if (!(text7 == "NTLM"))
								{
									if (!(text7 == "DIGEST"))
									{
										if (!(text7 == "BASIC"))
										{
											if (text7 == "NEGOTIATE")
											{
												text5 = "/negotiate" + text5;
												flag13 = true;
											}
										}
										else
										{
											text5 = "/basic" + text5;
											flag13 = true;
										}
									}
									else
									{
										text5 = "/digest" + text5;
										flag13 = true;
									}
								}
								else
								{
									text5 = "/ntlm" + text5;
									flag13 = true;
								}
							}
						}
					}
					if (text4.EndsWith("listdata.svc", StringComparison.OrdinalIgnoreCase) && !text5.EndsWith("/"))
					{
						text5 += "/";
						flag13 = true;
					}
					if (flag13)
					{
						context.RewritePath(text4, text5, text6);
					}
				}
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_ULS_Correlation, ULSTraceLevel.Verbose))
			{
				string name = context.User.Identity.Name;
				if (!string.IsNullOrEmpty(name))
				{
					ULS.CorrelationAdd("User", name);
				}
			}
			this.RestoreOriginalPath();
			ULS.SendTraceTag(5595617U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostAuthenticateRequestHandler End");
		}

		// Token: 0x0600A482 RID: 42114 RVA: 0x0042D578 File Offset: 0x0042B778
		private static bool IsReadRequest(global::System.Web.HttpRequest request)
		{
			return request.RequestType.Equals("GET");
		}

		// Token: 0x17003212 RID: 12818
		// (get) Token: 0x0600A483 RID: 42115 RVA: 0x0042D58A File Offset: 0x0042B78A
		private static Random RandomNumberGenerator
		{
			get
			{
				Random random;
				if ((random = SPRequestModule.randomNumberGenerator) == null)
				{
					random = (SPRequestModule.randomNumberGenerator = new Random());
				}
				return random;
			}
		}

		// Token: 0x0600A484 RID: 42116 RVA: 0x0042D5A0 File Offset: 0x0042B7A0
		private static int GetRetryAfterInterval()
		{
			return SPRequestModule.RandomNumberGenerator.Next(120, 240);
		}

		// Token: 0x0600A485 RID: 42117 RVA: 0x0042D73C File Offset: 0x0042B93C
		private static bool ShouldRewritePathInfoUsingAuthScheme(string requestVirtualPath, string physicalPath)
		{
			bool ret = false;
			if (!SPRequestModule.s_rewritePathInfoUsingAuthSchemeCache.TryGetValue(requestVirtualPath, out ret))
			{
				Microsoft.SharePoint.Utilities.SecurityContext.RunAsProcess(delegate
				{
					if (physicalPath.EndsWith("\\", StringComparison.Ordinal))
					{
						physicalPath = physicalPath.Substring(0, physicalPath.Length - 1);
					}
					if (global::System.IO.File.Exists(physicalPath))
					{
						try
						{
							string text = global::System.IO.File.ReadAllText(physicalPath);
							Match match = Regex.Match(text, "<%\\s*@\\s*ServiceHost\\s+[^%\\>]*Factory\\s*=\\s*\"(?<factorytype>[^%\\>\"]+)\"[^%\\>]*%>", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
							if (match != null && match.Success)
							{
								string value = match.Groups["factorytype"].Value;
								if (!string.IsNullOrEmpty(value))
								{
									Type type = Type.GetType(value);
									if (type != null)
									{
										ServiceFactoryUsingAuthSchemeInEndpointAddressAttribute serviceFactoryUsingAuthSchemeInEndpointAddressAttribute = (ServiceFactoryUsingAuthSchemeInEndpointAddressAttribute)Attribute.GetCustomAttribute(type, typeof(ServiceFactoryUsingAuthSchemeInEndpointAddressAttribute), true);
										if (serviceFactoryUsingAuthSchemeInEndpointAddressAttribute != null)
										{
											ret = serviceFactoryUsingAuthSchemeInEndpointAddressAttribute.UsingAuthSchemeInEndpointAddress;
										}
									}
									else
									{
										ULS.SendTraceTag(1719154541U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Cannot load type for factory of service at {0} whose factory type is {1}.", new object[] { requestVirtualPath, value });
									}
								}
							}
							else
							{
								ULS.SendTraceTag(1719154542U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Cannot find factory type for service at {0}", new object[] { requestVirtualPath });
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1719154543U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Application error when check service at {0}, Error={1}", new object[]
							{
								requestVirtualPath,
								ex.ToString()
							});
						}
					}
				});
				ULS.SendTraceTag(1719154544U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Service at {0} implemented interface IServiceFactoryUsingAuthSchemeInEndpointAddress: {1}", new object[] { requestVirtualPath, ret });
				SPRequestModule.s_rewritePathInfoUsingAuthSchemeCache[requestVirtualPath] = ret;
			}
			return ret;
		}

		// Token: 0x0600A486 RID: 42118 RVA: 0x0042D7E8 File Offset: 0x0042B9E8
		private void PostAuthorizeRequestHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595618U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostAuthorizeRequestHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			if (this._originalPathRestored)
			{
				SPRequestModule.RewritePath(global::System.Web.HttpContext.Current, this._newPath);
				this._originalPathRestored = false;
			}
			ULS.SendTraceTag(5595619U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Verbose, "SPRequestModule.PostAuthorizeRequestHandler End");
		}

		// Token: 0x0600A487 RID: 42119 RVA: 0x0042D84C File Offset: 0x0042BA4C
		private void ErrorHandler(HttpApplication app, bool errorIsOnErrorPage)
		{
			global::System.Web.HttpContext context = app.Context;
			Page page = ((context == null) ? null : (context.Handler as Page));
			if (context == null)
			{
				return;
			}
			Exception ex = context.Error;
			if (ex == null)
			{
				ex = SPThreadContext.Items["Recover_ErrorMessage"] as Exception;
				if (ex == null)
				{
					return;
				}
				SPThreadContext.Items["Recover_ErrorMessage"] = null;
			}
			if (ex is SPException)
			{
				int errorCode = ((SPException)ex).ErrorCode;
				if (errorCode == -2130575241 || errorCode == -2130575247)
				{
					SPUtilityInternal.Send403(context, false);
					return;
				}
			}
			if (ex is SecurityException || ex is PolicyException)
			{
				ULSEvent.eventULS6615.Send(ex.Message);
				context.Items["SLAPIErrorCallStack"] = ex.StackTrace;
			}
			else if (ex.InnerException is SecurityException || ex.InnerException is PolicyException)
			{
				ULSEvent.eventULS6616.Send(ex.InnerException.Message);
				context.Items["SLAPIErrorCallStack"] = ex.InnerException.StackTrace;
			}
			else
			{
				Exception ex2 = ex;
				while (ex2.InnerException != null)
				{
					ex2 = ex2.InnerException;
				}
				string text = ex2.GetType().FullName + ": " + SPException.RemoveNativeStackMessage(ex2.Message) + "\n";
				Exception ex3 = ex;
				while (ex3 != null)
				{
					SPException ex4 = ex3 as SPException;
					if (ex4 != null)
					{
						if (ex4.NativeStackTrace != null)
						{
							text += ex4.NativeStackTrace;
							text += "[Managed code transition]\n";
							break;
						}
						break;
					}
					else
					{
						ex3 = ex3.InnerException;
					}
				}
				text += ex2.StackTrace;
				context.Items["SLAPIErrorCallStack"] = text;
				if (ex.InnerException is SPQueryThrottledException)
				{
					ULS.SendTraceTag(1714959978U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "{0}", new object[] { text });
				}
				else
				{
					SPReliabilityMonitorBase.WriteFailureTag(8233936U, "The HttpApplication failed so log a failure for this request", null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
					ULS.SendTraceTag(1953194357U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "{0}", new object[] { text });
				}
			}
			bool flag = false;
			try
			{
				flag = SafeModeSettings.SafeModeDefaults.CallStack;
				global::System.Web.HttpRequest request = context.Request;
				if (request != null && request.CurrentExecutionFilePath != null)
				{
					string text2 = request.CurrentExecutionFilePath.ToUpperInvariant();
					if (SPUtilityInternal.StsBinaryCompareIndexOf(text2, "XLVIEWER.ASPX") != -1)
					{
						flag = false;
					}
				}
			}
			catch
			{
			}
			if (!flag)
			{
				string text3 = null;
				bool flag2 = false;
				string text4 = null;
				Exception ex5 = ex;
				WebPartException ex6 = null;
				while (ex5.InnerException != null)
				{
					ex5 = ex5.InnerException;
					if (ex5 is WebPartException)
					{
						ex6 = ex5 as WebPartException;
					}
				}
				string text5;
				if (SPRequestModule.s_isAdminWebApp && this.RequestPathIndex == SPRequestModule.PathIndex._admin)
				{
					text5 = ex5.Message;
				}
				else
				{
					text5 = null;
				}
				Exception ex7;
				string text6 = SPUtility.GetErrorMessageFromException(ex, false, text5, out ex7);
				try
				{
					SPException ex8 = ex7 as SPException;
					if (ex8 != null && (ex8.ErrorCode == -2130239147 || ex8.ErrorCode == -2130245277 || ex8.ErrorCode == -2130575282 || ex8.ErrorCode == -2147023080))
					{
						text6 += "\n{0}";
					}
				}
				catch (Exception)
				{
				}
				if (!this._exclusion && this._SPRequestModuleData != null && this._SPRequestModuleData.DynamicWebPartsLoaded)
				{
					if (ex6 != null)
					{
						flag2 = true;
						text4 = ex6.WebPartTypeName;
					}
					else if (ex7 is MaxZonePartsExceededException)
					{
						flag2 = true;
					}
					else if (this.IsWebPartOnExceptionStack(ex5))
					{
						flag2 = true;
					}
					if (flag2)
					{
						SPWeb spweb = null;
						try
						{
							spweb = SPControl.GetContextWeb(context);
						}
						catch
						{
						}
						if (spweb != null)
						{
							text3 = SPRequestModule.GetContentsPageUrl(context, spweb, true, SPRequestModule.GetPageViewForContentsPage(context));
							if (text4 != null)
							{
								text6 = SPResource.GetString("SpecificWebPartError", new object[] { text4, text6 });
							}
						}
						else
						{
							flag2 = false;
						}
					}
				}
				if (page != null && page.IsCallback)
				{
					context.Response.Clear();
					context.ClearError();
					context.Response.Output.Write(" <div class=\"ms-error\">" + SPEncode.HtmlEncode(text6) + "</div>");
					ULS.SendTraceTag(22147276U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "SPRequestModule.ErrorHandler: Ending HttpResponse object.");
					context.Response.End();
					return;
				}
				if (page != null && ScriptManager.GetCurrent(page) != null && ScriptManager.GetCurrent(page).IsInAsyncPostBack)
				{
					if (context.Items.Contains("TenantAdmin.ErrorMessage"))
					{
						text6 += context.Items["TenantAdmin.ErrorMessage"].ToString();
					}
					ScriptManager current = ScriptManager.GetCurrent(page);
					current.AsyncPostBackErrorMessage = text6;
					context.Items["System.Web.UI.PageRequestManager:AsyncPostBackErrorMessage"] = text6;
					return;
				}
				SPRequestModule.HandleAccessDenied(ex5);
				if (this._moduleIntanceInitialized && !errorIsOnErrorPage)
				{
					if (ex7 is ViewStateException)
					{
						SPUtility.TransferToErrorPage(text6 + "\n\n{0}", SPResource.GetString("RefreshPage", new object[0]), context.Request.Url.GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped));
						return;
					}
					if (flag2)
					{
						text6 = text6 + "\n\n" + SPResource.GetString("MaintenancePageDescription", new object[0]);
						SPUtility.TransferToErrorPage(text6, SPResource.GetString("MaintenancePageLinkText", new object[0]), text3);
						return;
					}
					SPException ex9 = ex7 as SPException;
					if (ex9 != null)
					{
						int errorCode2 = ex9.ErrorCode;
						if (errorCode2 <= -2130575270)
						{
							if (errorCode2 <= -2130575295)
							{
								if (errorCode2 == -2147023080)
								{
									goto IL_0607;
								}
								switch (errorCode2)
								{
								case -2130575296:
								case -2130575295:
									break;
								default:
									goto IL_0678;
								}
							}
							else
							{
								if (errorCode2 == -2130575282)
								{
									goto IL_0607;
								}
								switch (errorCode2)
								{
								case -2130575273:
								case -2130575272:
								case -2130575271:
								case -2130575270:
									break;
								default:
									goto IL_0678;
								}
							}
						}
						else if (errorCode2 <= -2130575160)
						{
							if (errorCode2 != -2130575199 && errorCode2 != -2130575160)
							{
								goto IL_0678;
							}
						}
						else
						{
							if (errorCode2 != -2130245277 && errorCode2 != -2130239147)
							{
								goto IL_0678;
							}
							goto IL_0607;
						}
						SPRequestModule.SetupAdditionalHelpLink(app.Context, "FormulaSyntaxHelpLinkText", "WSSEndUser_FormulaSyntaxError");
						goto IL_0678;
						IL_0607:
						string text7 = null;
						string text8 = null;
						try
						{
							SPRequestModule.SetupNotificationWorkItem(app.Context);
							SPContext context2 = SPContext.GetContext(context);
							if (context2 != null)
							{
								SPWeb web = context2.Web;
								if (web != null)
								{
									text8 = web.Url + "/" + SPUtility.GetLayoutsFolder(web) + "/RecycleBin.aspx";
									text7 = SPResource.GetString("SPOverQuotaErrorPageLink", new object[0]);
								}
							}
						}
						catch (Exception)
						{
						}
						try
						{
							SPUtility.TransferToErrorPage(text6, text7, text8);
						}
						catch
						{
						}
						return;
					}
					try
					{
						IL_0678:
						SPUtility.TransferToErrorPage(text6);
					}
					catch
					{
					}
					return;
				}
				else
				{
					try
					{
						app.Response.Clear();
						app.Context.ClearError();
						SPHttpUtility.HtmlEncode(text6, app.Response.Output);
						app.Response.ContentType = "text/html";
					}
					finally
					{
						app.CompleteRequest();
					}
				}
			}
		}

		// Token: 0x0600A488 RID: 42120 RVA: 0x0042DF78 File Offset: 0x0042C178
		private void PostLogRequestHandler(object oSender, EventArgs ea)
		{
			ULS.SendTraceTag(5595648U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostLogRequestHandler Begin");
			if (this._isAnonymousStaticRequest)
			{
				return;
			}
			if (AuthenticationMode.Forms == SPSecurity.AuthenticationMode && global::System.Web.HttpContext.Current.Response.StatusCode == 401)
			{
				this.RestoreOriginalPath();
			}
			ULS.SendTraceTag(5595649U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.PostLogRequestHandler End");
		}

		// Token: 0x0600A489 RID: 42121 RVA: 0x0042E000 File Offset: 0x0042C200
		private void EndRequestHandler(object oSender, EventArgs ea)
		{
			SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = null;
			ULS.SendTraceTag(5595650U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.EndRequestHandler Begin");
			global::System.Web.HttpContext httpContext = null;
			long num = -1L;
			long num2 = -1L;
			try
			{
				this.PreSendRequestHeaders(oSender, ea);
				ULS.FlushMicroTrace();
				if (!this._isPingRequest && (!this._isAnonymousStaticRequest || this._isRequestManagementRequest))
				{
					HttpApplication httpApplication = oSender as HttpApplication;
					httpContext = ((httpApplication == null) ? null : httpApplication.Context);
					using (new SPMonitoredScope("EndRequestHandler SharePointEndRequest", 500U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(0)
					}))
					{
						SPHttpApplication sphttpApplication = httpApplication as SPHttpApplication;
						if (sphttpApplication != null)
						{
							sphttpApplication.FireEndEvents(oSender, ea);
						}
					}
					if (httpContext != null)
					{
						Stopwatch stopwatch = (Stopwatch)httpContext.Items["requestTimelineMs"];
						if (stopwatch != null)
						{
							stopwatch.Stop();
						}
						if (!SPKillSwitch.IsActivated(SPRequestModule.ModuleTracerKillSwitch, "01/25/2018", "kill switch for request timeline module tracer"))
						{
							Dictionary<string, long> dictionary = (Dictionary<string, long>)httpContext.Items["requestTimeForModules"];
							if (dictionary != null)
							{
								uint num3 = 35440717U;
								ULSCatBase msoulscat_WSS_Runtime = ULSCat.msoulscat_WSS_Runtime;
								ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
								string text = "Data collected from request timeline: {0}";
								object[] array = new object[1];
								array[0] = string.Join(";", dictionary.Select<KeyValuePair<string, long>, string>((KeyValuePair<string, long> x) => x.Key + "=" + x.Value));
								ULS.SendTraceTag(num3, msoulscat_WSS_Runtime, ulstraceLevel, text, array);
							}
						}
						Stream stream = (Stream)httpContext.Items["prefetchStream"];
						if (stream != null)
						{
							stream.Dispose();
						}
						Stream stream2 = (Stream)httpContext.Items["prefetchStreamToDispose"];
						if (stream2 != null)
						{
							stream2.Dispose();
						}
					}
					try
					{
						try
						{
							this.LogRequestUsage(httpContext);
							global::System.Web.HttpRequest httpRequest;
							sprequestUsageMonitoredScope = this.GetRequestScope(httpContext, out httpRequest);
							if (sprequestUsageMonitoredScope != null)
							{
								ISPScopedPerformanceMonitor monitor = sprequestUsageMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
								if (monitor != null)
								{
									num = Convert.ToInt64(monitor.Value, CultureInfo.InvariantCulture);
								}
								num2 = sprequestUsageMonitoredScope.IisLatency;
							}
							if (httpContext != null && httpContext.Request != null && httpContext.User != null && httpContext.User.Identity != null && httpContext.User.Identity.IsAuthenticated && !string.IsNullOrEmpty(SPCurrentUsernameMonitor.GetCurrentUserName()))
							{
								ULS.SendTraceTag(4048154U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "This request is eligible for user engagement data");
								SPUserEngagement.WriteLog("AuthenticatedRequest", null);
								ULS.SendTraceTag(4048155U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "Base user engagement request logged");
							}
							else
							{
								ULS.SendTraceTag(4048156U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Verbose, "This request is not eligible for user engagement data");
							}
						}
						catch (ThreadAbortException ex)
						{
							ULS.SendTraceTag(2123598U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ERROR: An exception was thrown during SPRequestModule.EndRequestHandler while collecting usage data.   Exception data: {0}\nInner exception data: {1}", new object[]
							{
								ex.ToString(),
								(ex.InnerException == null) ? "null" : ex.InnerException.ToString()
							});
						}
						catch
						{
						}
						SPRequestModule.CheckFlightMonitor();
						httpContext.Items[typeof(SPRequestModuleData)] = null;
						SPSecurity.ClearApplicationPrincipal(false);
						SPSecurity.GrantAdditionalPermissionsInScope.EnsureScopesClearedAtRequestEnd();
						if (httpContext != null)
						{
							SPGlobal.ForceDehydrateHttpContextWorkflows(httpContext);
							SPRequestModule.CleanCachedVariantConfigSnapshots(httpContext);
						}
					}
					catch (Exception ex2)
					{
						try
						{
							ULS.SendTraceTag(960000631U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "{0}", new object[] { "ERROR: An exception was thrown during SPRequestModule.EndRequestHandler.   Exception data: " + ex2.ToString() });
						}
						catch
						{
						}
					}
				}
			}
			finally
			{
				this._SPRequestModuleData = null;
				this._exclusion = false;
				this.RequestPathIndex = SPRequestModule.PathIndex.Other;
				this._newPath = null;
				this._originalPathRestored = false;
				this._isMobileRequest = false;
				this._isRequestManagementRequest = false;
				this._isPingRequest = false;
				try
				{
					SPRequestPendingDisposableObjectManager.DisposePendingDisposableObjects();
					using (new SPMonitoredScope("EndRequestHandler SPRequest Disposal", 500U, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(0)
					}))
					{
						SPRequestManager.ForceDisposal();
					}
					SPRequestsProfiler.Local.RequestEnd();
					if (httpContext != null)
					{
						global::System.Web.HttpResponse response = httpContext.Response;
						if (response != null && httpContext.Items["no-additional-http-header-at-end-request"] == null)
						{
							try
							{
								if (num >= 0L)
								{
									response.AddHeader("SPRequestDuration", num.ToString(CultureInfo.InvariantCulture));
								}
								if (num2 >= 0L)
								{
									response.AddHeader("SPIisLatency", num2.ToString(CultureInfo.InvariantCulture));
								}
							}
							catch
							{
							}
						}
					}
					if (sprequestUsageMonitoredScope == null)
					{
						sprequestUsageMonitoredScope = SPRequestUsageMonitoredScope.Local;
					}
					if (sprequestUsageMonitoredScope != null)
					{
						sprequestUsageMonitoredScope.Dispose();
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(7889361U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ERROR: An exception happened when disposing SPRequest and SPRequestUsageMonitoredScope objects. Exception: {0}", new object[] { ex3.ToString() });
				}
				if (this._aggregateResourceTally != null)
				{
					this._aggregateResourceTally.Dispose();
					this._aggregateResourceTally = null;
				}
				ULS.SendTraceTag(5595651U, ULSCat.msoulscat_WSS_AspRuntime, ULSTraceLevel.Medium, "SPRequestModule.EndRequestHandler End");
				foreach (string text2 in SPRequestModule.s_FirstChanceExceptionCount.Keys)
				{
					if (SPRequestModule.s_FirstChanceExceptionCount.ContainsKey(text2) && SPRequestModule.s_FirstChanceExceptionCount[text2] > this.c_TooManyExceptionsThreshold)
					{
						int num4;
						SPRequestModule.s_FirstChanceExceptionCount.TryRemove(text2, out num4);
						ULS.SendTraceTag(7164057U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Detected intensive exceptions: count={0}, {1}", new object[] { num4, text2 });
					}
				}
				using (new SPMonitoredScope("SPRequestModule.ULS.TraceCacheFlush", 10U, new ISPScopedPerformanceMonitor[0]))
				{
					ULS.TraceCacheFlush();
				}
				ULS.UnMarkNeedFlushTraceCacheOnError();
				ULS.TurnOffThreadCache();
			}
		}

		// Token: 0x0600A48A RID: 42122 RVA: 0x0042E660 File Offset: 0x0042C860
		private static void CheckFlightMonitor()
		{
			try
			{
				if (SPGlobal.IsSPO)
				{
					SPRequestModule.s_requestCount = ++SPRequestModule.s_requestCount % 10;
					if (SPRequestModule.s_requestCount == 0)
					{
						if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AlwaysOnFeature))
						{
							ULSEvent.eventAlwaysOnFeatureOff.Send(FlightHelper.GetCurrentAppDomain());
						}
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AlwaysOffFeature))
						{
							ULSEvent.eventAlwaysOffFeatureOn.Send(FlightHelper.GetCurrentAppDomain());
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6337288U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Exception when checking flight monitors. Message: {0}\tStackTrace: {1}", new object[] { ex.Message, ex.StackTrace });
			}
		}

		// Token: 0x0600A48B RID: 42123 RVA: 0x0042E714 File Offset: 0x0042C914
		private static void CleanCachedVariantConfigSnapshots(global::System.Web.HttpContext context)
		{
			if (context == null || context.Items == null)
			{
				ULS.SendTraceTag(6825683U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "No HttpContext object or items to clean");
				return;
			}
			IDictionary items = context.Items;
			if (items.Contains("VCSNAPSHOT"))
			{
				items.Remove("VCSNAPSHOT");
				ULS.SendTraceTag(6825684U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "The default variant configuration snapshot was cleaned from HttpContext items cache");
			}
			if (items.Contains("VCNOCULTURESNAPSHOT"))
			{
				items.Remove("VCNOCULTURESNAPSHOT");
				ULS.SendTraceTag(6825685U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Verbose, "The variant configuration snapshot without culture was cleaned from HttpContext items cache");
			}
		}

		// Token: 0x0600A48C RID: 42124 RVA: 0x0042E7A8 File Offset: 0x0042C9A8
		private static void ReportToUal(global::System.Web.HttpContext context)
		{
			if (SPRequestModule.s_isUalEnabled && context != null && context.User != null && context.User.Identity != null)
			{
				string name = context.User.Identity.Name;
				if (!string.IsNullOrEmpty(name))
				{
					if (!SPRequestModule.s_isUalStarted)
					{
						SPFarm local = SPFarm.Local;
						SPRequestModule.StartUALReporting(local);
						if (!SPRequestModule.s_isUalEnabled)
						{
							return;
						}
					}
					SPOneTimeUserLogger sponeTimeUserLogger = SPRequestModule.s_ualLoggedUsers.Get(name);
					if (sponeTimeUserLogger != null)
					{
						sponeTimeUserLogger.Log(context, name);
						return;
					}
					ULS.SendTraceTag(1425997U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Unable to log license information for user '{0}' to UAL.", new object[] { name });
				}
			}
		}

		// Token: 0x0600A48D RID: 42125 RVA: 0x0042E848 File Offset: 0x0042CA48
		private static void StartUALReporting(SPFarm contextFarm)
		{
			lock (SPRequestModule.s_ualStartLock)
			{
				if (SPRequestModule.s_isUalEnabled)
				{
					if (!SPRequestModule.s_isUalStarted)
					{
						List<Guid> list = new List<Guid>();
						foreach (KeyValuePair<string, UserLicenseInfo> keyValuePair in contextFarm.UserLicensableEntityMappingManager.UserLicenseInformation)
						{
							list.Add(keyValuePair.Value.Id);
						}
						object obj2 = list.ToArray();
						using (SPRequestAny requestAny = SPFarm.RequestAny)
						{
							if (!requestAny.Request.StartUALReporting(ref obj2))
							{
								SPRequestModule.s_isUalEnabled = false;
								return;
							}
						}
						SPRequestModule.s_isUalStarted = true;
					}
				}
			}
		}

		// Token: 0x0600A48E RID: 42126 RVA: 0x0042E934 File Offset: 0x0042CB34
		private static void InitSitePropertiesFromSiteMap(SPRequestUsageEntry requestEntry)
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			string text = null;
			string text2 = null;
			string text3 = null;
			string text4 = null;
			bool flag;
			Guid guid;
			Guid guid2;
			Guid guid3;
			Guid guid4;
			SPUrlZone spurlZone;
			string text5;
			bool flag2;
			bool flag3;
			Uri uri;
			SPSite.LookupSiteInfo(SPFarm.Local, true, false, ref contextUri, out flag, out guid, out guid2, out guid3, out guid4, out spurlZone, out text5, out flag2, out flag3, out text, out text2, out text3, out text4, out uri);
			requestEntry.WebApplicationId = guid;
			requestEntry.SiteSubscriptionId = guid4;
			requestEntry.SiteId = guid3;
		}

		// Token: 0x0600A48F RID: 42127 RVA: 0x0042E994 File Offset: 0x0042CB94
		private void LogRequestUsage(global::System.Web.HttpContext context)
		{
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				global::System.Web.HttpRequest httpRequest = null;
				global::System.Web.HttpResponse httpResponse = null;
				if (context != null)
				{
					httpRequest = context.Request;
					httpResponse = context.Response;
					if (httpRequest != null && httpResponse != null)
					{
						ULS.SendTraceTag(3765392U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Sending HTTP response {0} for HTTP {1} request", new object[] { httpResponse.StatusCode, httpRequest.RequestType });
						if (httpResponse.StatusCode == 401 && !SPKillSwitch.IsActivated(SPRequestModule.TraceWWWAuthenticateHeaderValue, "3/6/2018", "Trace WWW-Authenticate header value for 401 responses"))
						{
							string text = httpResponse.Headers["WWW-Authenticate"];
							if (!string.IsNullOrEmpty(text))
							{
								string[] array = text.Split(new char[] { ' ' });
								ULS.SendTraceTag(36537886U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "Sending WWW-Authenticate header with response. {0}", new object[] { array[0] });
							}
						}
					}
				}
				SPRequestUsageMonitoredScope requestScope = this.GetRequestScope(context, out httpRequest);
				if (requestScope != null && httpRequest != null && httpResponse != null)
				{
					SPUsageManager local = SPUsageManager.Local;
					if (!(local == null) && local.LoggingEnabled && (!local.FilteringEnabled || SPRequestModule.IsLoggingRequest(context)))
					{
						using (new SPMonitoredScope("LogRequestUsage", 500U, new ISPScopedPerformanceMonitor[]
						{
							new SPSqlQueryCounter(1)
						}))
						{
							SPRequestUsageEntry sprequestUsageEntry = new SPRequestUsageEntry();
							Uri contextUri = SPAlternateUrl.ContextUri;
							Uri uri = new Uri(contextUri, httpRequest.RawUrl);
							if (!SPUtilityInternal.StsContains(uri.AbsolutePath, "/_vti_bin/wopi.ashx"))
							{
								sprequestUsageEntry.QueryString = ((uri != null) ? uri.Query : httpRequest.ServerVariables["QUERY_STRING"]);
								sprequestUsageEntry.QueryString = SPShareByLinkHelper.SanitizeGuestAccessQueryString(sprequestUsageEntry.QueryString);
							}
							if (!SPKillSwitch.IsActivated(SPRequestModule.RemoveQueryStringForTeamsLogonKillSwitch, "02/13/2018", "kill switch for removal of query string for teamslogon") && SPUtilityInternal.StsContains(uri.AbsolutePath, "teamslogon.aspx"))
							{
								sprequestUsageEntry.QueryString = string.Empty;
							}
							if (httpRequest.UrlReferrer != null)
							{
								sprequestUsageEntry.ReferrerUrl = httpRequest.UrlReferrer.GetLeftPart(UriPartial.Path);
								sprequestUsageEntry.ReferrerQueryString = SPShareByLinkHelper.SanitizeGuestAccessQueryString(httpRequest.UrlReferrer.Query);
							}
							sprequestUsageEntry.RequestType = ((httpRequest.RequestType == null) ? string.Empty : httpRequest.RequestType);
							sprequestUsageEntry.UserAgent = httpRequest.UserAgent;
							sprequestUsageEntry.User = ((SPUtility.IsUserAnonymous && !this._isRequestManagementRequest) ? SPRequestModule.GetUsageIdCookie(context) : null);
							if (string.Compare(httpRequest.Browser.Type, "Desktop", true, CultureInfo.InvariantCulture) == 0)
							{
								sprequestUsageEntry.Browser = "Safari";
							}
							else
							{
								sprequestUsageEntry.Browser = ((httpRequest.Browser != null) ? httpRequest.Browser.Type : null);
							}
							sprequestUsageEntry.SessionId = SPThreadContext.Items["HttpSessionState.SessionID"] as string;
							sprequestUsageEntry.HttpStatus = (short)httpResponse.StatusCode;
							sprequestUsageEntry.BytesSent = ((this._SPRequestModuleData != null) ? ((int)this._SPRequestModuleData.Bytes) : 0);
							string text2 = httpResponse.Headers["X-SharePointHealthScore"];
							short num;
							if (text2 != null && short.TryParse(text2, out num))
							{
								sprequestUsageEntry.HealthScore = new short?(num);
							}
							SPWeb spweb = SPControl.TryGetContextWeb(context);
							SPSite spsite = ((spweb != null) ? spweb.Site : null);
							string text3 = null;
							string text4 = null;
							string text5 = null;
							string text6 = null;
							bool flag = contextUri.AbsolutePath != null && contextUri.AbsolutePath.IndexOf("cellstorage", StringComparison.InvariantCultureIgnoreCase) > 0;
							if (spsite != null && !flag)
							{
								sprequestUsageEntry.WebApplicationId = ((spsite.WebApplication != null) ? spsite.WebApplication.Id : Guid.Empty);
								sprequestUsageEntry.SiteSubscriptionId = ((spsite.SiteSubscription != null) ? spsite.SiteSubscription.Id : Guid.Empty);
								sprequestUsageEntry.SiteId = spsite.ID;
								sprequestUsageEntry.WebId = spweb.ID;
								sprequestUsageEntry.MUIEnabled = spweb.IsMultilingual;
								sprequestUsageEntry.WebCulture = spweb.UICulture.LCID;
								sprequestUsageEntry.UICulture = CultureInfo.CurrentUICulture.LCID;
								sprequestUsageEntry.SQLAzureContentDatabase = spsite.ContentDatabase.IsSqlAzure;
								sprequestUsageEntry.ContentDatabase = spsite.ContentDatabase.Name;
								text3 = spsite.ServerUrl.ToLowerInvariant();
								string serverRelativeUrl = spweb.ServerRelativeUrl;
								text4 = spsite.ServerRelativeUrl;
								if (serverRelativeUrl != null && text4 != null && serverRelativeUrl.Length >= text4.Length)
								{
									text5 = serverRelativeUrl.Substring(text4.Length, serverRelativeUrl.Length - text4.Length);
								}
								if (spweb.DefaultUrl != null && spweb.Url != null && spweb.DefaultUrl.Length >= spweb.Url.Length)
								{
									int num2 = spweb.DefaultUrl.IndexOf('?');
									if (num2 >= spweb.Url.Length)
									{
										text6 = spweb.DefaultUrl.Substring(spweb.Url.Length, num2 - spweb.Url.Length);
									}
									else
									{
										text6 = spweb.DefaultUrl.Substring(spweb.Url.Length);
									}
								}
								SPContext context2 = SPContext.GetContext(context);
								if (!SPKillSwitch.IsActivated(new Guid("54E603CC-0E90-4FF1-931E-D7D5D0145DC9"), "03/30/2016", "Force fetch ContentTypeId for logging"))
								{
									try
									{
										if (context2 != null && !context2.IsContentTypeCached && spweb.CurrentUser != null && uri != null && !string.IsNullOrWhiteSpace(uri.AbsolutePath) && string.Compare(Path.GetExtension(uri.AbsolutePath), ".aspx", true) == 0 && !this.IsWellKnownHighFrequencyAspxPage(Path.GetFileName(uri.AbsolutePath)))
										{
											SPContentType contentType = context2.ContentType;
										}
									}
									catch (Exception ex)
									{
										ULS.SendExceptionTag(18372618U, ULSCat.msoulscat_WSS_Runtime, ex, "attempt to force refresh content type ID failed", new object[0]);
									}
								}
								if (context2 != null && context2.IsContentTypeCached)
								{
									sprequestUsageEntry.ContentTypeId = context2.ContentType.Id.ToString();
								}
								if (context2 != null && context2.IsListItemCached)
								{
									sprequestUsageEntry.Title = this.UsageRequestTitle(context2);
								}
							}
							else
							{
								SPRequestModule.InitSitePropertiesFromSiteMap(sprequestUsageEntry);
								text3 = ((uri != null) ? uri.GetLeftPart(UriPartial.Authority) : null);
								text6 = ((uri != null) ? uri.AbsolutePath : null);
							}
							sprequestUsageEntry.ServerUrl = (string.IsNullOrEmpty(text3) ? text3 : text3.ToLowerInvariant());
							sprequestUsageEntry.SiteUrl = (string.IsNullOrEmpty(text4) ? text4 : text4.ToLowerInvariant());
							sprequestUsageEntry.WebUrl = (string.IsNullOrEmpty(text5) ? text5 : text5.ToLowerInvariant());
							sprequestUsageEntry.DocNameAndPath = (string.IsNullOrEmpty(text6) ? "/" : text6);
							if (context.Items.Contains("CobaltRequestUsageData"))
							{
								CobaltRequestUsageData cobaltRequestUsageData = context.Items["CobaltRequestUsageData"] as CobaltRequestUsageData;
								if (cobaltRequestUsageData != null)
								{
									sprequestUsageEntry.VirtualDocNameAndPath = cobaltRequestUsageData.DocumentPath;
									sprequestUsageEntry.ClientCorrelationId = cobaltRequestUsageData.ClientCorrelationId;
									sprequestUsageEntry.OriginalFileSize = cobaltRequestUsageData.OriginalFileSize;
									sprequestUsageEntry.FinalFileSize = cobaltRequestUsageData.FinalFileSize;
									sprequestUsageEntry.EventName = cobaltRequestUsageData.EventName;
									sprequestUsageEntry.RoundtripMilliseconds = cobaltRequestUsageData.RoundtripMilliseconds;
									sprequestUsageEntry.CobaltTelemetry = cobaltRequestUsageData.CobaltTelemetry;
									sprequestUsageEntry.CobaltClientScenarioInfo = new int?((int)cobaltRequestUsageData.ClientScenarioFlags.Value);
									sprequestUsageEntry.CobaltContentRequestResult = cobaltRequestUsageData.ContentRequestResult;
								}
							}
							sprequestUsageEntry.UserKey = SPUserEngagement.GetUserKey();
							sprequestUsageEntry.ClientTag = SPUtility.GetUsageEntryClientTag(context);
							SPAppRequestContext spappRequestContext = SPAppRequestContext.PeekCurrent();
							if (spappRequestContext != null && SPServiceContext.Current != null)
							{
								sprequestUsageEntry.AppId = spappRequestContext.AppIdentifier;
								sprequestUsageEntry.AppTitle = spappRequestContext.GetAppPrincipalInfo(SPServiceContext.Current).Title;
							}
							else if (!SPKillSwitch.IsActivated(SPRequestModule.InternalWorkloadAppTitleKillSwitchId, "5/9/2017", "InternalWorkloadAppTitleKillSwitchId") && SPGlobal.IsSPO && context.Items.Contains("X-SP-Internal-Workload-AppTitle"))
							{
								sprequestUsageEntry.AppId = string.Empty;
								sprequestUsageEntry.AppTitle = context.Items["X-SP-Internal-Workload-AppTitle"].ToString();
							}
							else if (!SPKillSwitch.IsActivated(SPUtility.UseCookieForWorkloadAppTitleAttributionKillSwitchId, "7/19/2017", "UseCookieForWorkloadAppTitleAttributionKillSwitchId") && SPGlobal.IsSPO && httpRequest.Cookies[SPUtility.WorkloadAttributionCookieName] != null)
							{
								HttpCookie httpCookie = httpRequest.Cookies[SPUtility.WorkloadAttributionCookieName];
								string text7 = httpCookie.Values[SPUtility.WorkloadAttributionCookieRequestUrl];
								string leftPart = httpRequest.UrlReferrer.GetLeftPart(UriPartial.Path);
								if (httpResponse.ContentType != null && text7 != null && leftPart != null && text7.Equals(leftPart, StringComparison.OrdinalIgnoreCase) && (httpResponse.ContentType.Contains("text/css") || httpResponse.ContentType.Contains("application/javascript") || httpResponse.ContentType.Contains("application/json") || httpResponse.ContentType.Contains("image/")))
								{
									sprequestUsageEntry.AppId = string.Empty;
									sprequestUsageEntry.AppTitle = httpCookie.Values[SPUtility.WorkloadAttributionCookieAppTitle] + "-dependency-" + httpResponse.ContentType.Split(new char[] { ';' })[0];
								}
							}
							if (context.Items.Contains("Microsoft.SharePoint.Client.RequestId"))
							{
								sprequestUsageEntry.RequestId = (Guid)context.Items["Microsoft.SharePoint.Client.RequestId"];
							}
							sprequestUsageEntry.ClientSvcCall = new short?((short)SPRequestModule.DetermineClientSvcCallType(context));
							sprequestUsageEntry.EdgeEnvironment = httpRequest.Headers["x-fd-edgeenvironment"];
							Guid empty = Guid.Empty;
							Guid.TryParse(httpRequest.Headers["x-fd-eventid"], out empty);
							sprequestUsageEntry.EdgeEventId = empty;
							if (SPGlobal.IsSPO)
							{
								sprequestUsageEntry.EdgeRefString = httpRequest.Headers["x-fd-ref"];
							}
							sprequestUsageEntry.RequestStatsHeaderValue = httpRequest.Headers["X-RequestStats"];
							if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.PerfNetworkTelemetry, null, null) && context.Items["PerfNetInfo"] != null)
							{
								HttpOutputInspectionStream httpOutputInspectionStream = (HttpOutputInspectionStream)context.Response.Filter;
								sprequestUsageEntry.FirstByteMilliseconds = new long?(httpOutputInspectionStream.FirstBytesMilliseconds);
								sprequestUsageEntry.LastByteMilliseconds = new long?(httpOutputInspectionStream.LastBytesMilliseconds);
							}
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "RWD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "CRD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "AWD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "NWD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "NRD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "FAD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "FWD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "FRD");
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "PUM");
							if (context.Items["BWTC"] is long)
							{
								sprequestUsageEntry.ResponseLengthBytes = new long?((long)context.Items["BWTC"]);
							}
							else if (httpResponse.Headers["Content-Length"] != null)
							{
								sprequestUsageEntry.ResponseLengthBytes = new long?(Convert.ToInt64(httpResponse.Headers["Content-Length"]));
							}
							else if (httpResponse.Headers["Content-Range"] != null)
							{
								ContentRangeHeaderValue contentRangeHeaderValue = ContentRangeHeaderValue.Parse(httpResponse.Headers["Content-Range"]);
								if (contentRangeHeaderValue.From != null && contentRangeHeaderValue.To != null)
								{
									sprequestUsageEntry.ResponseLengthBytes = contentRangeHeaderValue.To - contentRangeHeaderValue.From + 1L;
								}
							}
							SPRequestUsageEntry sprequestUsageEntry2 = sprequestUsageEntry;
							sprequestUsageEntry2.PerfStats += string.Format(CultureInfo.InvariantCulture, "CLN:{0};", new object[] { httpResponse.Headers["Content-Length"] ?? "" });
							SPRequestUsageEntry sprequestUsageEntry3 = sprequestUsageEntry;
							sprequestUsageEntry3.PerfStats += string.Format(CultureInfo.InvariantCulture, "CRG:{0};", new object[] { httpResponse.Headers["Content-Range"] ?? "" });
							sprequestUsageEntry.ReqContentLength = new long?((long)httpRequest.ContentLength);
							if (text6 != null && text6.StartsWith("/_api/v2.0/drives/") && text6.Contains("/streams/content_preview_"))
							{
								string[] array2 = text6.Split(new char[] { '/' });
								string text8 = array2[array2.Length - 2];
								SPRequestUsageEntry sprequestUsageEntry4 = sprequestUsageEntry;
								sprequestUsageEntry4.PerfStats += string.Format(CultureInfo.InvariantCulture, "SNM:{0};", new object[] { text8 });
								if ("true" == httpResponse.Headers["X-SP-RETURNORIGINALSTREAM"])
								{
									SPRequestUsageEntry sprequestUsageEntry5 = sprequestUsageEntry;
									sprequestUsageEntry5.PerfStats += "ROS:1;";
								}
							}
							if (!SPKillSwitch.IsActivated(SPRequestModule.RequestUsageSyntheticKillSwitchId, "12/12/2017", "SyntheticRequestUsage"))
							{
								SPRequestModule.LogSyntheticRequestType(sprequestUsageEntry);
							}
							if (!SPUtility.DisableRequestUsageFileSyncLog)
							{
								if (context.Items.Contains("FileSyncRequestData"))
								{
									sprequestUsageEntry.FileSyncRequestValues = Convert.ToString(context.Items["FileSyncRequestData"]);
								}
								if (context.Items.Contains("FileSyncResponseData"))
								{
									sprequestUsageEntry.FileSyncResponseValues = Convert.ToString(context.Items["FileSyncResponseData"]);
								}
							}
							if (!SPUtility.DisableRequestUsageWopiRequestLog && context.Items.Contains("WopiRequest"))
							{
								sprequestUsageEntry.WopiRequest = Convert.ToString(context.Items["WopiRequest"]);
							}
							SPRequestModule.LogPerfStatIfExists(context, sprequestUsageEntry, "PFT");
							this.CreatePageViewedAuditEntry(spweb, sprequestUsageEntry.ServerUrl, SPResourcePath.FromNonCanonicalUrl(uri.AbsolutePath).ToString(), sprequestUsageEntry.HttpStatus, sprequestUsageEntry.RequestType);
							bool flag2 = SPActivityPipeline.EnabledForInterop && !SPKillSwitch.IsActivated(SPRequestModule.killSwitchInteropForNativeActivityPipeline, "6/9/2017", "Use InteropForNativeActivityPipeline");
							if (flag2 && SPRequestUsageMonitoredScope.Local != null && SPRequestUsageMonitoredScope.Local.HasRecordableActivity && !SPRequestUsageMonitoredScope.Local.HasStoredActivityBeenMergedToAudit)
							{
								ULS.SendTraceTag(25003727U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "No audit event attempted to merge with existing activity event stored in Monitored Scope. Calling WriteActivityNoAudit.");
								ISPActivity activityInfo = SPRequestUsageMonitoredScope.Local.ActivityInfo;
								ActivityResource activityResourceInfo = SPRequestUsageMonitoredScope.Local.ActivityResourceInfo;
								string text9 = SPActivityPipeline.ActivityEntityJson(activityInfo, activityResourceInfo);
								SPActivityPipeline.WriteActivityNoAudit(text9);
							}
							SPRequestModule.LogOverrideUsageData(context, sprequestUsageEntry);
							requestScope.CollectUsageData(sprequestUsageEntry);
							ULS.SendTraceTag(1680894258U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Verbose, "Successfully added requestUsageEntry to CollectUsageData with url {0}", new object[] { uri.OriginalString });
						}
					}
				}
			}
		}

		// Token: 0x0600A490 RID: 42128 RVA: 0x0042F934 File Offset: 0x0042DB34
		private static void LogSyntheticRequestType(SPRequestUsageEntry requestEntry)
		{
			string text = (string.IsNullOrEmpty(requestEntry.EventName) ? "NonSynthetic" : requestEntry.EventName);
			string userAgent = requestEntry.UserAgent;
			if (!string.IsNullOrWhiteSpace(userAgent))
			{
				if (userAgent.IndexOf("ACTIVEMONITORING", StringComparison.OrdinalIgnoreCase) >= 0 && !string.IsNullOrWhiteSpace(requestEntry.DocNameAndPath))
				{
					if (requestEntry.HttpStatus == 200 && userAgent.IndexOf("/TEAMSITEHOMEPAGE", StringComparison.OrdinalIgnoreCase) >= 0 && requestEntry.DocNameAndPath.IndexOf("Home.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						text = "ActiveMonitoringTeamSiteHomePage";
					}
					else if (requestEntry.DocNameAndPath.IndexOf("WopiFrame.aspx", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						Match match = SPRequestModule.s_SyntheticRequestWacClientRegex.Match(userAgent);
						if (match.Success)
						{
							text = match.Groups["Grp1"].Value;
						}
					}
					else if (requestEntry.HttpStatus == 201 && userAgent.IndexOf("/UploadDoc", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						text = "ActiveMonitoringUploadDoc";
					}
					else
					{
						text = "ActiveMonitoringOther";
					}
				}
				else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.LogSyntheticRequestTypeForUploadAndDownloadProbes) && userAgent.IndexOf("4f6753b7-d163-45a2-8efa-05ccbc5b2f43", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					if (userAgent.IndexOf("Op/bits_up", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						if (!string.IsNullOrWhiteSpace(requestEntry.RequestType) && requestEntry.RequestType.Equals("GET", StringComparison.OrdinalIgnoreCase))
						{
							text = "UploadDocPerfProbe-Get";
						}
						else if (!string.IsNullOrWhiteSpace(requestEntry.RequestType) && requestEntry.RequestType.Equals("BITS_POST", StringComparison.OrdinalIgnoreCase))
						{
							if (requestEntry.ReqContentLength == 0L)
							{
								text = "UploadDocPerfProbe-StartSession";
							}
							else
							{
								text = "UploadDocPerfProbe-UploadSession";
							}
						}
						else if (!string.IsNullOrWhiteSpace(requestEntry.RequestType) && requestEntry.RequestType.Equals("POST", StringComparison.OrdinalIgnoreCase))
						{
							text = "UploadDocPerfProbe-EndSession";
						}
						else
						{
							text = "UploadDocPerfProbe-Unknown";
						}
					}
					else if (userAgent.IndexOf("Op/download_aspx", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						text = "DownloadDocPerfProbe";
					}
				}
			}
			requestEntry.SyntheticRequestType = text;
		}

		// Token: 0x0600A491 RID: 42129 RVA: 0x0042FB3C File Offset: 0x0042DD3C
		private static void LogPerfStatIfExists(global::System.Web.HttpContext context, SPRequestUsageEntry requestEntry, string key)
		{
			if (context.Items[key] != null)
			{
				requestEntry.PerfStats += string.Format(CultureInfo.InvariantCulture, "{0}:{1};", new object[]
				{
					key,
					context.Items[key]
				});
			}
		}

		// Token: 0x0600A492 RID: 42130 RVA: 0x0042FB94 File Offset: 0x0042DD94
		private bool IsPageViewedSuppressed(string documentPath, short httpStatusCode = 0, string httpRequestType = null)
		{
			if (httpStatusCode >= 300 && httpStatusCode <= 599)
			{
				return true;
			}
			if (httpRequestType == null || !SPRequestModule.pageViewedAllowedRequestTypes.Contains(httpRequestType))
			{
				return true;
			}
			if (global::System.Web.HttpContext.Current != null && SPUtility.IsRequestToAuthPage(global::System.Web.HttpContext.Current))
			{
				return true;
			}
			bool flag = SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.DocId != Guid.Empty;
			string urlLeafExtension = SPUtility.GetUrlLeafExtension(documentPath);
			if (SPPageViewedAuditEntryTracker.GetPageViewedSupressionFlag() && (!flag || (!string.Equals(urlLeafExtension.ToLower(), "aspx", StringComparison.OrdinalIgnoreCase) && !documentPath.Equals(string.Empty))))
			{
				ULS.SendTraceTag(22344289U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "SPRequestModule::IsPageViewedSuppressed - PageViewed suppressed because of previous audit entries. extension: {0}; mainfilerequest: {1}", new object[] { urlLeafExtension, flag });
				if (flag && urlLeafExtension.Equals(string.Empty))
				{
					ULS.SendTraceTag(22616136U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPRequestModule::IsPageViewedSuppressed - documentPath: {0}", new object[] { SPUtility.FormatForPIIScrub(documentPath) });
				}
				return true;
			}
			string empty = string.Empty;
			string empty2 = string.Empty;
			if (SPRequestModule.TryGetLayoutPageFileName(documentPath, out empty, out empty2) && !SPRequestModule.pageViewedAllowedLayoutsExtension.Contains(empty2.ToLower()))
			{
				ULS.SendTraceTag(22344290U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPRequestModule::IsPageViewedSuppressed - PageViewed suppressed because of layouts file extension filtering. extension: {0}; mainfilerequest: {1}", new object[] { empty2, flag });
				return true;
			}
			if (!string.IsNullOrEmpty(documentPath))
			{
				foreach (string text in SPRequestModule.unifiedAuditPageViewedSuppression)
				{
					if (documentPath.StartsWith(text, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600A493 RID: 42131 RVA: 0x0042FD44 File Offset: 0x0042DF44
		private static bool TryGetLayoutPageFileName(string docPath, out string fileName, out string ext)
		{
			fileName = string.Empty;
			ext = string.Empty;
			bool flag;
			try
			{
				Match match = SPRequestModule.s_LayoutsPageRegex.Match(docPath);
				if (match == null || !match.Success || match.Groups.Count < 4)
				{
					flag = false;
				}
				else
				{
					fileName = match.Groups[2].Value;
					ext = match.Groups[3].Value;
					flag = true;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20812767U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPRequestModule::TryGetLayoutPageFileName: Exception occurred while fetching layouts page file name.Exception details: {0}", new object[] { ex.ToString() });
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600A494 RID: 42132 RVA: 0x0042FDF0 File Offset: 0x0042DFF0
		private static byte[] ComputeHashCodeForNonSecret(string input)
		{
			input = input.ToLowerInvariant();
			byte[] bytes = Encoding.UTF8.GetBytes(input);
			byte[] array = MD5.Create().ComputeHash(bytes);
			byte[] array2 = new byte[8];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = array[i];
			}
			return array2;
		}

		// Token: 0x0600A495 RID: 42133 RVA: 0x0042FE3C File Offset: 0x0042E03C
		private static Guid GetLayoutPageFileGuid(string fileName)
		{
			if (string.IsNullOrEmpty(fileName))
			{
				return Guid.Empty;
			}
			byte[] array = new byte[16];
			byte[] array2 = SPRequestModule.ComputeHashCodeForNonSecret(fileName);
			for (int i = 0; i < 8; i++)
			{
				array[i] = SPRequestModule.layoutsStrHashBytes[i];
				array[i + 8] = array2[i];
			}
			return new Guid(array);
		}

		// Token: 0x0600A496 RID: 42134 RVA: 0x0042FE8C File Offset: 0x0042E08C
		private void CreatePageViewedAuditEntry(SPWeb web, string serverUrl, string absolutePath, short httpStatusCode, string httpRequestType)
		{
			if (web == null || string.IsNullOrEmpty(serverUrl) || string.IsNullOrEmpty(absolutePath))
			{
				ULS.SendTraceTag(20059276U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPRequestModule::CreatePageViewedAuditEntry: Required parameters not set properly,exiting creating PageViewed SPUnifiedAuditEntry");
				return;
			}
			string text = web.GetWebRelativeUrlFromUrl(absolutePath, false, true).ToString();
			if (text == null)
			{
				ULS.SendTraceTag(20300495U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "SPRequestModule::CreatePageViewedAuditEntry: docPath is null., Exit creating PageViewed SPUnifiedAuditEntry");
				return;
			}
			bool flag = this.IsPageViewedSuppressed(text, httpStatusCode, httpRequestType);
			ULS.SendTraceTag(20059277U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPRequestModule::CreatePageViewedAuditEntry: Has PageViewed been suppressed for this request: {0}", new object[] { flag });
			if (!flag)
			{
				Guid guid = Guid.Empty;
				if (SPContext.Current != null && SPContext.Current.ContextPageInfo != null)
				{
					guid = SPContext.Current.ContextPageInfo.DocId;
				}
				bool flag2 = false;
				if (guid != Guid.Empty)
				{
					if (SPContext.Current != null && SPContext.Current.List != null)
					{
						Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PageViewed, SPContext.Current.List, null, false, serverUrl + absolutePath, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Page, guid, flag2);
						return;
					}
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PageViewed, web, null, false, serverUrl + absolutePath, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Page, guid, flag2);
					return;
				}
				else
				{
					string empty = string.Empty;
					string empty2 = string.Empty;
					if (SPRequestModule.TryGetLayoutPageFileName(text, out empty, out empty2))
					{
						guid = SPRequestModule.GetLayoutPageFileGuid(empty);
						flag2 = true;
					}
					Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.PageViewed, web, null, false, serverUrl + absolutePath, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Page, guid, flag2);
					if (guid == Guid.Empty)
					{
						ULS.SendTraceTag(20812768U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SPRequestModule::CreatePageViewedAuditEntry: PageViewed unique id not recorded for this request");
					}
				}
			}
		}

		// Token: 0x0600A497 RID: 42135 RVA: 0x00430010 File Offset: 0x0042E210
		private bool IsWellKnownHighFrequencyAspxPage(string pageName)
		{
			if (string.IsNullOrWhiteSpace(pageName))
			{
				return false;
			}
			if (SPRequestModule.highFrequencyWellKnownPages == null)
			{
				HashSet<string> hashSet = new HashSet<string>
				{
					"accessdenied.aspx", "addanapp.aspx", "advsetng.aspx", "allitems.aspx", "appwebproxy.aspx", "calendar.aspx", "changecontenttypeorder.aspx", "checkin.aspx", "default.aspx", "docidredir.aspx",
					"docsethomepage.aspx", "error.aspx", "filter.aspx", "formresource.aspx", "formserver.aspx", "guestaccess.aspx", "home.aspx", "iframe.aspx", "listedit.aspx", "listfeed.aspx",
					"listsyndication.aspx", "manageitemscheduling.aspx", "me.aspx", "metadatacolsettings.aspx", "onedriveappcachemanifest.aspx", "osssearchresults.aspx", "people.aspx", "person.aspx", "personimmersive.aspx", "post.aspx",
					"ratingssettings.aspx", "redirect.aspx", "redirectpage.aspx", "resource.aspx", "results.aspx", "settings.aspx", "sharepoint.aspx", "signout.aspx", "sites.aspx", "start.aspx",
					"touchapp.aspx", "user.aspx", "userdisp.aspx", "videoembedplayer.aspx", "viewedit.aspx", "viewlsts.aspx", "wpribbon.aspx"
				};
				lock (SPRequestModule.syncObject)
				{
					SPRequestModule.highFrequencyWellKnownPages = hashSet;
				}
			}
			return SPRequestModule.highFrequencyWellKnownPages.Contains(pageName.ToLowerInvariant());
		}

		// Token: 0x0600A498 RID: 42136 RVA: 0x004302B0 File Offset: 0x0042E4B0
		private void LogExtendedRequestUsage(global::System.Web.HttpContext context, SPRequestUsageEntry requestEntry)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.DisableLoggingExtendedRequestUsage))
			{
				return;
			}
			if (!SPContext.IsCurrentContextInitialized)
			{
				return;
			}
			try
			{
				InstrumentationManager.LogToStream(new ExtendedRequestUsageEvent(context)
				{
					RequestId = requestEntry.RequestId
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6174236U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "Error in SPRequestModule.LogExtendedRequestUsage(...) Error message: {0}", new object[] { ex });
			}
		}

		// Token: 0x0600A499 RID: 42137 RVA: 0x00430324 File Offset: 0x0042E524
		private SPRequestUsageMonitoredScope GetRequestScope(global::System.Web.HttpContext context, out global::System.Web.HttpRequest request)
		{
			request = ((context != null) ? context.Request : null);
			if (context == null || request == null)
			{
				return null;
			}
			SPMonitoredScope spmonitoredScope = SPMonitoredScope.Current;
			SPRequestUsageMonitoredScope sprequestUsageMonitoredScope = null;
			while (spmonitoredScope != null && (sprequestUsageMonitoredScope = spmonitoredScope as SPRequestUsageMonitoredScope) == null)
			{
				spmonitoredScope = spmonitoredScope.Parent;
			}
			return sprequestUsageMonitoredScope;
		}

		// Token: 0x0600A49A RID: 42138 RVA: 0x00430368 File Offset: 0x0042E568
		internal static string GetUsageIdCookie(global::System.Web.HttpContext context)
		{
			try
			{
				SPWebApplication spwebApplication = SPWebApplication.Lookup(SPAlternateUrl.ContextUri, true);
				if (spwebApplication != null && spwebApplication.AllowAnalyticsCookieForAnonymousUsers)
				{
					HttpCookie httpCookie = context.Request.Cookies.Get("SPUsageId");
					if (httpCookie == null)
					{
						httpCookie = new HttpCookie("SPUsageId");
						if (context.Request.IsSecureConnection)
						{
							httpCookie.Secure = true;
						}
						httpCookie.Value = Guid.NewGuid().ToString("D");
						httpCookie.Expires = DateTime.Now.AddDays(14.0);
						httpCookie.HttpOnly = true;
						SPUtility.MarkCookieAsShareable(httpCookie, true);
						context.Response.Cookies.Add(httpCookie);
					}
					return httpCookie.Value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2155416U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "{0}", new object[] { ex.Message });
			}
			return null;
		}

		// Token: 0x0600A49B RID: 42139 RVA: 0x00430470 File Offset: 0x0042E670
		private static void LogOverrideUsageData(global::System.Web.HttpContext context, SPRequestUsageEntry requestEntry)
		{
			if (context.Items.Contains("UsageEventUrl"))
			{
				string text = (string)context.Items["UsageEventUrl"];
				SPAnalyticsUsageEntry spanalyticsUsageEntry = new SPAnalyticsUsageEntry(1, text, requestEntry.SiteId, requestEntry.WebApplicationId, requestEntry.SiteSubscriptionId);
				if (context.Items.Contains("UsageEventSite"))
				{
					spanalyticsUsageEntry.SiteId = (Guid)context.Items["UsageEventSite"];
				}
				if (context.Items.Contains("UsageEventWeb"))
				{
					spanalyticsUsageEntry.ScopeId = (Guid)context.Items["UsageEventWeb"];
				}
				else
				{
					spanalyticsUsageEntry.ScopeId = requestEntry.WebId;
				}
				SPAnalyticsUsageEntry.LogAnalyticsEvent(spanalyticsUsageEntry);
			}
		}

		// Token: 0x0600A49C RID: 42140 RVA: 0x00430530 File Offset: 0x0042E730
		private static void HandleRedirectToIsolatedDomainForAppWebIfNeeded(global::System.Web.HttpContext context)
		{
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(20799682U), ULSCat.msoulscat_WSS_AspRuntime, "context", context);
			string filePath = context.Request.FilePath;
			if (!SPRequestModule.IsLayoutsAspxPageGetRequest(context, filePath))
			{
				return;
			}
			SPWeb contextWeb = SPRequestModule.GetContextWeb(context, false, false);
			SPUtility.RedirectToIsolatedDomainForAppWeb(context, contextWeb);
		}

		// Token: 0x0600A49D RID: 42141 RVA: 0x00430580 File Offset: 0x0042E780
		internal static void HandleMobilePageRequest(global::System.Web.HttpContext context)
		{
			string text = context.Request.FilePath;
			if (SPUtility.StsStartsWith(text, "/_layouts/") || SPUtility.StsStartsWith(text, "/_login/") || SPUtility.StsStartsWith(text, "/_forms/") || SPUtility.StsStartsWith(text, "/_trust/") || SPUtility.StsStartsWith(text, "/_vti_bin/") || SPUtility.StsStartsWith(text, "/_windows/"))
			{
				return;
			}
			bool flag = false;
			string text2 = string.Empty;
			string text3 = string.Empty;
			string text4 = Path.GetFileName(text);
			if (SPUtility.StsEndsWith(text4, ".asmx") || SPUtility.StsEndsWith(text4, ".svc") || SPUtility.StsEndsWith(text4, ".dll") || SPUtility.StsEndsWith(text4, ".ashx"))
			{
				return;
			}
			SPWeb spweb;
			if (!SPKillSwitch.IsActivated(SPRequestModule.MobilePageRequestServerRedirectKillSwitchId, "11/22/2016", "enable MobilePageRequestServerRedirect"))
			{
				spweb = SPRequestModule.GetContextWeb(context, SPRequestModule.PageServerRedirectFeatureEnabled, false);
				text = context.Request.FilePath;
				text4 = Path.GetFileName(text);
			}
			else
			{
				spweb = SPRequestModule.GetContextWeb(context, false, false);
			}
			if (string.IsNullOrEmpty(text4) || text4.IndexOf('.') == -1)
			{
				string text5 = "/";
				if (text.EndsWith(text5, StringComparison.Ordinal))
				{
					text = text.Remove(text.Length - 1);
				}
				if (!SPUtility.StsEndsWith(spweb.Url, text))
				{
					return;
				}
				text2 = SPMobileUtility.GetWelcomePageUrl(spweb);
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
				flag = true;
			}
			else
			{
				if (SPUtility.StsStartsWith(text, '/' + SPMobileUtility.GetAppRootDirName()))
				{
					return;
				}
				if (!SPUtility.EndsWithAspNetSuffix(text))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.BrowseDirectories))
					{
						SPFolder folder = spweb.GetFolder(SPResourcePath.FromDecodedUrl(text));
						if (folder.Exists)
						{
							return;
						}
					}
				}
			}
			if (!SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest())
			{
				try
				{
					if (flag)
					{
						string serverRelativeUrlFromUrl = spweb.GetServerRelativeUrlFromUrl(spweb.Url + '/' + text2, false, false);
						text3 = SPUtility.GetMobilePageUrl(context, spweb, serverRelativeUrlFromUrl);
					}
					else
					{
						text3 = SPUtility.GetMobilePageUrl(context, spweb, string.Empty);
					}
				}
				catch (FileNotFoundException)
				{
					SPMobileUtility.HandleException(context, SPResource.GetString("FileNotFound", new object[0]));
				}
				catch (SPException ex)
				{
					SPMobileUtility.HandleException(context, ex.Message);
				}
				if (string.IsNullOrEmpty(text3))
				{
					string text6 = "/" + SPUtility.ContextLayoutsFolder + "/AccessDenied.aspx";
					if (SPUtility.StsStartsWith(text, text6))
					{
						text3 = SPMobileUtility.GetAccessDeniedPageUrl(spweb);
					}
					else
					{
						text3 = SPRequestModule.GetMobileErrorPageUrl(text, spweb);
					}
				}
				if (SPContext.Current != null && SPContext.Current.ListItem != null && SPContext.Current.ListItem.ContentType != null && SPContext.Current.ListItem.ContentType.Id.IsChildOf(SitePagesFeatureReceiver.SitePageContentTypeId))
				{
					return;
				}
				bool flag2 = false;
				if (context.Items["NU_CheckMobileRedir"] == null && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext))
				{
					try
					{
						string webRelativeUrlFromUrl = spweb.GetWebRelativeUrlFromUrl(SPAlternateUrl.ContextUri.ToString(), false, false);
						if (!string.IsNullOrEmpty(webRelativeUrlFromUrl))
						{
							ItemUrlType itemUrlType = SPUtility.GetItemUrlType(webRelativeUrlFromUrl);
							flag2 = itemUrlType == ItemUrlType.Library || itemUrlType == ItemUrlType.List;
						}
					}
					catch (ArgumentException ex2)
					{
						ULS.SendTraceTag(18384028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRequestModule.HandleMobilePageRequest: SPListNext - Failed to process the current request URL. {0}", new object[] { ex2 });
					}
				}
				if (flag2)
				{
					HttpCookie httpCookie = context.Request.Cookies["splnu"];
					if (httpCookie == null || httpCookie.Value != "0")
					{
						SPLimitedWebPartManager limitedWebPartManager = spweb.GetLimitedWebPartManager(SPAlternateUrl.ContextUri.ToString(), PersonalizationScope.Shared);
						SPLimitedWebPartCollection splimitedWebPartCollection = ((limitedWebPartManager != null) ? limitedWebPartManager.WebParts : null);
						if (splimitedWebPartCollection != null && splimitedWebPartCollection.Count == 1)
						{
							XsltListViewWebPart xsltListViewWebPart = splimitedWebPartCollection[0] as XsltListViewWebPart;
							string text7;
							string text8;
							SPFile.ListPageRenderType listPageRenderType;
							if (xsltListViewWebPart != null && xsltListViewWebPart.ShouldRenderNewExperience(out text7, out text8, out listPageRenderType))
							{
								context.Items["NU_CheckMobileRedir"] = "1";
								ULS.SendTraceTag(18384029U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRequestModule.HandleMobilePageRequest: SPListNext - Skipping mobile redirect. XsltListViewWebPart might be supported for client rendering.");
								return;
							}
							ListFormWebPart listFormWebPart = splimitedWebPartCollection[0] as ListFormWebPart;
							if (listFormWebPart != null && listFormWebPart.ShouldRenderNewExperience(out text7, out text8, out listPageRenderType, true))
							{
								context.Items["NU_CheckMobileRedir"] = "1";
								ULS.SendTraceTag(19207568U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPRequestModule.HandleMobilePageRequest: SPListNextListForm - Skipping mobile redirect. ListFormViewWebPart might be supported for client rendering.");
								return;
							}
						}
					}
				}
				string fileExtension = SPMobileUtility.GetFileExtension(text3);
				if (SPUtility.StsCompareStrings(fileExtension, "aspx") || SPUtility.StsCompareStrings(fileExtension, "ashx"))
				{
					SPMobileUtility.Redirect(text3, SPRedirectFlags.DoNotEncodeUrl, context);
				}
				return;
			}
		}

		// Token: 0x0600A49E RID: 42142 RVA: 0x00430A20 File Offset: 0x0042EC20
		private static string GetMobileErrorPageUrl(string filePath, SPWeb web)
		{
			string text = string.Empty;
			foreach (string text2 in SPRequestModule.s_PathsToRewrite)
			{
				if (SPUtility.StsStartsWith(filePath, text2))
				{
					text = web.Url + filePath;
					break;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				text = web.Url + '/' + web.GetWebRelativeUrlFromUrl(filePath, false, false);
			}
			string pageUrl = SPMobileUtility.GetPageUrl(SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel), web);
			return SPMobileUtility.AppendSourceQueryString(pageUrl, web.GetServerRelativeUrlFromUrl(text));
		}

		// Token: 0x0600A49F RID: 42143 RVA: 0x00430AAC File Offset: 0x0042ECAC
		private static void HandleContentsRequest(global::System.Web.HttpContext context, SPWeb web)
		{
			PageView pageViewForContentsPage = SPRequestModule.GetPageViewForContentsPage(context);
			string contentsPageUrl = SPRequestModule.GetContentsPageUrl(context, web, false, pageViewForContentsPage);
			SPUtility.Redirect(contentsPageUrl, SPRedirectFlags.Static, context);
		}

		// Token: 0x0600A4A0 RID: 42144 RVA: 0x00430B64 File Offset: 0x0042ED64
		private static void HandleUserSettingsNotInitialized(global::System.Web.HttpContext context, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.Site == null || null == web.Site.WebApplication)
			{
				ULS.SendTraceTag(800409U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "There is no SPSite.");
				return;
			}
			SPUser user = web.CurrentUser;
			if (user == null)
			{
				ULS.SendTraceTag(800410U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Medium, "There is no current active user.");
				return;
			}
			int userId = user.ID;
			if (null == SPUserSettingsProviderManager.Local)
			{
				ULS.SendTraceTag(800411U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Unexpected, "SPUserSettingsProviderManager has not been provisioned.");
				throw new InvalidOperationException(SPResource.GetString(CultureInfo.InvariantCulture, "UserSettingsProviderManagerNotAvailable", new object[0]));
			}
			SPUserSettingsProvider userSettingsProvider = web.Site.WebApplication.UserSettingsProvider;
			if (userSettingsProvider == null)
			{
				ULS.SendTraceTag(800412U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "User Settings Provider '{0}' cannot be found.", new object[] { web.Site.WebApplication.UserSettingsProvider });
				return;
			}
			object providerContext = userSettingsProvider.GetProviderContext(user);
			if (userSettingsProvider.IsUserSettingsInitialized(providerContext, user))
			{
				SPRegionalSettings regionalSetting = userSettingsProvider.GetUserRegionalSettings(providerContext, user);
				bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
				try
				{
					SPSecurity.RunWithElevatedSiteAndWeb(web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						elevatedWeb.AllowUnsafeUpdates = true;
						SPUser userById = elevatedWeb.GetUserById(userId);
						if (regionalSetting != null && regionalSetting.IsUserRegionalSetting)
						{
							userById.RegionalSettings = regionalSetting;
						}
						else if (user.RegionalSettings != null)
						{
							userById.RegionalSettings.IsUserRegionalSetting = false;
							userById.RegionalSettings.IsDirty = true;
						}
						userById.IsUserSettingsSyncedWithProvider = true;
						userById.Update();
					});
				}
				finally
				{
					web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}

		// Token: 0x0600A4A1 RID: 42145 RVA: 0x00430D00 File Offset: 0x0042EF00
		private static void HandleMobileRedirect(global::System.Web.HttpContext context)
		{
			SPWeb contextWeb = SPRequestModule.GetContextWeb(context, false, false);
			SPMobileUtility.SetSPMobileCookieValue(context, "0", false);
			SPMobileUtility.Redirect(contextWeb.Url, SPRedirectFlags.DoNotEncodeUrl, context);
		}

		// Token: 0x0600A4A2 RID: 42146 RVA: 0x00430D34 File Offset: 0x0042EF34
		private bool IsWebPartOnExceptionStack(Exception e)
		{
			bool flag = false;
			StackTrace stackTrace = new StackTrace(e);
			for (int i = 0; i < stackTrace.FrameCount; i++)
			{
				StackFrame frame = stackTrace.GetFrame(i);
				Type declaringType = frame.GetMethod().DeclaringType;
				if (typeof(global::System.Web.UI.WebControls.WebParts.WebPart).IsAssignableFrom(declaringType))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600A4A3 RID: 42147 RVA: 0x00430D88 File Offset: 0x0042EF88
		private static PageView GetPageViewForContentsPage(global::System.Web.HttpContext context)
		{
			PageView pageView = PageView.Default;
			try
			{
				pageView = SPWeb.PageViewFromUri(context.Request.Url, context);
			}
			catch
			{
				if (pageView == PageView.Default)
				{
					pageView = PageView.Personal;
				}
			}
			return pageView;
		}

		// Token: 0x0600A4A4 RID: 42148 RVA: 0x00430DC8 File Offset: 0x0042EFC8
		private static string GetContentsPageUrl(global::System.Web.HttpContext context, SPWeb web, bool includeQueryString, PageView pageView)
		{
			if (!SPKillSwitch.IsActivated(SPRequestModule.DecodeContentPageUrlKillSwitchId, "01/26/2016", "use decoded spconttnt.aspx url"))
			{
				string text = context.Request.Url.ToString();
				if (!includeQueryString)
				{
					int num = text.IndexOf('?');
					if (num > 0)
					{
						text = text.Substring(0, num);
					}
				}
				return string.Concat(new string[]
				{
					web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/spcontnt.aspx"),
					"?",
					(PageView.Default == pageView) ? "" : ((pageView == PageView.Shared) ? "PageView=Shared" : "PageView=Personal"),
					"&url=",
					SPHttpUtility.UrlKeyValueEncode(text)
				});
			}
			return string.Concat(new string[]
			{
				web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(web) + "/spcontnt.aspx"),
				"?",
				(PageView.Default == pageView) ? "" : ((pageView == PageView.Shared) ? "PageView=Shared" : "PageView=Personal"),
				"&url=",
				context.Server.UrlEncode(context.Request.Url.AbsolutePath),
				context.Server.UrlEncode(includeQueryString ? context.Request.Url.Query : string.Empty)
			});
		}

		// Token: 0x0600A4A5 RID: 42149 RVA: 0x00430F0E File Offset: 0x0042F10E
		internal static void HandleAccessDenied(Exception ex)
		{
			if (ex is COMException && ((COMException)ex).ErrorCode == -2147024891)
			{
				SPUtility.HandleAccessDenied(ex);
			}
		}

		// Token: 0x0600A4A6 RID: 42150 RVA: 0x00430F30 File Offset: 0x0042F130
		internal static void DisposeResources(global::System.Web.HttpContext context)
		{
			SPRequestManager.ForceDisposal();
		}

		// Token: 0x0600A4A7 RID: 42151 RVA: 0x00430F38 File Offset: 0x0042F138
		private void FirstChanceExceptionHandler(object sender, FirstChanceExceptionEventArgs args)
		{
			Exception ex = ((args != null) ? args.Exception : null);
			if (ex != null && this._firstChanceExceptionSamplingCount++ % this.c_FirstChanceExceptionSamplingInterval == 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("Exception Message:");
				stringBuilder.Append(ex.Message);
				stringBuilder.Append("\nStack Trace:");
				stringBuilder.Append(ex.StackTrace);
				string text = stringBuilder.ToString();
				if (!SPRequestModule.s_FirstChanceExceptionCount.ContainsKey(text))
				{
					SPRequestModule.s_FirstChanceExceptionCount.TryAdd(text, 0);
				}
				ConcurrentDictionary<string, int> concurrentDictionary;
				string text2;
				(concurrentDictionary = SPRequestModule.s_FirstChanceExceptionCount)[text2 = text] = concurrentDictionary[text2] + 1;
			}
		}

		// Token: 0x0600A4A8 RID: 42152 RVA: 0x00430FE8 File Offset: 0x0042F1E8
		private void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs args)
		{
			Exception ex = ((args != null) ? (args.ExceptionObject as Exception) : null);
			if (ex != null)
			{
				if (ex is InvalidCastException)
				{
					string message = ex.Message;
					string stackTrace = ex.StackTrace;
					if (stackTrace != null && message != null && stackTrace.Contains("System.Web.PartitionManager.Dispose()"))
					{
						ULS.SendTraceTag(1953194354U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Monitorable, "An InvalidCastException has occurred which may cause the w3wp.exe process to terminate abruptly and drop requests. See Microsoft Knowledge Base Article 925381. {0} {1}.", new object[] { message, stackTrace });
						return;
					}
				}
				uint num = TaggingUtilities.ReserveTag(1630632298U);
				if (args.IsTerminating)
				{
					string @string = SPResource.GetString("UnhandledExceptionOccurred", new object[] { ex.Message });
					ULS.SendExceptionTag(num, ULSCat.msoulscat_WSS_Runtime, ex, "{0}", new object[] { @string });
					return;
				}
				ULS.SendTraceTag(num, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Monitorable, "(Non-Terminating UnhandledException) {0}", new object[] { ex });
			}
		}

		// Token: 0x0600A4A9 RID: 42153 RVA: 0x00431108 File Offset: 0x0042F308
		private void UnobservedTaskExceptionHandler(object sender, UnobservedTaskExceptionEventArgs eventArgs)
		{
			eventArgs.SetObserved();
			eventArgs.Exception.Handle(delegate(Exception ex)
			{
				ULS.SendTraceTag(16819809U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.Monitorable, "UnobservedTaskException: {0}", new object[] { ex });
				return true;
			});
		}

		// Token: 0x0600A4AA RID: 42154 RVA: 0x00431138 File Offset: 0x0042F338
		private static bool IsLoggingRequest(global::System.Web.HttpContext context)
		{
			if (context.Response == null)
			{
				return true;
			}
			foreach (int num in SPRequestModule.s_FilteredStatusCodes)
			{
				if (context.Response.StatusCode == num)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600A4AB RID: 42155 RVA: 0x0043117C File Offset: 0x0042F37C
		private static bool IsIgnoreThrottling(string uri)
		{
			bool flag = false;
			if (string.IsNullOrEmpty(uri))
			{
				return flag;
			}
			foreach (string text in SPRequestModule.s_FilesIgnoreInThrottling)
			{
				if (uri.EndsWith(text, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600A4AC RID: 42156 RVA: 0x004311BC File Offset: 0x0042F3BC
		private static void SetupAdditionalHelpLink(global::System.Web.HttpContext httpContext, string helpMessageId, string helpKey)
		{
			IDictionary items = httpContext.Items;
			items["ErrorHelpLinkText"] = SPResource.GetString(helpMessageId, new object[0]);
			items["ErrorHelpKey"] = helpKey;
		}

		// Token: 0x0600A4AD RID: 42157 RVA: 0x004311F4 File Offset: 0x0042F3F4
		private static void SetupNotificationWorkItem(global::System.Web.HttpContext httpContext)
		{
			if (httpContext == null)
			{
				return;
			}
			httpContext.Items["Title"] = SPResource.GetString("SPOverQuotaErrorPageTitle", new object[0]);
			SPWeb spweb = null;
			try
			{
				SPContext context = SPContext.GetContext(httpContext);
				if (context != null)
				{
					spweb = context.Web;
				}
			}
			catch
			{
			}
			SPUtility.SetupOverQuotaWorkItem(spweb);
			ULS.SendTraceTag(5637527U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SpRequestModule created over quota work item for web {0}", new object[] { spweb.ID });
		}

		// Token: 0x04005E6E RID: 24174
		private const string _pageHashCodeFieldName = "MSO_PageHashCode";

		// Token: 0x04005E6F RID: 24175
		private const string REMOTE_ADDR = "REMOTE_ADDR";

		// Token: 0x04005E70 RID: 24176
		private const string X_FORWARDED_FOR = "X-FORWARDED-FOR";

		// Token: 0x04005E71 RID: 24177
		private const string X_FD_CLIENTIP = "X-FD-CLIENTIP";

		// Token: 0x04005E72 RID: 24178
		private const string X_RequestStats = "X-RequestStats";

		// Token: 0x04005E73 RID: 24179
		private const string EnabledExceptionFlagFileName = "EnabledRecordingExceptions.ini";

		// Token: 0x04005E74 RID: 24180
		private const string TooManyExceptionsThresholdStr = "TooManyExceptionsThreshold";

		// Token: 0x04005E75 RID: 24181
		private const string FirstChanceExceptionSamplingIntervalStr = "FirstChanceExceptionSamplingInterval";

		// Token: 0x04005E76 RID: 24182
		private const string s_IdentifierForUploadAndDownloadProbes = "4f6753b7-d163-45a2-8efa-05ccbc5b2f43";

		// Token: 0x04005E77 RID: 24183
		private const string DISABLESETTINGBROWSERCACHEHEADERS = "DisableSettingBrowserCacheHeaders";

		// Token: 0x04005E78 RID: 24184
		private const string CACHEHEADERSSET = "CacheHeadersSet";

		// Token: 0x04005E79 RID: 24185
		private const string XMoveStateKey = "X-MoveState";

		// Token: 0x04005E7A RID: 24186
		internal const string RequestHeadersAdded = "SPRequestHeadersAdded";

		// Token: 0x04005E7B RID: 24187
		private const string cookieTrue = "1";

		// Token: 0x04005E7C RID: 24188
		private const string signoutPath = "SignOut.aspx";

		// Token: 0x04005E7D RID: 24189
		private const string startPath = "start.aspx";

		// Token: 0x04005E7E RID: 24190
		private const string cobaltSvcPath = "/_vti_bin/cobalt.ashx";

		// Token: 0x04005E7F RID: 24191
		private const string cellStorageSvcPath = "/_vti_bin/cellstorage.svc";

		// Token: 0x04005E80 RID: 24192
		private const string cellStorageHttpsSvcPath = "/_vti_bin/cellstorage.https.svc";

		// Token: 0x04005E81 RID: 24193
		private const string bdcResolverPickerSvcPath = "/_vti_bin/BDCResolverPickerService.svc";

		// Token: 0x04005E82 RID: 24194
		private const string clientSvcPath = "/_vti_bin/client.svc";

		// Token: 0x04005E83 RID: 24195
		private const int ThrottleBackOffRangeStart = 120;

		// Token: 0x04005E84 RID: 24196
		private const int ThrottleBackOffRangeEnd = 240;

		// Token: 0x04005E85 RID: 24197
		private const string s_serviceFactoryPattern = "<%\\s*@\\s*ServiceHost\\s+[^%\\>]*Factory\\s*=\\s*\"(?<factorytype>[^%\\>\"]+)\"[^%\\>]*%>";

		// Token: 0x04005E86 RID: 24198
		private static volatile bool s_virtualServerDataInitialized;

		// Token: 0x04005E87 RID: 24199
		private static bool s_virtualPathProviderInitialized;

		// Token: 0x04005E88 RID: 24200
		private static bool s_UnhandledExceptionHandlerInitialized;

		// Token: 0x04005E89 RID: 24201
		private static bool s_UnobservedTaskExceptionInitialized;

		// Token: 0x04005E8A RID: 24202
		private static object s_virtualServerDataInitializedSyncObject = new object();

		// Token: 0x04005E8B RID: 24203
		private static Dictionary<string, SPRequestModule.ExclusionAttributes> s_excludedFileList;

		// Token: 0x04005E8C RID: 24204
		private static bool s_isAdminWebApp;

		// Token: 0x04005E8D RID: 24205
		private static string s_LoginUrl;

		// Token: 0x04005E8E RID: 24206
		private static readonly string _layoutsMobileDirectoryRegexPattern = "\\/" + SPUtility.GetLayoutsFolder(0) + "\\/(\\d+\\/)*mobile\\/";

		// Token: 0x04005E8F RID: 24207
		private static readonly Regex _layoutsMobileDirectoryRegex = new Regex(SPRequestModule._layoutsMobileDirectoryRegexPattern, RegexOptions.IgnoreCase);

		// Token: 0x04005E90 RID: 24208
		private static string s_KeepSessionAuthenticatedCookieValue = "";

		// Token: 0x04005E91 RID: 24209
		private static Dictionary<string, bool> s_validEndpointsForApps;

		// Token: 0x04005E92 RID: 24210
		private static string s_SkipAuthKey = "SkipAuth";

		// Token: 0x04005E93 RID: 24211
		private static readonly string s_IsLayoutsVersionRedirectKey = "IsLayoutsVersionRedirect";

		// Token: 0x04005E94 RID: 24212
		internal static string IgnoreUserSettingsOutOfSync = "WSS_IgnoreUserSettingsOutOfSync";

		// Token: 0x04005E95 RID: 24213
		internal static string AllowFramingFlag = "AllowFraming";

		// Token: 0x04005E96 RID: 24214
		internal static string RequestIsThrottledFlag = "RequestIsThrottled";

		// Token: 0x04005E97 RID: 24215
		private static SPPerformanceInspector _PerformanceInspector;

		// Token: 0x04005E98 RID: 24216
		private static Guid _RequestManagementSettingsId;

		// Token: 0x04005E99 RID: 24217
		private static Guid _WebApplicationId;

		// Token: 0x04005E9A RID: 24218
		private static SPLongTickTimer s_ualTimeout = new SPLongTickTimer(new TimeSpan(0, 5, 0).Ticks);

		// Token: 0x04005E9B RID: 24219
		private static SPAgeOutCache<string, SPOneTimeUserLogger> s_ualLoggedUsers = new SPAgeOutCache<string, SPOneTimeUserLogger>(new Func<string, SPOneTimeUserLogger>(SPOneTimeUserLogger.Factory), SPRequestModule.s_ualTimeout, StringComparer.OrdinalIgnoreCase);

		// Token: 0x04005E9C RID: 24220
		private static bool s_isUalStarted = false;

		// Token: 0x04005E9D RID: 24221
		private static object s_ualStartLock = new object();

		// Token: 0x04005E9E RID: 24222
		private static bool s_isUalEnabled = true;

		// Token: 0x04005E9F RID: 24223
		private static SPHeaderManager s_headerManager = new SPHeaderManager();

		// Token: 0x04005EA0 RID: 24224
		private static string[] s_AnonymousLayoutsDirectories;

		// Token: 0x04005EA1 RID: 24225
		private static string[] s_AnonymousVtiBinDirectories;

		// Token: 0x04005EA2 RID: 24226
		private bool _moduleIntanceInitialized;

		// Token: 0x04005EA3 RID: 24227
		private LayoutsApplication _layoutsApp;

		// Token: 0x04005EA4 RID: 24228
		private SoapApplication _soapApp;

		// Token: 0x04005EA5 RID: 24229
		private AdminApplication _adminApp;

		// Token: 0x04005EA6 RID: 24230
		private SPRequestModule.PathIndex RequestPathIndex;

		// Token: 0x04005EA7 RID: 24231
		private SPRequestModuleData _SPRequestModuleData;

		// Token: 0x04005EA8 RID: 24232
		private bool _exclusion;

		// Token: 0x04005EA9 RID: 24233
		private string _newPath;

		// Token: 0x04005EAA RID: 24234
		private string _originalPath;

		// Token: 0x04005EAB RID: 24235
		private bool _originalPathRestored;

		// Token: 0x04005EAC RID: 24236
		private bool _isMobileRequest;

		// Token: 0x04005EAD RID: 24237
		private bool _isAnonymousStaticRequest;

		// Token: 0x04005EAE RID: 24238
		private bool _isRequestManagementRequest;

		// Token: 0x04005EAF RID: 24239
		private bool _isPingRequest;

		// Token: 0x04005EB0 RID: 24240
		private IDisposable _aggregateResourceTally;

		// Token: 0x04005EB1 RID: 24241
		private static readonly Guid CobaltAshxHandlerKillSwitchId = new Guid("8ADB0530-205B-4FEF-A446-BF3C5BA31CAA");

		// Token: 0x04005EB2 RID: 24242
		private static readonly Guid SPPageServerRedirectKillSwitchId = new Guid("90329B12-2C48-4DBE-A1B9-08BC2BBA2C26");

		// Token: 0x04005EB3 RID: 24243
		private static readonly Guid MobilePageRequestServerRedirectKillSwitchId = new Guid("5C0501F2-680A-4C13-BD61-CDF659E56586");

		// Token: 0x04005EB4 RID: 24244
		internal static readonly Guid AnonymousRequestCountThrottlingHandlerKillSwitchId = new Guid("D9F3B1CA-41D8-4460-8367-0EB3552BB436");

		// Token: 0x04005EB5 RID: 24245
		internal static readonly Guid AnonymousEgressSigninPageIgnoreThrottlingKillSwitchId = new Guid("6771C168-E6C7-4D04-AD8F-0BCC44D53685");

		// Token: 0x04005EB6 RID: 24246
		internal static readonly Guid AnonymousEgressRefactorSignInPageKillSwitchId = new Guid("282CD86B-402A-4791-8158-EBF8ACA5745B");

		// Token: 0x04005EB7 RID: 24247
		private static readonly Guid DecodeContentPageUrlKillSwitchId = new Guid("8ADB0530-205B-4FEF-A446-BF3C5BA31CAA");

		// Token: 0x04005EB8 RID: 24248
		private static readonly Guid RedirectUnsuccessFallBackKillSwitchId = new Guid("C1839198-DED5-48AA-AA67-423EDFC4EC1A");

		// Token: 0x04005EB9 RID: 24249
		internal static readonly Guid EncodeServerRedirectUrl = new Guid("EECF6504-C144-49F4-8F30-A7D6B5B6798B");

		// Token: 0x04005EBA RID: 24250
		private static readonly Guid RedirectUrlLoggingKillSwitchId = new Guid("6C40D740-3152-49B3-9A22-55F04CA190F4");

		// Token: 0x04005EBB RID: 24251
		internal static readonly Guid InternalWorkloadAppTitleKillSwitchId = new Guid("A615BDCB-BF9A-405C-AB40-105DA72F8EC5");

		// Token: 0x04005EBC RID: 24252
		private static readonly Guid SharesRedirectKillSwitchId = new Guid("4D7298EE-2CA9-429E-9849-8B909C67B7D7");

		// Token: 0x04005EBD RID: 24253
		private static readonly Guid ContentBasedUrlsHandlerKillSwitchId = new Guid("A15DA2FA-7A02-45C3-AB6A-5909FA99B7D7");

		// Token: 0x04005EBE RID: 24254
		internal static readonly Guid ConnHealthBasedConnectionClosureKillSwitchId = new Guid("5562AC73-065B-496F-A377-9FF5609CBCD2");

		// Token: 0x04005EBF RID: 24255
		internal static readonly Guid RequestUsageSyntheticKillSwitchId = new Guid("15EC4A2C-217D-40D9-AF98-C8639DA1100F");

		// Token: 0x04005EC0 RID: 24256
		private static readonly Guid SharesRedirectHandleCORSKillSwitchId = new Guid("7AFF2CBE-DB11-45C0-BE92-D329EDB268B7");

		// Token: 0x04005EC1 RID: 24257
		private static readonly Guid killSwitchInteropForNativeActivityPipeline = new Guid("473DBF27-6ACE-40BE-AB7E-2A1D6991A1AF");

		// Token: 0x04005EC2 RID: 24258
		private static readonly Guid PrefetchRequestKillSwitchId = new Guid("09734182-3B31-48CB-BACD-37453AAE8F78");

		// Token: 0x04005EC3 RID: 24259
		private static readonly Guid Redirect308ForXGeoRedirectSiteKillSwitchId = new Guid("1E14B609-D7C4-485F-B017-6A62E7581D9A");

		// Token: 0x04005EC4 RID: 24260
		private static readonly Guid PrefetchRequestQueryStringValidationKillSwitchId = new Guid("3F266C77-88A5-44F0-9D31-0EC376D0893B");

		// Token: 0x04005EC5 RID: 24261
		private static readonly Guid XGeoDoNotRedirectForVroomKillSwitchId = new Guid("3CC4E5C8-41FF-483F-8F82-DDF946C7A2F3");

		// Token: 0x04005EC6 RID: 24262
		private static readonly Guid CompleteRequestAccessDeniedNonBrowsersKillSwitchId = new Guid("f44b45be-e866-4101-a30c-f8b9b917fa83");

		// Token: 0x04005EC7 RID: 24263
		private static readonly Guid EfficientThrottlingKillSwitchId = new Guid("86795851-1480-432d-8ca5-3002c934123e");

		// Token: 0x04005EC8 RID: 24264
		private static readonly Guid ModuleTracerKillSwitch = new Guid("C6625D4C-E994-437F-AF13-310BF13B6C52");

		// Token: 0x04005EC9 RID: 24265
		private static readonly Guid EfficientThrottlingKillSwitchId2 = new Guid("6538d5e6-ebdb-4657-9e3d-605e6eed1e6c");

		// Token: 0x04005ECA RID: 24266
		private static readonly Guid RemoveQueryStringForTeamsLogonKillSwitch = new Guid("A5F34A27-F1C6-4A35-90CC-54EF2168AEB6");

		// Token: 0x04005ECB RID: 24267
		private static readonly Guid BypassPolicyEnforcementForOptionsCallsKillSwitchId = new Guid("AC0B829E-3C44-4372-ACC3-6B09F6140CA6");

		// Token: 0x04005ECC RID: 24268
		private static readonly Guid TraceWWWAuthenticateHeaderValue = new Guid("D5110378-635E-43D2-B60C-1015B46E6B98");

		// Token: 0x04005ECD RID: 24269
		private static readonly Guid KillSwitchAbsBlobCacheWarmUp = new Guid("A5ED2DB7-D58C-4796-9DE0-A97EBF81FFC8");

		// Token: 0x04005ECE RID: 24270
		private static HashSet<string> highFrequencyWellKnownPages = null;

		// Token: 0x04005ECF RID: 24271
		private static object syncObject = new object();

		// Token: 0x04005ED0 RID: 24272
		private static string[] s_AllowCssDownloadWithNonEmptyPathInfo = new string[] { "/_vti_bin/publiccdn.ashx" };

		// Token: 0x04005ED1 RID: 24273
		private static ConcurrentDictionary<string, int> s_FirstChanceExceptionCount = new ConcurrentDictionary<string, int>();

		// Token: 0x04005ED2 RID: 24274
		private int _firstChanceExceptionSamplingCount;

		// Token: 0x04005ED3 RID: 24275
		private int c_TooManyExceptionsThreshold = 1000;

		// Token: 0x04005ED4 RID: 24276
		private int c_FirstChanceExceptionSamplingInterval = 10;

		// Token: 0x04005ED5 RID: 24277
		private static string[] s_PathsToRewrite = new string[]
		{
			"/_vti_bin/", "/aspnet_client/", "/_layouts/15/metadata/json/1/rootcertificate", "/_layouts/15/metadata/json/1", "/_layouts/", "/_wpresources/", "/wpresources/", "/_vti_adm/", "/_admin/", "/_vti_test/",
			"/_api/"
		};

		// Token: 0x04005ED6 RID: 24278
		private static string[] s_StaticExtensions = new string[] { ".htm", ".htc", ".xml", ".cab", ".xap", ".svg", ".xsl", ".js" };

		// Token: 0x04005ED7 RID: 24279
		private static int[] s_FilteredStatusCodes = new int[] { 401 };

		// Token: 0x04005ED8 RID: 24280
		private static string[] s_FilesIgnoreInThrottling = new string[] { "erroricon.png" };

		// Token: 0x04005ED9 RID: 24281
		internal static string[] s_shareByLinkLayoutsPages = new string[]
		{
			"/_layouts/guestaccess.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "guestaccess.aspx",
			"/_layouts/download.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "download.aspx",
			"/_layouts/WopiFrame.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "WopiFrame.aspx"
		};

		// Token: 0x04005EDA RID: 24282
		internal static string[] s_AnonymousLayoutsDynamicPages = new string[]
		{
			"/_layouts/jsonmetadata.ashx",
			SPUtility.LAYOUTS_LATESTVERSION + "jsonmetadata.ashx",
			SPUtility.LAYOUTS_LATESTVERSION + "defaultcss.ashx",
			"/_layouts/WopiFrame.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "WopiFrame.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "appwebproxy.aspx",
			SPUtility.LAYOUTS_LATESTVERSION + "preauth.aspx"
		};

		// Token: 0x04005EDB RID: 24283
		internal static string[] s_vtiBinAnonymousPages = new string[] { "/_vti_bin/wopi.ashx/", "/_vti_bin/ExcelRest.aspx/", "/_vti_bin/ExcelRest.ashx/" };

		// Token: 0x04005EDC RID: 24284
		internal static string[] unifiedAuditPageViewedSuppression = new string[]
		{
			SPUtility.LAYOUTS_LATESTVERSION.TrimStart(new char[] { '/' }) + "wopihiddenframe.aspx",
			SPUtility.LAYOUTS_LATESTVERSION.TrimStart(new char[] { '/' }) + "blank.htm",
			SPUtility.LAYOUTS_LATESTVERSION.TrimStart(new char[] { '/' }) + "online/Services/",
			SPUtility.LAYOUTS_LATESTVERSION.TrimStart(new char[] { '/' }) + "userphoto.aspx",
			"_api/",
			"_vti_bin/",
			"_vti_adm/",
			"_vti_pvt/",
			"_vti_history/",
			"_vti_inf.html"
		};

		// Token: 0x04005EDD RID: 24285
		private static Regex s_LayoutsAspxPageRegex = new Regex("/_layouts/(\\d{2}/)?(.+\\.aspx$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04005EDE RID: 24286
		private static readonly Guid EvaluateCorsInRequestModuleKillSwitch = Guid.Parse("79f1f75b-6b77-48f8-b633-3acde7ced8ae");

		// Token: 0x04005EDF RID: 24287
		private static readonly Guid ClearWwwAuthenticateHeaderNtlmAtBeginRequest = new Guid("517d31f3-b0b5-4d8b-87ea-9b385766b8d9");

		// Token: 0x04005EE0 RID: 24288
		private string signoutPathRoot = "/_layouts/SignOut.aspx";

		// Token: 0x04005EE1 RID: 24289
		private string signoutPathPrevious = "/" + SPUtility.GetLayoutsFolder(14) + "/SignOut.aspx";

		// Token: 0x04005EE2 RID: 24290
		private string signoutPathCurrent = "/" + SPUtility.GetLayoutsFolder(15) + "/SignOut.aspx";

		// Token: 0x04005EE3 RID: 24291
		private string startPathRoot = "/_layouts/start.aspx";

		// Token: 0x04005EE4 RID: 24292
		private string startPathPrevious = "/" + SPUtility.GetLayoutsFolder(14) + "/start.aspx";

		// Token: 0x04005EE5 RID: 24293
		private string startPathCurrent = "/" + SPUtility.GetLayoutsFolder(15) + "/start.aspx";

		// Token: 0x04005EE6 RID: 24294
		[ThreadStatic]
		private static Random randomNumberGenerator;

		// Token: 0x04005EE7 RID: 24295
		private static SPVolatileCache<string, bool> s_rewritePathInfoUsingAuthSchemeCache = new SPVolatileCache<string, bool>();

		// Token: 0x04005EE8 RID: 24296
		private static int s_requestCount = 0;

		// Token: 0x04005EE9 RID: 24297
		private static Regex s_SyntheticRequestWacClientRegex = new Regex("(?<Grp1>Wac\\w{6,30}Boot)(?=\\s?\\-\\s?[0-9A-Fa-f]{8}[-])", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

		// Token: 0x04005EEA RID: 24298
		private static HashSet<string> pageViewedAllowedRequestTypes = new HashSet<string> { "GET", "PUT", "POST" };

		// Token: 0x04005EEB RID: 24299
		private static HashSet<string> pageViewedAllowedLayoutsExtension = new HashSet<string> { "html", "htm", "aspx" };

		// Token: 0x04005EEC RID: 24300
		private static Regex s_LayoutsPageRegex = new Regex("_layouts/(\\d{2}/)?(.+\\.(\\w+)$)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x04005EED RID: 24301
		private static byte[] layoutsStrHashBytes = SPRequestModule.ComputeHashCodeForNonSecret("_layouts");

		// Token: 0x02000FD4 RID: 4052
		private enum ClientSvcCallType
		{
			// Token: 0x04005F05 RID: 24325
			None,
			// Token: 0x04005F06 RID: 24326
			CSOM,
			// Token: 0x04005F07 RID: 24327
			REST
		}

		// Token: 0x02000FD5 RID: 4053
		private enum PathIndex
		{
			// Token: 0x04005F09 RID: 24329
			Other,
			// Token: 0x04005F0A RID: 24330
			_vti_bin,
			// Token: 0x04005F0B RID: 24331
			aspnet_client,
			// Token: 0x04005F0C RID: 24332
			_root_metadata_v1_json,
			// Token: 0x04005F0D RID: 24333
			_metadata_v1_json,
			// Token: 0x04005F0E RID: 24334
			_layouts,
			// Token: 0x04005F0F RID: 24335
			_wpresources,
			// Token: 0x04005F10 RID: 24336
			wpresources,
			// Token: 0x04005F11 RID: 24337
			_vti_adm,
			// Token: 0x04005F12 RID: 24338
			_admin,
			// Token: 0x04005F13 RID: 24339
			_vti_test,
			// Token: 0x04005F14 RID: 24340
			_api
		}

		// Token: 0x02000FD6 RID: 4054
		private enum DatabaseASPX
		{
			// Token: 0x04005F16 RID: 24342
			Aspx,
			// Token: 0x04005F17 RID: 24343
			Folder,
			// Token: 0x04005F18 RID: 24344
			AspxOrFolder
		}

		// Token: 0x02000FD7 RID: 4055
		[Flags]
		internal enum ExclusionAttributes
		{
			// Token: 0x04005F1A RID: 24346
			VirtualDirectory = 1,
			// Token: 0x04005F1B RID: 24347
			Folder = 2,
			// Token: 0x04005F1C RID: 24348
			File = 4
		}
	}
}
