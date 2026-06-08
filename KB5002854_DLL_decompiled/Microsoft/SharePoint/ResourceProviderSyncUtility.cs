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

namespace Microsoft.SharePoint;

internal static class ResourceProviderSyncUtility
{
	private enum GetInfoMethod
	{
		GET,
		POST,
		DELETE
	}

	[DataContract]
	public sealed class UserDetails
	{
		[DataMember]
		public string objectId;
	}

	private const int REQUEST_TIMEOUT = 30000;

	private const int APPS = 0;

	private const int APP = 1;

	private const int OID = 2;

	private const int FLOWS = 3;

	private const int TEMPLATES = 4;

	private const int LISTCALLBACK = 5;

	private const int VALIDATENAME = 6;

	private const int DELETEAPP = 7;

	private const int ODBFLOWS = 8;

	private const int FLOW = 9;

	private const int MAX = 10;

	private const int TIP0 = 0;

	private const int TIP1 = 1;

	private const string TIP0_APPS_BASEURL = "https://powerappsfe-prod.trafficmanager.net:11777";

	private const string TIP0_APPS_VERSION = "api-version=2016-11-01";

	private const string TIP1_APPS_BASEURL = "https://powerappsfe-tip1.trafficmanager.net:11777";

	private const string TIP1_APPS_VERSION = "api-version=2016-11-01-alpha";

	private const string TIP0_FLOWS_BASEURL = "https://processsimplerp.azure.com:11777";

	private const string TIP0_FLOWS_VERSION = "api-version=2016-11-01";

	private const string TIP1_FLOWS_BASEURL = "https://tip1.processsimplerp.azure.com:11777";

	private const string TIP1_FLOWS_VERSION = "api-version=2016-11-01-beta";

	private const string APPS_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'";

	private const string APP_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))";

	private const string OID_URLFORMAT = "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}";

	private const string VALIDATE_APPNAME_URLFORMAT = "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}";

	private const string FLOWS_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}";

	private const string ODB_FLOWS_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')";

	private const string FLOWTEMPLATES_URLFORMAT = "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties";

	private const string FLOWS_LISTCALLBACK_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}";

	private const string SITE_AND_LIST_FILTER = "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')";

	private const string FLOWS_WITH_DELEGATED_SOURCE = "&include=DelegationSource('SharePoint')";

	private const string DELETE_APP_URLFORMAT = "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}";

	private const string FLOW_URLFORMAT = "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation";

	private const string APP_PLACEHOLDER = "{0}";

	private const string APPS_LISTID_PLACEHOLDER = "{0}";

	private const string FLOW_PLACEHOLDER = "{0}";

	private const string CATEGORY_PLACEHOLDER = "{0}";

	private const string CATEGORY_SPOLISTS = "spolists";

	private const string CATEGORY_SPOLIBRARIES = "spolibraries";

	private const string CATEGORY_SPO = "spointegration";

	private const string CATEGORY_ODB = "odbintegration";

	private const string USER_PRINCIPAL_NAME_HEADER_KEY = "x-ms-client-principal-name";

	private const string USER_ID_HEADER_KEY = "x-ms-client-object-id";

	private const string TENANT_ID_HEADER_KEY = "x-ms-client-tenant-id";

	private const string ISSUER_HEADER_KEY = "x-ms-client-issuer";

	private const string AUDIENCE_HEADER_KEY = "x-ms-client-audience";

	private const string APP_ID_HEADER_KEY = "x-ms-client-app-id";

	private const string CLIENT_SCOPE_HEADER_KEY = "x-ms-client-scope";

	private const string REQUEST_ID_HEADER_KEY = "x-ms-client-request-id";

	private const string SESSION_ID_HEADER_KEY = "x-ms-client-session-id";

	private const string PUID_HEADER_KEY = "x-ms-client-principal-id";

	private const string USER_AGENT_HEADER_KEY = "User-Agent";

	private const string LANGUAGE_HEADER_KEY = "Accept-Language";

	private const string CONTENT_TYPE_HEADER_KEY = "Content-Type";

	private const string ISSUER_PREFIX = "https://sts.windows.net/";

	private const string USER_AGENT = "SharePoint/16";

	private const string APP_ID = "4f435da5-2efb-4c40-8646-ae5423634485";

	private const string AUDIENCE = "https://management.core.windows.net/";

	private const string FLOW_SCOPE_MANAGE_ALL = "Flows.Manage.All";

	private const string CONTENT_TYPE_JSON = "application/json; charset=utf-8";

	private static string[,] RP_ENDPOINTS = new string[10, 2]
	{
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'", new object[3] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01", "{0}" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps?{1}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))&$filter=tagName%20eq%20'sp-list-id'%20and%20tagValue%20eq%20'{2}'", new object[3] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha", "{0}" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))", new object[3] { "https://powerappsfe-prod.trafficmanager.net:11777", "{0}", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}&$expand=permissions($filter=maxAssignedTo('CurrentUser'))", new object[3] { "https://powerappsfe-tip1.trafficmanager.net:11777", "{0}", "api-version=2016-11-01-alpha" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}", new object[2] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/listUserDetail?{1}", new object[2] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}", new object[3] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01", "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}{2}", new object[3] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta", "&$filter=operations/any(operation:%20operation/sharepoint.site%20eq%20'{0}'%20and%20operation/sharepoint.list%20eq%20'{1}')" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties", new object[3] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01", "{0}" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/microsoft.processsimple/galleries/public/templates?{1}&$filter=properties/categoryNames/any(c:c%20eq%20'{2}')&$expand=connectionReferences.api.properties", new object[3] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta", "{0}" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}", new object[3] { "https://processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}/triggers/manual/listCallbackUrl?{2}", new object[3] { "https://tip1.processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01-beta" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}", new object[2] { "https://powerappsfe-prod.trafficmanager.net:11777", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/environments/~default/validateAppDisplayName?{1}", new object[2] { "https://powerappsfe-tip1.trafficmanager.net:11777", "api-version=2016-11-01-alpha" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}", new object[3] { "https://powerappsfe-prod.trafficmanager.net:11777", "{0}", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.PowerApps/apps/{1}?{2}", new object[3] { "https://powerappsfe-tip1.trafficmanager.net:11777", "{0}", "api-version=2016-11-01-alpha" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')", new object[2] { "https://processsimplerp.azure.com:11777", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows?{1}&$filter=properties/definitionSummary/operations/any(api:%20api/name%20eq%20'onedriveforbusiness')", new object[2] { "https://tip1.processsimplerp.azure.com:11777", "api-version=2016-11-01-beta" })
		},
		{
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation", new object[3] { "https://processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01" }),
			string.Format(CultureInfo.InvariantCulture, "{0}/providers/Microsoft.ProcessSimple/flows/{1}?{2}&$expand=swagger,properties.connectionreferences.apidefinition,properties.definitionSummary.operations.apiOperation", new object[3] { "https://tip1.processsimplerp.azure.com:11777", "{0}", "api-version=2016-11-01-beta" })
		}
	};

	private static readonly Guid TemplateCategoryKillSwitchId = new Guid("58325FDF-EA2C-454F-8CC4-B31A49C0616B");

	private static readonly Guid SyncCallbackKillSwitchId = new Guid("60129083-47ED-416D-9BBC-ED589A683A1E");

	private static readonly Guid ExtraRPHeadersKillSwitchId = new Guid("551A86D8-1DE8-45F7-BDCB-0408135B4B73");

	private static readonly Guid IncludeDelegatedFlowsKillSwitchId = new Guid("E2B5B0FA-985D-4B14-B740-5058B93EF3A0");

	public static void SyncAppInfo(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId)
	{
		CallAppEndpoint(externalSyncResult, list, appId, 1, GetInfoMethod.GET);
	}

	public static void DeleteApp(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId)
	{
		CallAppEndpoint(externalSyncResult, list, appId, 7, GetInfoMethod.DELETE);
	}

	private static void CallAppEndpoint(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, Guid appId, int endPoint, GetInfoMethod method)
	{
		ULS.SendTraceTag(19531420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppInfo: start");
		SyncResult syncResult = new SyncResult();
		string endpoint = GetEndpoint(endPoint);
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { appId.ToString("D").ToUpperInvariant() });
		GetInfo(syncResult, list, endpoint, method);
		ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(19531421u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppInfo: end");
	}

	public static void SyncAppsInfo(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list)
	{
		ULS.SendTraceTag(19531422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppsInfo: start");
		SyncResult syncResult = new SyncResult();
		string endpoint = GetEndpoint(0);
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { list.ID.ToString("D").ToUpperInvariant() });
		GetInfo(syncResult, list, endpoint, GetInfoMethod.GET);
		ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(19531423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncAppsInfo: end");
	}

	public static void ValidateAppName(SPVisualizationAppSynchronizationResult externalSyncResult, SPList list, string appName)
	{
		ULS.SendTraceTag(22873624u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ValidateAppName: start");
		SyncResult syncResult = new SyncResult();
		NameValueCollection nameValueCollection = new NameValueCollection();
		nameValueCollection["Content-Type"] = "application/json; charset=utf-8";
		string jsonData = "{\"displayName\":\"" + appName + "\"}";
		string endpoint = GetEndpoint(6);
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { appName });
		GetInfo(syncResult, list, endpoint, GetInfoMethod.POST, string.Empty, nameValueCollection, jsonData);
		ConvertSyncResultToAppSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(22873625u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "ValidateAppName: end");
	}

	public static void SyncFlowInstanceCallbackUrl(SPFlowSynchronizationResult externalSyncResult, SPList list, string flowId)
	{
		ULS.SendTraceTag(20490313u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstanceCallbackUrl: start");
		SyncResult syncResult = new SyncResult();
		string endpoint = GetEndpoint(5);
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { flowId });
		SyncFlowInfo(syncResult, list, endpoint, GetInfoMethod.POST);
		ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(20490314u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstanceCallbackUrl: end");
	}

	public static void SyncFlowInstance(SPFlowSynchronizationResult externalSyncResult, SPList list, Guid flowID)
	{
		ULS.SendTraceTag(25448454u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstance: start");
		SyncResult syncResult = new SyncResult();
		string endpoint = GetEndpoint(9);
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { flowID.ToString("D").ToUpperInvariant() });
		SyncFlowInfo(syncResult, list, endpoint);
		ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(25448455u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstance: end");
	}

	public static void SyncFlowInstancesInfo(SPFlowSynchronizationResult externalSyncResult, SPList list)
	{
		ULS.SendTraceTag(19531424u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstancesInfo: start");
		SyncResult syncResult = new SyncResult();
		string text = "";
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
		{
			text = GetEndpoint(8);
		}
		else
		{
			text = GetEndpoint(3);
			text = string.Format(CultureInfo.InvariantCulture, text, new object[2]
			{
				HttpUtility.UrlEncode(list.ParentWeb.Url.ToString()),
				list.ID.ToString("D").ToUpperInvariant()
			});
			if (!SPKillSwitch.IsActivated(IncludeDelegatedFlowsKillSwitchId, "08/08/2017", "IncludeDelegatedAuthFlowsKillSwitch"))
			{
				text += "&include=DelegationSource('SharePoint')";
			}
		}
		SyncFlowInfo(syncResult, list, text);
		ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(19531425u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInstancesInfo: end");
	}

	public static void SyncFlowTemplatesInfo(SPFlowSynchronizationResult externalSyncResult, SPList list, string categoryValue = null)
	{
		ULS.SendTraceTag(19531426u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: start");
		SyncResult syncResult = new SyncResult();
		string endpoint = GetEndpoint(4);
		bool flag = SPKillSwitch.IsActivated(TemplateCategoryKillSwitchId, "12/11/2017", "TemplateCategoryKillSwitch");
		string text;
		if (flag)
		{
			text = ((VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "odbintegration" : ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOFlowIntegration)) ? ((list.BaseType == SPBaseType.DocumentLibrary) ? "spolibraries" : "spolists") : "spointegration"));
		}
		else if (string.IsNullOrEmpty(categoryValue))
		{
			text = ((VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBFlow) && list.ParentWeb.WebTemplateId == 21 && list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "odbintegration" : ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPOFlowIntegration)) ? ((list.BaseType == SPBaseType.DocumentLibrary) ? "spolibraries" : "spolists") : "spointegration"));
		}
		else
		{
			Regex regex = new Regex("^[a-zA-Z0-9_]*$");
			Match match = regex.Match(categoryValue);
			text = SPHttpUtility.UrlKeyValueEncode(categoryValue);
			if (!match.Success)
			{
				ULS.SendTraceTag(33935651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: Bad Request. Invalid syntax provided for category: " + text);
				externalSyncResult.SynchronizationData = null;
				externalSyncResult.SynchronizationStatus = SPFlowSynchronizationStatus.BadRequest;
				return;
			}
		}
		if (!flag)
		{
			ULS.SendTraceTag(33935680u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: Category: " + text);
		}
		endpoint = string.Format(CultureInfo.InvariantCulture, endpoint, new object[1] { text });
		SyncFlowInfo(syncResult, list, endpoint);
		ConvertSyncResultToFlowSyncResult(syncResult, externalSyncResult);
		ULS.SendTraceTag(19531427u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowTemplatesInfo: end");
	}

	private static ICredentials GetESTSCredentials(SPSite site)
	{
		ULS.SendTraceTag(25448456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetESTSCredentials: start");
		ICredentials result = null;
		ULS.SendTraceTag(25448467u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetESTSCredentials: end");
		return result;
	}

	private static SPHttpWebClient InitializeWebClient(SPList list, string userOID = "", NameValueCollection extraHeaders = null)
	{
		ULS.SendTraceTag(19531456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: start");
		SPHttpWebClient sPHttpWebClient = new SPHttpWebClient();
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.UseTokenForPowerAppsAndFlowRPS2S))
		{
			ULS.SendTraceTag(25448468u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: Using app token.");
			ICredentials eSTSCredentials = GetESTSCredentials(list.ParentWeb.Site);
			if (eSTSCredentials != null)
			{
				ULS.SendTraceTag(25448469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: obtained valid ESTS credentials, using them.");
				sPHttpWebClient.PreAuthenticate = true;
				sPHttpWebClient.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
				sPHttpWebClient.Credentials = eSTSCredentials;
			}
			else if (SPKillSwitch.IsActivated(new Guid("2715A54A-A12A-4D61-9DA7-500F4F082B56"), "03/30/2018", "RemoveS2SCertificatePath"))
			{
				ULS.SendTraceTag(25448470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: couldn't obtain valid ESTS credentials, falling back to client certificate.");
				sPHttpWebClient.ClientCertificate = SPCertificateCache.ResourceProviderCertificate;
			}
		}
		else
		{
			sPHttpWebClient.ClientCertificate = SPCertificateCache.ResourceProviderCertificate;
		}
		sPHttpWebClient.Timeout = 30000;
		string empty = string.Empty;
		Guid guid;
		string upn;
		if (SPContext.Current != null)
		{
			guid = ULS.CorrelationGetVisibleID();
			SPUser currentUser = SPContext.Current.Web.CurrentUser;
			if (currentUser == null)
			{
				ULS.SendTraceTag(19531457u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: user not found.");
				upn = string.Empty;
			}
			else
			{
				ULS.SendTraceTag(19531458u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: user found.");
				if (currentUser.TryDecodeLoginNameClaim(out upn))
				{
					ULS.SendTraceTag(19531459u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: upn decoded properly.");
				}
				else
				{
					ULS.SendTraceTag(19531460u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: upn could not be decoded.");
					upn = string.Empty;
				}
			}
		}
		else
		{
			guid = Guid.NewGuid();
			upn = string.Empty;
		}
		string text = PowerAppUtilities.GetTenantId(list).ToString("D").ToLower();
		ULS.SendTraceTag(19531461u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: tenantId=" + text);
		if (!SPKillSwitch.IsActivated(SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch"))
		{
			string text2 = Guid.NewGuid().ToString("D").ToLower();
			ULS.SendTraceTag(20714590u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: {0} = {1}", "x-ms-client-request-id", text2);
			sPHttpWebClient.Headers.Add("x-ms-client-request-id", text2);
		}
		else
		{
			sPHttpWebClient.Headers.Add("x-ms-client-request-id", Guid.NewGuid().ToString("D").ToLower());
		}
		sPHttpWebClient.Headers.Add("x-ms-client-session-id", guid.ToString("D").ToLower());
		sPHttpWebClient.Headers.Add("x-ms-client-issuer", "https://sts.windows.net/" + text);
		sPHttpWebClient.Headers.Add("x-ms-client-audience", "https://management.core.windows.net/");
		sPHttpWebClient.Headers.Add("x-ms-client-app-id", "4f435da5-2efb-4c40-8646-ae5423634485");
		sPHttpWebClient.Headers.Add("x-ms-client-principal-name", upn);
		sPHttpWebClient.Headers.Add("x-ms-client-tenant-id", text);
		sPHttpWebClient.Headers.Add("User-Agent", "SharePoint/16");
		sPHttpWebClient.Headers.Add("Accept-Language", Thread.CurrentThread.CurrentUICulture.Name);
		if (!SPKillSwitch.IsActivated(ExtraRPHeadersKillSwitchId, "12/7/2016", "Send additional headers to the ResourceProvider") && extraHeaders != null)
		{
			string[] allKeys = extraHeaders.AllKeys;
			foreach (string name in allKeys)
			{
				sPHttpWebClient.Headers.Add(name, extraHeaders[name]);
			}
		}
		sPHttpWebClient.Headers.Add("x-ms-client-principal-id", empty);
		if (!string.IsNullOrEmpty(userOID))
		{
			ULS.SendTraceTag(19531462u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: using passed in userOID" + userOID);
			sPHttpWebClient.Headers.Add("x-ms-client-object-id", userOID);
		}
		ULS.SendTraceTag(19531463u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "InitializeWebClient: end");
		return sPHttpWebClient;
	}

	private static string GetEndpoint(int endpoint)
	{
		string text = null;
		if (endpoint < 0 || endpoint >= 10)
		{
			ULS.SendTraceTag(19531464u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: endpoint index out of range");
			return string.Empty;
		}
		int num;
		if (SPContext.Current == null || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.PowerAppsAndAndProcessSimpleTestEnvironment))
		{
			ULS.SendTraceTag(19531465u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using TIP1");
			num = 1;
		}
		else
		{
			ULS.SendTraceTag(19531466u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using TIP0");
			num = 0;
		}
		ULS.SendTraceTag(19531469u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetEndpoint: using endpoint {0}, environment {1}", endpoint, num);
		return RP_ENDPOINTS[endpoint, num];
	}

	private static void SyncFlowInfo(SyncResult syncResult, SPList list, string flowEndpoint, GetInfoMethod httpMethod = GetInfoMethod.GET)
	{
		bool flag = SPKillSwitch.IsActivated(SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch");
		bool flag2 = SPKillSwitch.IsActivated(ExtraRPHeadersKillSwitchId, "12/7/2016", "Send additional headers to the ResourceProvider");
		ULS.SendTraceTag(20309700u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: start");
		string objectId = SPIdentityContext.Current.ObjectId;
		if (!string.IsNullOrEmpty(objectId))
		{
			ULS.SendTraceTag(20309701u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully obtained from identity context: {0}", objectId);
			if (!flag)
			{
				if (!flag2)
				{
					NameValueCollection nameValueCollection = new NameValueCollection();
					nameValueCollection["x-ms-client-scope"] = "Flows.Manage.All";
					GetInfo(syncResult, list, flowEndpoint, httpMethod, objectId, nameValueCollection);
				}
				else
				{
					GetInfo(syncResult, list, flowEndpoint, httpMethod, objectId);
				}
			}
			else
			{
				GetInfo(syncResult, list, flowEndpoint, GetInfoMethod.GET, objectId);
			}
		}
		else
		{
			ULS.SendTraceTag(20309702u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: Could not obtain OID from identity context, falling back to UPN translation.");
			SyncFlowInfoWithUPNTranslation(syncResult, list, flowEndpoint, httpMethod);
		}
		ULS.SendTraceTag(20309703u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: end");
	}

	private static void SyncFlowInfoWithUPNTranslation(SyncResult syncResult, SPList list, string flowEndpoint, GetInfoMethod httpMethod = GetInfoMethod.GET)
	{
		ULS.SendTraceTag(19531470u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: start");
		string endpoint = GetEndpoint(2);
		ULS.SendTraceTag(19531471u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: getting current user's OID");
		SyncResult syncResult2 = new SyncResult();
		GetInfo(syncResult2, list, endpoint, GetInfoMethod.POST);
		if (syncResult2.SyncStatus == SyncCodes.Success)
		{
			ULS.SendTraceTag(19531472u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID call completed successfully. Analyzing the results.");
			if (!string.IsNullOrEmpty(syncResult2.SyncData))
			{
				ULS.SendTraceTag(19531473u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: obtained data about the current user's OID. Parsing it.");
				string syncData = syncResult2.SyncData;
				string text = ParseOID(syncData);
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(19531474u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully parsed");
					GetInfo(syncResult, list, flowEndpoint, httpMethod, text);
					ULS.SendTraceTag(19531475u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID successfully parsed");
				}
				else
				{
					ULS.SendTraceTag(19531476u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID data could not be parsed.");
					syncResult.SyncData = null;
					syncResult.SyncStatus = SyncCodes.UnexpectedError;
				}
			}
			else
			{
				ULS.SendTraceTag(19531477u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: OID data missing.");
				syncResult.SyncData = null;
				syncResult.SyncStatus = SyncCodes.UnexpectedError;
			}
		}
		else
		{
			ULS.SendTraceTag(19531478u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: could not obtain current user's OID.");
			syncResult.SyncData = null;
			syncResult.SyncStatus = syncResult2.SyncStatus;
		}
		ULS.SendTraceTag(19531479u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "SyncFlowInfo: end");
	}

	private static void GetInfo(SyncResult syncResult, SPList list, string endpoint, GetInfoMethod method, string userOID = "", NameValueCollection extraHeaders = null, string jsonData = "")
	{
		ULS.SendTraceTag(19531480u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: start");
		try
		{
			SPHttpWebClient sPHttpWebClient = InitializeWebClient(list, userOID, extraHeaders);
			ULS.SendTraceTag(19531481u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: web client initialized");
			if (!SPKillSwitch.IsActivated(SyncCallbackKillSwitchId, "11/8/2016", "SyncCallbackKillSwitch"))
			{
				ULS.SendTraceTag(20714591u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: requesting endpoint {0}", endpoint);
			}
			switch (method)
			{
			case GetInfoMethod.GET:
			{
				ULS.SendTraceTag(19531482u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: calling GET on the endpoint");
				using (Stream stream = sPHttpWebClient.OpenRead(endpoint))
				{
					ULS.SendTraceTag(19531483u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: opened connection to the endpoint");
					using StreamReader streamReader = new StreamReader(stream);
					ULS.SendTraceTag(19531484u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: starting to read data");
					string syncData3 = streamReader.ReadToEnd();
					ULS.SendTraceTag(19531485u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: data read successful");
					syncResult.SyncData = syncData3;
					syncResult.SyncStatus = SyncCodes.Success;
				}
				break;
			}
			case GetInfoMethod.POST:
			{
				ULS.SendTraceTag(19531486u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: calling POST on the endpoint");
				string syncData2 = sPHttpWebClient.UploadString(endpoint, jsonData);
				syncResult.SyncData = syncData2;
				syncResult.SyncStatus = SyncCodes.Success;
				break;
			}
			case GetInfoMethod.DELETE:
			{
				ULS.SendTraceTag(23652437u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "GetInfo: calling DELETE on the endpoint");
				string syncData = sPHttpWebClient.UploadString(endpoint, "DELETE", jsonData);
				syncResult.SyncData = syncData;
				syncResult.SyncStatus = SyncCodes.Success;
				break;
			}
			default:
				ULS.SendTraceTag(19531487u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: unknown GetInfoMethod" + method);
				syncResult.SyncData = string.Empty;
				syncResult.SyncStatus = SyncCodes.UnexpectedError;
				break;
			}
		}
		catch (WebException ex)
		{
			ULS.SendExceptionTag(19531488u, ULSCat.msoulscat_WSS_General, ex);
			syncResult.SyncData = null;
			bool flag = false;
			if (ex.Status == WebExceptionStatus.Timeout)
			{
				ULS.SendTraceTag(19531489u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: timeout");
				flag = true;
				syncResult.SyncStatus = SyncCodes.TimeOut;
			}
			else if (ex.Status == WebExceptionStatus.ProtocolError && ex.Response is HttpWebResponse httpWebResponse)
			{
				switch (httpWebResponse.StatusCode)
				{
				case HttpStatusCode.BadRequest:
					ULS.SendTraceTag(22873626u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: bad request sent");
					syncResult.SyncStatus = SyncCodes.BadRequest;
					ULS.SendTraceTag(23942535u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Status code BadRequest(400)");
					flag = true;
					break;
				case HttpStatusCode.Forbidden:
					ULS.SendTraceTag(19531490u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: forbidden");
					syncResult.SyncStatus = SyncCodes.Forbidden;
					flag = true;
					break;
				case HttpStatusCode.NotFound:
					ULS.SendTraceTag(19531491u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: not found");
					syncResult.SyncStatus = SyncCodes.NotFound;
					flag = true;
					break;
				default:
					ULS.SendTraceTag(19531520u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: unexpected protocol error");
					flag = false;
					break;
				}
				using StreamReader streamReader2 = new StreamReader(httpWebResponse.GetResponseStream());
				string text = streamReader2.ReadToEnd();
				if (httpWebResponse.StatusCode == HttpStatusCode.BadRequest)
				{
					syncResult.SyncData = text;
				}
				ULS.SendTraceTag(23942536u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetInfo: Error esponse from endpoint:", text);
			}
			if (!flag)
			{
				ULS.SendTraceTag(19531521u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: generic web exception");
				syncResult.SyncStatus = SyncCodes.UnexpectedError;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendExceptionTag(19531522u, ULSCat.msoulscat_WSS_General, ex2);
			syncResult.SyncData = null;
			syncResult.SyncStatus = SyncCodes.UnexpectedError;
		}
		ULS.SendTraceTag(19531523u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetInfo: end");
	}

	private static string ParseOID(string json)
	{
		string text = null;
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		UserDetails userDetails = javaScriptSerializer.Deserialize<UserDetails>(json);
		return userDetails.objectId;
	}

	private static void ConvertSyncResultToAppSyncResult(SyncResult result, SPVisualizationAppSynchronizationResult externalResult)
	{
		externalResult.SynchronizationData = null;
		SPVisualizationAppSynchronizationStatus sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.UnexpectedError;
		switch (result.SyncStatus)
		{
		case SyncCodes.Success:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.Success;
			externalResult.SynchronizationData = result.SyncData;
			break;
		case SyncCodes.BadRequest:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.BadRequest;
			externalResult.SynchronizationData = result.SyncData;
			break;
		case SyncCodes.NotFound:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.NotFound;
			break;
		case SyncCodes.Forbidden:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.Forbidden;
			break;
		case SyncCodes.TimeOut:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.TimeOut;
			break;
		case SyncCodes.UnexpectedError:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.UnexpectedError;
			break;
		default:
			sPVisualizationAppSynchronizationStatus = SPVisualizationAppSynchronizationStatus.UnexpectedError;
			break;
		}
		externalResult.SynchronizationStatus = sPVisualizationAppSynchronizationStatus;
	}

	private static void ConvertSyncResultToFlowSyncResult(SyncResult result, SPFlowSynchronizationResult externalResult)
	{
		externalResult.SynchronizationData = null;
		SPFlowSynchronizationStatus sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.UnexpectedError;
		switch (result.SyncStatus)
		{
		case SyncCodes.Success:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.Success;
			externalResult.SynchronizationData = result.SyncData;
			break;
		case SyncCodes.NotFound:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.NotFound;
			break;
		case SyncCodes.Forbidden:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.Forbidden;
			break;
		case SyncCodes.TimeOut:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.TimeOut;
			break;
		case SyncCodes.UnexpectedError:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.UnexpectedError;
			break;
		default:
			sPFlowSynchronizationStatus = SPFlowSynchronizationStatus.UnexpectedError;
			break;
		}
		externalResult.SynchronizationStatus = sPFlowSynchronizationStatus;
	}
}
