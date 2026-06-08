using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020011E9 RID: 4585
	internal static class ResourceProviderSyncUtility
	{
		// Token: 0x0600B6DE RID: 46814 RVA: 0x00495AFA File Offset: 0x00493CFA
		public static void SyncAppInfo(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId)
		{
			ResourceProviderSyncUtility.CallAppEndpoint(externalSyncResult, list, appId, 1, ResourceProviderSyncUtility.GetInfoMethod.GET);
		}

		// Token: 0x0600B6DF RID: 46815 RVA: 0x00495B06 File Offset: 0x00493D06
		public static void DeleteApp(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId)
		{
			ResourceProviderSyncUtility.CallAppEndpoint(externalSyncResult, list, appId, 7, ResourceProviderSyncUtility.GetInfoMethod.DELETE);
		}

		// Token: 0x0600B6E0 RID: 46816 RVA: 0x00495B14 File Offset: 0x00493D14
		private static void CallAppEndpoint(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId, int endPoint, ResourceProviderSyncUtility.GetInfoMethod method)
		{
			ULS.SendTraceTag(19531420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppInfo: start");
			SyncResult syncResult = new SyncResult();
			string text = ResourceProviderSyncUtility.GetEndpoint(endPoint);
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { appId.ToString("D").ToUpperInvariant() });
			ResourceProviderSyncUtility.GetInfo(syncResult, list, text, method, "", null, "");
			ResourceProviderSyncUtility.ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(19531421U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppInfo: end");
		}

		// Token: 0x0600B6E1 RID: 46817 RVA: 0x00495BA0 File Offset: 0x00493DA0
		public static void SyncAppsInfo(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list)
		{
			ULS.SendTraceTag(19531422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppsInfo: start");
			SyncResult syncResult = new SyncResult();
			string text = ResourceProviderSyncUtility.GetEndpoint(0);
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { list.ID.ToString("D").ToUpperInvariant() });
			ResourceProviderSyncUtility.GetInfo(syncResult, list, text, ResourceProviderSyncUtility.GetInfoMethod.GET, "", null, "");
			ResourceProviderSyncUtility.ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(19531423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppsInfo: end");
		}

		// Token: 0x0600B6E2 RID: 46818 RVA: 0x00495C30 File Offset: 0x00493E30
		public static void ValidateAppName(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, string appName)
		{
			ULS.SendTraceTag(22873624U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ValidateAppName: start");
			SyncResult syncResult = new SyncResult();
			NameValueCollection nameValueCollection = new NameValueCollection();
			nameValueCollection["Content-Type"] = "application/json; charset=utf-8";
			string text = "{\"displayName\":\"" + appName + "\"}";
			string text2 = ResourceProviderSyncUtility.GetEndpoint(6);
			text2 = string.Format(CultureInfo.InvariantCulture, text2, new object[] { appName });
			ResourceProviderSyncUtility.GetInfo(syncResult, list, text2, ResourceProviderSyncUtility.GetInfoMethod.POST, string.Empty, nameValueCollection, text);
			ResourceProviderSyncUtility.ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(22873625U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ValidateAppName: end");
		}

		// Token: 0x0600B6E3 RID: 46819 RVA: 0x00495CD0 File Offset: 0x00493ED0
		public static void SyncFlowInstanceCallbackUrl(SPFlowSynchronizationResult externalSyncResult, SPList list, string flowId)
		{
			ULS.SendTraceTag(20490313U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstanceCallbackUrl: start");
			SyncResult syncResult = new SyncResult();
			string text = ResourceProviderSyncUtility.GetEndpoint(5);
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { flowId });
			ResourceProviderSyncUtility.SyncFlowInfo(syncResult, list, text, ResourceProviderSyncUtility.GetInfoMethod.POST);
			ResourceProviderSyncUtility.ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(20490314U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstanceCallbackUrl: end");
		}

		// Token: 0x0600B6E4 RID: 46820 RVA: 0x00495D40 File Offset: 0x00493F40
		public static void SyncFlowInstance(SPFlowSynchronizationResult externalSyncResult, SPList list, Guid flowID)
		{
			ULS.SendTraceTag(25448454U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstance: start");
			SyncResult syncResult = new SyncResult();
			string text = ResourceProviderSyncUtility.GetEndpoint(9);
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { flowID.ToString("D").ToUpperInvariant() });
			ResourceProviderSyncUtility.SyncFlowInfo(syncResult, list, text, ResourceProviderSyncUtility.GetInfoMethod.GET);
			ResourceProviderSyncUtility.ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(25448455U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstance: end");
		}

		// Token: 0x0600B6E5 RID: 46821 RVA: 0x00495DC0 File Offset: 0x00493FC0
		public static void SyncFlowInstancesInfo(SPFlowSynchronizationResult externalSyncResult, SPList list)
		{
			ULS.SendTraceTag(19531424U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstancesInfo: start");
			SyncResult syncResult = new SyncResult();
			string text;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				text = ResourceProviderSyncUtility.GetEndpoint(8);
			}
			else
			{
				text = ResourceProviderSyncUtility.GetEndpoint(3);
				text = string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					HttpUtility.UrlEncode(list.ParentWeb.Url.ToString()),
					list.ID.ToString("D").ToUpperInvariant()
				});
				if (!SPKillSwitch.IsActivated(ResourceProviderSyncUtility.IncludeDelegatedFlowsKillSwitchId, "08/08/2017", "IncludeDelegatedAuthFlowsKillSwitch"))
				{
					text += "&include=DelegationSource('SharePoint')";
				}
			}
			ResourceProviderSyncUtility.SyncFlowInfo(syncResult, list, text, ResourceProviderSyncUtility.GetInfoMethod.GET);
			ResourceProviderSyncUtility.ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(19531425U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstancesInfo: end");
		}

		// Token: 0x0600B6E6 RID: 46822 RVA: 0x00495EBC File Offset: 0x004940BC
		public static void SyncFlowTemplatesInfo(SPFlowSynchronizationResult externalSyncResult, SPList list, string categoryValue = null)
		{
			ULS.SendTraceTag(19531426U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: start");
			SyncResult syncResult = new SyncResult();
			string text = ResourceProviderSyncUtility.GetEndpoint(4);
			bool flag = SPKillSwitch.IsActivated(ResourceProviderSyncUtility.TemplateCategoryKillSwitchId, "12/11/2017", "TemplateCategoryKillSwitch");
			string text2;
			if (!flag)
			{
				if (!string.IsNullOrEmpty(categoryValue))
				{
					Regex regex = new Regex("^[a-zA-Z0-9_]*$");
					Match match = regex.Match(categoryValue);
					text2 = SPHttpUtility.UrlKeyValueEncode(categoryValue);
					if (!match.Success)
					{
						ULS.SendTraceTag(33935651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: Bad Request. Invalid syntax provided for category: " + text2);
						externalSyncResult.SynchronizationData = null;
						externalSyncResult.SynchronizationStatus = SPFlowSynchronizationStatus.BadRequest;
						return;
					}
				}
				else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					text2 = "odbintegration";
				}
				else if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOFlowIntegration))
				{
					text2 = "spointegration";
				}
				else
				{
					text2 = ((list.BaseType == SPBaseType.DocumentLibrary) ? "spolibraries" : "spolists");
				}
			}
			else if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				text2 = "odbintegration";
			}
			else if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOFlowIntegration))
			{
				text2 = "spointegration";
			}
			else
			{
				text2 = ((list.BaseType == SPBaseType.DocumentLibrary) ? "spolibraries" : "spolists");
			}
			if (!flag)
			{
				ULS.SendTraceTag(33935680U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: Category: " + text2);
			}
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { text2 });
			ResourceProviderSyncUtility.SyncFlowInfo(syncResult, list, text, ResourceProviderSyncUtility.GetInfoMethod.GET);
			ResourceProviderSyncUtility.ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
			ULS.SendTraceTag(19531427U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: end");
		}

		// Token: 0x0600B6E7 RID: 46823 RVA: 0x0049609C File Offset: 0x0049429C
		private static ICredentials GetESTSCredentials(SPSite site)
		{
			ULS.SendTraceTag(25448456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetESTSCredentials: start");
			ICredentials credentials = null;
			ULS.SendTraceTag(25448467U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetESTSCredentials: end");
			return credentials;
		}

		// Token: 0x0600B6E8 RID: 46824 RVA: 0x004960D8 File Offset: 0x004942D8
		private static SPHttpWebClient InitializeWebClient(SPList list, string userOID = "", NameValueCollection extraHeaders = null)
		{
			ULS.SendTraceTag(19531456U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: start");
			SPHttpWebClient sphttpWebClient = new SPHttpWebClient();
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseTokenForPowerAppsAndFlowRPS2S))
			{
				ULS.SendTraceTag(25448468U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: Using app token.");
				ICredentials estscredentials = ResourceProviderSyncUtility.GetESTSCredentials(list.ParentWeb.Site);
				if (estscredentials != null)
				{
					ULS.SendTraceTag(25448469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: obtained valid ESTS credentials, using them.");
					sphttpWebClient.PreAuthenticate = new bool?(true);
					sphttpWebClient.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
					sphttpWebClient.Credentials = estscredentials;
				}
				else if (SPKillSwitch.IsActivated(new Guid("2715A54A-A12A-4D61-9DA7-500F4F082B56"), "03/30/2018", "RemoveS2SCertificatePath"))
				{
					ULS.SendTraceTag(25448470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: couldn't obtain valid ESTS credentials, falling back to client certificate.");
					sphttpWebClient.ClientCertificate = SPCertificateCache.ResourceProviderCertificate;
				}
			}
			else
			{
				sphttpWebClient.ClientCertificate = SPCertificateCache.ResourceProviderCertificate;
			}
			sphttpWebClient.Timeout = 30000;
			string empty = string.Empty;
			Guid guid;
			string text;
			if (SPContext.Current != null)
			{
				guid = ULS.CorrelationGetVisibleID();
				SPUser currentUser = SPContext.Current.Web.CurrentUser;
				if (currentUser == null)
				{
					ULS.SendTraceTag(19531457U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: user not found.");
					text = string.Empty;
				}
				else
				{
					ULS.SendTraceTag(19531458U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: user found.");
					if (currentUser.TryDecodeLoginNameClaim(out text))
					{
						ULS.SendTraceTag(19531459U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: upn decoded properly.");
					}
					else
					{
						ULS.SendTraceTag(19531460U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: upn could not be decoded.");
						text = string.Empty;
					}
				}
			}
			else
			{
				guid = Guid.NewGuid();
				text = string.Empty;
			}
			string text2 = PowerAppUtilities.GetTenantId(list).ToString("D").ToLower();
			ULS.SendTraceTag(19531461U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: tenantId=" + text2);
			if (!SPKillSwitch.IsActivated(ResourceProviderSyncUtility.SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch"))
			{
				string text3 = Guid.NewGuid().ToString("D").ToLower();
				ULS.SendTraceTag(20714590U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: {0} = {1}", new object[] { "x-ms-client-request-id", text3 });
				sphttpWebClient.Headers.Add("x-ms-client-request-id", text3);
			}
			else
			{
				sphttpWebClient.Headers.Add("x-ms-client-request-id", Guid.NewGuid().ToString("D").ToLower());
			}
			sphttpWebClient.Headers.Add("x-ms-client-session-id", guid.ToString("D").ToLower());
			sphttpWebClient.Headers.Add("x-ms-client-issuer", "https://sts.windows.net/" + text2);
			sphttpWebClient.Headers.Add("x-ms-client-audience", "https://management.core.windows.net/");
			sphttpWebClient.Headers.Add("x-ms-client-app-id", "4f435da5-2efb-4c40-8646-ae5423634485");
			sphttpWebClient.Headers.Add("x-ms-client-principal-name", text);
			sphttpWebClient.Headers.Add("x-ms-client-tenant-id", text2);
			sphttpWebClient.Headers.Add("User-Agent", "SharePoint/16");
			sphttpWebClient.Headers.Add("Accept-Language", Thread.CurrentThread.CurrentUICulture.Name);
			if (!SPKillSwitch.IsActivated(ResourceProviderSyncUtility.ExtraRPHeadersKillSwitchId, "12/7/2016", "Send additional headers to the ResourceProvider") && extraHeaders != null)
			{
				foreach (string text4 in extraHeaders.AllKeys)
				{
					sphttpWebClient.Headers.Add(text4, extraHeaders[text4]);
				}
			}
			sphttpWebClient.Headers.Add("x-ms-client-principal-id", empty);
			if (!string.IsNullOrEmpty(userOID))
			{
				ULS.SendTraceTag(19531462U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: using passed in userOID" + userOID);
				sphttpWebClient.Headers.Add("x-ms-client-object-id", userOID);
			}
			ULS.SendTraceTag(19531463U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: end");
			return sphttpWebClient;
		}

		// Token: 0x0600B6E9 RID: 46825 RVA: 0x004964D0 File Offset: 0x004946D0
		private static string GetEndpoint(int endpoint)
		{
			if (endpoint < 0 || endpoint >= 10)
			{
				ULS.SendTraceTag(19531464U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: endpoint index out of range");
				return string.Empty;
			}
			int num;
			if (SPContext.Current == null || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleTestEnvironment))
			{
				ULS.SendTraceTag(19531465U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using TIP1");
				num = 1;
			}
			else
			{
				ULS.SendTraceTag(19531466U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using TIP0");
				num = 0;
			}
			ULS.SendTraceTag(19531469U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using endpoint {0}, environment {1}", new object[] { endpoint, num });
			return ResourceProviderSyncUtility.RP_ENDPOINTS[endpoint, num];
		}

		// Token: 0x0600B6EA RID: 46826 RVA: 0x0049658C File Offset: 0x0049478C
		private static void SyncFlowInfo(SyncResult syncResult, SPList list, string flowEndpoint, ResourceProviderSyncUtility.GetInfoMethod httpMethod = ResourceProviderSyncUtility.GetInfoMethod.GET)
		{
			bool flag = SPKillSwitch.IsActivated(ResourceProviderSyncUtility.SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch");
			bool flag2 = SPKillSwitch.IsActivated(ResourceProviderSyncUtility.ExtraRPHeadersKillSwitchId, "12/7/2016", "Send additional headers to the ResourceProvider");
			ULS.SendTraceTag(20309700U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: start");
			string objectId = SPIdentityContext.Current.ObjectId;
			if (!string.IsNullOrEmpty(objectId))
			{
				ULS.SendTraceTag(20309701U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully obtained from identity context: {0}", new object[] { objectId });
				if (!flag)
				{
					if (!flag2)
					{
						NameValueCollection nameValueCollection = new NameValueCollection();
						nameValueCollection["x-ms-client-scope"] = "Flows.Manage.All";
						ResourceProviderSyncUtility.GetInfo(syncResult, list, flowEndpoint, httpMethod, objectId, nameValueCollection, "");
					}
					else
					{
						ResourceProviderSyncUtility.GetInfo(syncResult, list, flowEndpoint, httpMethod, objectId, null, "");
					}
				}
				else
				{
					ResourceProviderSyncUtility.GetInfo(syncResult, list, flowEndpoint, ResourceProviderSyncUtility.GetInfoMethod.GET, objectId, null, "");
				}
			}
			else
			{
				ULS.SendTraceTag(20309702U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: Could not obtain OID from identity context, falling back to UPN translation.");
				ResourceProviderSyncUtility.SyncFlowInfoWithUPNTranslation(syncResult, list, flowEndpoint, httpMethod);
			}
			ULS.SendTraceTag(20309703U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: end");
		}

		// Token: 0x0600B6EB RID: 46827 RVA: 0x00496698 File Offset: 0x00494898
		private static void SyncFlowInfoWithUPNTranslation(SyncResult syncResult, SPList list, string flowEndpoint, ResourceProviderSyncUtility.GetInfoMethod httpMethod = ResourceProviderSyncUtility.GetInfoMethod.GET)
		{
			ULS.SendTraceTag(19531470U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: start");
			string endpoint = ResourceProviderSyncUtility.GetEndpoint(2);
			ULS.SendTraceTag(19531471U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: getting current user's OID");
			SyncResult syncResult2 = new SyncResult();
			ResourceProviderSyncUtility.GetInfo(syncResult2, list, endpoint, ResourceProviderSyncUtility.GetInfoMethod.POST, "", null, "");
			if (syncResult2.SyncStatus == SyncCodes.Success)
			{
				ULS.SendTraceTag(19531472U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID call completed successfully. Analyzing the results.");
				if (!string.IsNullOrEmpty(syncResult2.SyncData))
				{
					ULS.SendTraceTag(19531473U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: obtained data about the current user's OID. Parsing it.");
					string syncData = syncResult2.SyncData;
					string text = ResourceProviderSyncUtility.ParseOID(syncData);
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(19531474U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully parsed");
						ResourceProviderSyncUtility.GetInfo(syncResult, list, flowEndpoint, httpMethod, text, null, "");
						ULS.SendTraceTag(19531475U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully parsed");
					}
					else
					{
						ULS.SendTraceTag(19531476U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID data could not be parsed.");
						syncResult.SyncData = null;
						syncResult.SyncStatus = SyncCodes.UnexpectedError;
					}
				}
				else
				{
					ULS.SendTraceTag(19531477U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID data missing.");
					syncResult.SyncData = null;
					syncResult.SyncStatus = SyncCodes.UnexpectedError;
				}
			}
			else
			{
				ULS.SendTraceTag(19531478U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: could not obtain current user's OID.");
				syncResult.SyncData = null;
				syncResult.SyncStatus = syncResult2.SyncStatus;
			}
			ULS.SendTraceTag(19531479U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: end");
		}

		// Token: 0x0600B6EC RID: 46828 RVA: 0x00496818 File Offset: 0x00494A18
		private static void GetInfo(SyncResult syncResult, SPList list, string endpoint, ResourceProviderSyncUtility.GetInfoMethod method, string userOID = "", NameValueCollection extraHeaders = null, string jsonData = "")
		{
			ULS.SendTraceTag(19531480U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: start");
			try
			{
				SPHttpWebClient sphttpWebClient = ResourceProviderSyncUtility.InitializeWebClient(list, userOID, extraHeaders);
				ULS.SendTraceTag(19531481U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: web client initialized");
				if (!SPKillSwitch.IsActivated(ResourceProviderSyncUtility.SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch"))
				{
					ULS.SendTraceTag(20714591U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: requesting endpoint {0}", new object[] { endpoint });
				}
				switch (method)
				{
				case ResourceProviderSyncUtility.GetInfoMethod.GET:
				{
					ULS.SendTraceTag(19531482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: calling GET on the endpoint");
					using (Stream stream = sphttpWebClient.OpenRead(endpoint))
					{
						ULS.SendTraceTag(19531483U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: opened connection to the endpoint");
						using (StreamReader streamReader = new StreamReader(stream))
						{
							ULS.SendTraceTag(19531484U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: starting to read data");
							string text = streamReader.ReadToEnd();
							ULS.SendTraceTag(19531485U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: data read successful");
							syncResult.SyncData = text;
							syncResult.SyncStatus = SyncCodes.Success;
						}
						goto IL_01C9;
					}
					break;
				}
				case ResourceProviderSyncUtility.GetInfoMethod.POST:
					break;
				case ResourceProviderSyncUtility.GetInfoMethod.DELETE:
				{
					ULS.SendTraceTag(23652437U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetInfo: calling DELETE on the endpoint");
					string text2 = sphttpWebClient.UploadString(endpoint, "DELETE", jsonData);
					syncResult.SyncData = text2;
					syncResult.SyncStatus = SyncCodes.Success;
					goto IL_01C9;
				}
				default:
					ULS.SendTraceTag(19531487U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: unknown GetInfoMethod" + method.ToString());
					syncResult.SyncData = string.Empty;
					syncResult.SyncStatus = SyncCodes.UnexpectedError;
					goto IL_01C9;
				}
				ULS.SendTraceTag(19531486U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: calling POST on the endpoint");
				string text3 = sphttpWebClient.UploadString(endpoint, jsonData);
				syncResult.SyncData = text3;
				syncResult.SyncStatus = SyncCodes.Success;
				IL_01C9:;
			}
			catch (WebException ex)
			{
				ULS.SendExceptionTag(19531488U, ULSCat.msoulscat_WSS_General, ex);
				syncResult.SyncData = null;
				bool flag = false;
				if (ex.Status == WebExceptionStatus.Timeout)
				{
					ULS.SendTraceTag(19531489U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: timeout");
					flag = true;
					syncResult.SyncStatus = SyncCodes.TimeOut;
				}
				else if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
					if (httpWebResponse != null)
					{
						switch (httpWebResponse.StatusCode)
						{
						case HttpStatusCode.BadRequest:
							ULS.SendTraceTag(22873626U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: bad request sent");
							syncResult.SyncStatus = SyncCodes.BadRequest;
							ULS.SendTraceTag(23942535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Status code BadRequest(400)");
							flag = true;
							goto IL_02FE;
						case HttpStatusCode.Forbidden:
							ULS.SendTraceTag(19531490U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: forbidden");
							syncResult.SyncStatus = SyncCodes.Forbidden;
							flag = true;
							goto IL_02FE;
						case HttpStatusCode.NotFound:
							ULS.SendTraceTag(19531491U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: not found");
							syncResult.SyncStatus = SyncCodes.NotFound;
							flag = true;
							goto IL_02FE;
						}
						ULS.SendTraceTag(19531520U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: unexpected protocol error");
						flag = false;
						IL_02FE:
						using (StreamReader streamReader2 = new StreamReader(httpWebResponse.GetResponseStream()))
						{
							string text4 = streamReader2.ReadToEnd();
							if (httpWebResponse.StatusCode == HttpStatusCode.BadRequest)
							{
								syncResult.SyncData = text4;
							}
							ULS.SendTraceTag(23942536U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetInfo: Error esponse from endpoint:", new object[] { text4 });
						}
					}
				}
				if (!flag)
				{
					ULS.SendTraceTag(19531521U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: generic web exception");
					syncResult.SyncStatus = SyncCodes.UnexpectedError;
				}
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(19531522U, ULSCat.msoulscat_WSS_General, ex2);
				syncResult.SyncData = null;
				syncResult.SyncStatus = SyncCodes.UnexpectedError;
			}
			ULS.SendTraceTag(19531523U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: end");
		}

		// Token: 0x0600B6ED RID: 46829 RVA: 0x00496C5C File Offset: 0x00494E5C
		private static string ParseOID(string json)
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			ResourceProviderSyncUtility.UserDetails userDetails = javaScriptSerializer.Deserialize<ResourceProviderSyncUtility.UserDetails>(json);
			return userDetails.objectId;
		}

		// Token: 0x0600B6EE RID: 46830 RVA: 0x00496C84 File Offset: 0x00494E84
		private static void ConvertSyncResultToAppSyncResult(SyncResult result, SPVisualizationAppSynchronizationResult externalResult)
		{
			externalResult.SynchronizationData = null;
			SPVisualizationAppSynchronizationStatus spvisualizationAppSynchronizationStatus;
			switch (result.SyncStatus)
			{
			case SyncCodes.Success:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.Success;
				externalResult.SynchronizationData = result.SyncData;
				break;
			case SyncCodes.NotFound:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.NotFound;
				break;
			case SyncCodes.Forbidden:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.Forbidden;
				break;
			case SyncCodes.TimeOut:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.TimeOut;
				break;
			case SyncCodes.UnexpectedError:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.UnexpectedError;
				break;
			case SyncCodes.BadRequest:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.BadRequest;
				externalResult.SynchronizationData = result.SyncData;
				break;
			default:
				spvisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.UnexpectedError;
				break;
			}
			externalResult.SynchronizationStatus = spvisualizationAppSynchronizationStatus;
		}

		// Token: 0x0600B6EF RID: 46831 RVA: 0x00496CFC File Offset: 0x00494EFC
		private static void ConvertSyncResultToFlowSyncResult(SyncResult result, SPFlowSynchronizationResult externalResult)
		{
			externalResult.SynchronizationData = null;
			SPFlowSynchronizationStatus spflowSynchronizationStatus;
			switch (result.SyncStatus)
			{
			case SyncCodes.Success:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.Success;
				externalResult.SynchronizationData = result.SyncData;
				break;
			case SyncCodes.NotFound:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.NotFound;
				break;
			case SyncCodes.Forbidden:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.Forbidden;
				break;
			case SyncCodes.TimeOut:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.TimeOut;
				break;
			case SyncCodes.UnexpectedError:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.UnexpectedError;
				break;
			default:
				spflowSynchronizationStatus = SPFlowSynchronizationStatus.UnexpectedError;
				break;
			}
			externalResult.SynchronizationStatus = spflowSynchronizationStatus;
		}

		// Token: 0x0600B6F0 RID: 46832 RVA: 0x00496D60 File Offset: 0x00494F60
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceProviderSyncUtility()
		{
			string[,] array = new string[10, 2];
			array[0, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'", new object[] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01", "{0}" });
			array[0, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'", new object[] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha", "{0}" });
			array[1, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))", new object[] { "https://powerappsfe-prod.trafficmanager.net:11777", "{0}", "api-version=2016-11-01" });
			array[1, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))", new object[] { "https://powerappsfe-tip1.trafficmanager.net:11777", "{0}", "api-version=2016-11-01-alpha" });
			array[2, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}", new object[] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01" });
			array[2, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}", new object[] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha" });
			array[3, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}", new object[] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01", "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')" });
			array[3, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}", new object[] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta", "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')" });
			array[4, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties", new object[] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01", "{0}" });
			array[4, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties", new object[] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta", "{0}" });
			array[5, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}", new object[] { "https://processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01" });
			array[5, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}", new object[] { "https://tip1.processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01-beta" });
			array[6, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}", new object[] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01" });
			array[6, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}", new object[] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha" });
			array[7, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}", new object[] { "https://powerappsfe-prod.trafficmanager.net:11777", "{0}", "api-version=2016-11-01" });
			array[7, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}", new object[] { "https://powerappsfe-tip1.trafficmanager.net:11777", "{0}", "api-version=2016-11-01-alpha" });
			array[8, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')", new object[] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01" });
			array[8, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')", new object[] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta" });
			array[9, 0] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation", new object[] { "https://processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01" });
			array[9, 1] = string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation", new object[] { "https://tip1.processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01-beta" });
			ResourceProviderSyncUtility.RP_ENDPOINTS = array;
			ResourceProviderSyncUtility.TemplateCategoryKillSwitchId = new Guid("58325FDF-EA2C-454F-8CC4-B31A49C0616B");
			ResourceProviderSyncUtility.SyncCallbackKillSwitchId = new Guid("60129083-47ED-416D-9BBC-ED589A683A1E");
			ResourceProviderSyncUtility.ExtraRPHeadersKillSwitchId = new Guid("551A86D8-1DE8-45F7-BDCB-0408135B4B73");
			ResourceProviderSyncUtility.IncludeDelegatedFlowsKillSwitchId = new Guid("E2B5B0FA-985D-4B14-B740-5058B93EF3A0");
		}

		// Token: 0x04006B70 RID: 27504
		private const int REQUEST_TIMEOUT = 30000;

		// Token: 0x04006B71 RID: 27505
		private const int APPS = 0;

		// Token: 0x04006B72 RID: 27506
		private const int APP = 1;

		// Token: 0x04006B73 RID: 27507
		private const int OID = 2;

		// Token: 0x04006B74 RID: 27508
		private const int FLOWS = 3;

		// Token: 0x04006B75 RID: 27509
		private const int TEMPLATES = 4;

		// Token: 0x04006B76 RID: 27510
		private const int LISTCALLBACK = 5;

		// Token: 0x04006B77 RID: 27511
		private const int VALIDATENAME = 6;

		// Token: 0x04006B78 RID: 27512
		private const int DELETEAPP = 7;

		// Token: 0x04006B79 RID: 27513
		private const int ODBFLOWS = 8;

		// Token: 0x04006B7A RID: 27514
		private const int FLOW = 9;

		// Token: 0x04006B7B RID: 27515
		private const int MAX = 10;

		// Token: 0x04006B7C RID: 27516
		private const int TIP0 = 0;

		// Token: 0x04006B7D RID: 27517
		private const int TIP1 = 1;

		// Token: 0x04006B7E RID: 27518
		private const string TIP0_APPS_BASEURL = "https://powerappsfe-prod.trafficmanager.net:11777";

		// Token: 0x04006B7F RID: 27519
		private const string TIP0_APPS_VERSION = "api-version=2016-11-01";

		// Token: 0x04006B80 RID: 27520
		private const string TIP1_APPS_BASEURL = "https://powerappsfe-tip1.trafficmanager.net:11777";

		// Token: 0x04006B81 RID: 27521
		private const string TIP1_APPS_VERSION = "api-version=2016-11-01-alpha";

		// Token: 0x04006B82 RID: 27522
		private const string TIP0_FLOWS_BASEURL = "https://processsimplerp.azure.com:11777";

		// Token: 0x04006B83 RID: 27523
		private const string TIP0_FLOWS_VERSION = "api-version=2016-11-01";

		// Token: 0x04006B84 RID: 27524
		private const string TIP1_FLOWS_BASEURL = "https://tip1.processsimplerp.azure.com:11777";

		// Token: 0x04006B85 RID: 27525
		private const string TIP1_FLOWS_VERSION = "api-version=2016-11-01-beta";

		// Token: 0x04006B86 RID: 27526
		private const string APPS_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'";

		// Token: 0x04006B87 RID: 27527
		private const string APP_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))";

		// Token: 0x04006B88 RID: 27528
		private const string OID_URLFORMAT = "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}";

		// Token: 0x04006B89 RID: 27529
		private const string VALIDATE_APPNAME_URLFORMAT = "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}";

		// Token: 0x04006B8A RID: 27530
		private const string FLOWS_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}";

		// Token: 0x04006B8B RID: 27531
		private const string ODB_FLOWS_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')";

		// Token: 0x04006B8C RID: 27532
		private const string FLOWTEMPLATES_URLFORMAT = "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties";

		// Token: 0x04006B8D RID: 27533
		private const string FLOWS_LISTCALLBACK_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}";

		// Token: 0x04006B8E RID: 27534
		private const string SITE_AND_LIST_FILTER = "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')";

		// Token: 0x04006B8F RID: 27535
		private const string FLOWS_WITH_DELEGATED_SOURCE = "&include=DelegationSource('SharePoint')";

		// Token: 0x04006B90 RID: 27536
		private const string DELETE_APP_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}";

		// Token: 0x04006B91 RID: 27537
		private const string FLOW_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation";

		// Token: 0x04006B92 RID: 27538
		private const string APP_PLACEHOLDER = "{0}";

		// Token: 0x04006B93 RID: 27539
		private const string APPS_LISTID_PLACEHOLDER = "{0}";

		// Token: 0x04006B94 RID: 27540
		private const string FLOW_PLACEHOLDER = "{0}";

		// Token: 0x04006B95 RID: 27541
		private const string CATEGORY_PLACEHOLDER = "{0}";

		// Token: 0x04006B96 RID: 27542
		private const string CATEGORY_SPOLISTS = "spolists";

		// Token: 0x04006B97 RID: 27543
		private const string CATEGORY_SPOLIBRARIES = "spolibraries";

		// Token: 0x04006B98 RID: 27544
		private const string CATEGORY_SPO = "spointegration";

		// Token: 0x04006B99 RID: 27545
		private const string CATEGORY_ODB = "odbintegration";

		// Token: 0x04006B9A RID: 27546
		private const string USER_PRINCIPAL_NAME_HEADER_KEY = "x-ms-client-principal-name";

		// Token: 0x04006B9B RID: 27547
		private const string USER_ID_HEADER_KEY = "x-ms-client-object-id";

		// Token: 0x04006B9C RID: 27548
		private const string TENANT_ID_HEADER_KEY = "x-ms-client-tenant-id";

		// Token: 0x04006B9D RID: 27549
		private const string ISSUER_HEADER_KEY = "x-ms-client-issuer";

		// Token: 0x04006B9E RID: 27550
		private const string AUDIENCE_HEADER_KEY = "x-ms-client-audience";

		// Token: 0x04006B9F RID: 27551
		private const string APP_ID_HEADER_KEY = "x-ms-client-app-id";

		// Token: 0x04006BA0 RID: 27552
		private const string CLIENT_SCOPE_HEADER_KEY = "x-ms-client-scope";

		// Token: 0x04006BA1 RID: 27553
		private const string REQUEST_ID_HEADER_KEY = "x-ms-client-request-id";

		// Token: 0x04006BA2 RID: 27554
		private const string SESSION_ID_HEADER_KEY = "x-ms-client-session-id";

		// Token: 0x04006BA3 RID: 27555
		private const string PUID_HEADER_KEY = "x-ms-client-principal-id";

		// Token: 0x04006BA4 RID: 27556
		private const string USER_AGENT_HEADER_KEY = "User-Agent";

		// Token: 0x04006BA5 RID: 27557
		private const string LANGUAGE_HEADER_KEY = "Accept-Language";

		// Token: 0x04006BA6 RID: 27558
		private const string CONTENT_TYPE_HEADER_KEY = "Content-Type";

		// Token: 0x04006BA7 RID: 27559
		private const string ISSUER_PREFIX = "https://sts.windows.net/";

		// Token: 0x04006BA8 RID: 27560
		private const string USER_AGENT = "SharePoint/16";

		// Token: 0x04006BA9 RID: 27561
		private const string APP_ID = "4f435da5-2efb-4c40-8646-ae5423634485";

		// Token: 0x04006BAA RID: 27562
		private const string AUDIENCE = "https://management.core.windows.net/";

		// Token: 0x04006BAB RID: 27563
		private const string FLOW_SCOPE_MANAGE_ALL = "Flows.Manage.All";

		// Token: 0x04006BAC RID: 27564
		private const string CONTENT_TYPE_JSON = "application/json; charset=utf-8";

		// Token: 0x04006BAD RID: 27565
		private static string[,] RP_ENDPOINTS;

		// Token: 0x04006BAE RID: 27566
		private static readonly Guid TemplateCategoryKillSwitchId;

		// Token: 0x04006BAF RID: 27567
		private static readonly Guid SyncCallbackKillSwitchId;

		// Token: 0x04006BB0 RID: 27568
		private static readonly Guid ExtraRPHeadersKillSwitchId;

		// Token: 0x04006BB1 RID: 27569
		private static readonly Guid IncludeDelegatedFlowsKillSwitchId;

		// Token: 0x020011EA RID: 4586
		private enum GetInfoMethod
		{
			// Token: 0x04006BB3 RID: 27571
			GET,
			// Token: 0x04006BB4 RID: 27572
			POST,
			// Token: 0x04006BB5 RID: 27573
			DELETE
		}

		// Token: 0x020011EB RID: 4587
		[DataContract]
		public sealed class UserDetails
		{
			// Token: 0x04006BB6 RID: 27574
			[DataMember]
			public string objectId;
		}
	}
}
