using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Security;
using System.Text;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

internal static class SSSAdminHelper
{
	internal static SecureStoreServiceApplication GetApplication(string ServiceAppId, out string errorMessage)
	{
		if (string.IsNullOrEmpty(ServiceAppId))
		{
			throw new ArgumentNullException("ServiceAppId");
		}
		SecureStoreService val = CheckSecureStoreServiceContext(out errorMessage);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)val)
		{
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_SecureStoreServiceNotInstalled", CultureInfo.CurrentUICulture);
			return null;
		}
		SecureStoreServiceApplication value = ((SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)val).Applications).GetValue<SecureStoreServiceApplication>(ServiceAppId);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SecureStoreServiceApplication {0} is not found.", new object[1] { ServiceAppId }));
			errorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ServiceAppNotFound", CultureInfo.CurrentUICulture), new object[1] { ServiceAppId }));
			return null;
		}
		return value;
	}

	internal static SecureStoreServiceApplication GetApplicationById(Guid appId)
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)(object)local == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Farm is unavailable.");
			return null;
		}
		SPPersistedObject obj = local.GetObject(appId);
		return (SecureStoreServiceApplication)(object)((obj is SecureStoreServiceApplication) ? obj : null);
	}

	internal static ArrayList ConstructPickerEntityList(IList<SecureStoreServiceClaim> claimList)
	{
		bool hasSystemClaim;
		return ConstructPickerEntityList(claimList, out hasSystemClaim);
	}

	internal static ArrayList ConstructPickerEntityList(IList<SecureStoreServiceClaim> claimList, out bool hasSystemClaim)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		hasSystemClaim = false;
		if (claimList == null)
		{
			throw new ArgumentNullException("claimList");
		}
		ArrayList arrayList = new ArrayList();
		foreach (SecureStoreServiceClaim claim in claimList)
		{
			if (SecureStoreServiceClaim.IsSystemClaim(claim))
			{
				hasSystemClaim = true;
				continue;
			}
			PickerEntity val = new PickerEntity();
			val.Key = claim.ClaimValue;
			val.Claim = new SPClaim(claim.ClaimType, claim.ClaimValue, "http://www.w3.org/2001/XMLSchema#string", claim.ClaimIssuer);
			arrayList.Add(val);
		}
		return arrayList;
	}

	internal static SecureStoreServiceApplicationProxy GetApplicationProxy(string ServiceAppProxyId, out string errorMessage)
	{
		if (string.IsNullOrEmpty(ServiceAppProxyId))
		{
			throw new ArgumentNullException("ServiceAppProxyId");
		}
		errorMessage = string.Empty;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "The farm is unavailable.");
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_FarmObjectNotAvailable", CultureInfo.CurrentUICulture);
			return null;
		}
		try
		{
			Guid guid = new Guid(ServiceAppProxyId);
			SPPersistedObject obj = local.GetObject(guid);
			SecureStoreServiceApplicationProxy val = (SecureStoreServiceApplicationProxy)(object)((obj is SecureStoreServiceApplicationProxy) ? obj : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Secure store service application proxy {0} was not found.", ServiceAppProxyId);
				errorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ProxyByIdNotFound", CultureInfo.CurrentUICulture), new object[1] { ServiceAppProxyId }));
			}
			return val;
		}
		catch (FormatException)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.CurrentUICulture, "Secure store service application proxy ID {0} is invalid.", new object[1] { ServiceAppProxyId }));
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_InvalidProxyId", CultureInfo.CurrentUICulture);
			return null;
		}
	}

	internal static void RegisterScriptToCloseDialog(Page page)
	{
		ScriptLink.RegisterScriptAfterUI(page, "SP.UI.Dialog.js", false, false);
		page.ClientScript.RegisterStartupScript(page.GetType(), "__closeCurrentDialog", "<script language=\"Javascript\">\r\n                    var closeCurrentDialog = function() \r\n                    { SP.UI.ModalDialog.commonModalDialogClose(1, null); } \r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');\r\n                </script>");
	}

	internal static PrerequisiteStatus EnsurePrerequisite(SecureStoreServiceApplicationProxy proxy, out string errorMessage)
	{
		errorMessage = string.Empty;
		if (!proxy.IsMasterSecretKeyPopulated())
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Master key was not populated while trying to set credentials.");
			errorMessage = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_NoMasterKeyPopulated"));
			return PrerequisiteStatus.noMasterkey;
		}
		return PrerequisiteStatus.fine;
	}

	internal static Dictionary<string, NGenWrapper<bool>> PopulateRibbonCommands()
	{
		Dictionary<string, NGenWrapper<bool>> dictionary = new Dictionary<string, NGenWrapper<bool>>();
		dictionary.Add("SSSvcNewApplication", true);
		dictionary.Add("SSSvcDeleteApplication", true);
		dictionary.Add("SSSvcEditApplication", true);
		dictionary.Add("SSSvcChangeKey", true);
		dictionary.Add("SSSvcRefreshKey", true);
		dictionary.Add("SSSvcSetCredentials", true);
		dictionary.Add("SSSvcSetPermissions", true);
		dictionary.Add("SSSvcAdminTab", true);
		dictionary.Add("SSSvcManageApplications", true);
		dictionary.Add("SSSvcManageKey", true);
		dictionary.Add("SSSvcManageCredentials", true);
		dictionary.Add("SSSvcManagePermissions", true);
		return dictionary;
	}

	internal static void InitializeRibbon(SPRibbon ribbon, Page currentPage)
	{
		if (ribbon == null)
		{
			throw new ArgumentNullException("ribbon");
		}
		if (currentPage == null)
		{
			throw new ArgumentNullException("currentPage");
		}
		((Ribbon)(object)ribbon).CommandUIVisible = true;
		((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.Read");
		((Ribbon)(object)ribbon).MakeTabAvailable("Ribbon.SSSvcAdmin");
		((Ribbon)(object)ribbon).InitialTabId = "Ribbon.SSSvcAdmin";
		((Ribbon)(object)ribbon).Minimized = false;
		ScriptLink.RegisterScriptAfterUI(currentPage, "SP.js", false, true);
		ScriptLink.RegisterScriptAfterUI(currentPage, "SP.Runtime.js", false, true);
		ScriptLink.RegisterScriptAfterUI(currentPage, "CUI.js", false, true);
		ScriptLink.RegisterScriptAfterUI(currentPage, "SP.Ribbon.js", false, true);
		ScriptLink.RegisterScriptAfterUI(currentPage, "SP.UI.SSSvcAdminPages.js", false, true);
		string script = "\r\n                <script type=\"text/javascript\">\r\n                //<![CDATA[\r\n                    function _initSSSvcAdmin()\r\n                    {{                        \r\n                        SP.UI.SSSvcAdminPages.SSSvcAdminPageComponent.registerWithPageManager();\r\n                    }}\r\n                    ExecuteOrDelayUntilScriptLoaded(_initSSSvcAdmin, \"SP.UI.SSSvcAdminPages.js\");\r\n                //]]>\r\n                </script>";
		currentPage.ClientScript.RegisterClientScriptBlock(typeof(SPRibbon), "Initialize", script, addScriptTags: false);
	}

	internal static void SetRibbonClientData(Page currentPage, Dictionary<string, NGenWrapper<bool>> ribbonCommandsForSSSvc, bool IsPartitioned, string serviceAppId)
	{
		if (ribbonCommandsForSSSvc == null)
		{
			throw new ArgumentNullException("ribbonCommandsForSSSvc");
		}
		if (currentPage == null)
		{
			throw new ArgumentNullException("currentPage");
		}
		StringBuilder stringBuilder = new StringBuilder("var SSSvcRibbonEnable = new Array(" + ribbonCommandsForSSSvc.Count + "); \r\n                      var SSSvcRibbonUrl = new Array(" + ribbonCommandsForSSSvc.Count + ");");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcNewApplication']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcNewApplication"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcDeleteApplication']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcDeleteApplication"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcEditApplication']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcEditApplication"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcChangeKey']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcChangeKey"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcRefreshKey']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcRefreshKey"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcSetCredentials']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcSetCredentials"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcSetPermissions']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcSetPermissions"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcAdminTab']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcAdminTab"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcManageApplications']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcManageApplications"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcManageKey']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcManageKey"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcManageCredentials']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcManageCredentials"]) + ";");
		stringBuilder.Append("SSSvcRibbonEnable['SSSvcManagePermissions']=" + ConvertBoolToStringForJavascript(ribbonCommandsForSSSvc["SSSvcManagePermissions"]) + ";");
		stringBuilder.Append("SSSvcRibbonUrl['SSSvcNewApplication']='");
		if (IsPartitioned)
		{
			stringBuilder.Append("TA_ManageTargetApplication.aspx");
		}
		else
		{
			stringBuilder.Append("ManageTargetApplicationInstance.aspx?scenarioid=managetargetapp&AppId=");
			stringBuilder.Append(serviceAppId);
		}
		stringBuilder.Append("';");
		currentPage.ClientScript.RegisterStartupScript(typeof(SPRibbon), "sssvcribbon", stringBuilder.ToString(), addScriptTags: true);
	}

	internal static List<TargetApplicationField> ConstructCredentialFields(DataTable fieldTable)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		List<TargetApplicationField> list = new List<TargetApplicationField>();
		Type typeFromHandle = typeof(SecureStoreCredentialType);
		try
		{
			foreach (DataRow row in fieldTable.Rows)
			{
				SecureStoreCredentialType val = (SecureStoreCredentialType)Enum.Parse(typeFromHandle, (string)row["Type"]);
				TargetApplicationField item = new TargetApplicationField((string)row["Name"], (bool)row["IsMasked"], val);
				list.Add(item);
			}
			return list;
		}
		catch (FormatException)
		{
			return null;
		}
	}

	internal static string ConvertApplicationTypeToLocString(TargetApplicationType type)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		string result = string.Empty;
		switch ((int)type)
		{
		case 1:
			result = Resources.ResourceManager.GetString("SSSAdmin_GroupType");
			break;
		case 5:
			result = Resources.ResourceManager.GetString("SSSAdmin_GroupRestrictedType");
			break;
		case 3:
			result = Resources.ResourceManager.GetString("SSSAdmin_GroupTicketType");
			break;
		case 0:
			result = Resources.ResourceManager.GetString("SSSAdmin_IndividualType");
			break;
		case 4:
			result = Resources.ResourceManager.GetString("SSSAdmin_IndividualRestrictedType");
			break;
		case 2:
			result = Resources.ResourceManager.GetString("SSSAdmin_IndividualTicketType");
			break;
		}
		return result;
	}

	internal static DataTable ConstructFieldTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Name", typeof(string));
		dataTable.Columns.Add("IsMasked", typeof(bool));
		dataTable.Columns.Add("Type", typeof(string));
		dataTable.Columns.Add("textBoxID", typeof(string));
		dataTable.Columns.Add("checkBoxID", typeof(string));
		dataTable.Columns.Add("selectControlID", typeof(string));
		dataTable.Columns.Add("ID", typeof(string));
		return dataTable;
	}

	internal static DataTable RenderBlankRows(int rowNumber)
	{
		DataTable dataTable = ConstructFieldTable();
		for (int i = 0; i < rowNumber; i++)
		{
			DataRow dataRow = dataTable.NewRow();
			dataRow["Name"] = string.Empty;
			dataRow["IsMasked"] = false;
			dataRow["textBoxID"] = "FieldName" + i;
			dataRow["checkBoxID"] = "IsMasked" + i;
			dataRow["ID"] = i;
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	internal static SecureStoreServiceApplicationProxy GetApplicationProxyByName(string ServiceAppProxyId, out string errorMessage)
	{
		if (string.IsNullOrEmpty(ServiceAppProxyId))
		{
			throw new ArgumentNullException("ServiceAppProxyId");
		}
		errorMessage = string.Empty;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "The farm is unavailable.");
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_FarmObjectNotAvailable", CultureInfo.CurrentUICulture);
			return null;
		}
		SecureStoreServiceProxy value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SecureStoreServiceProxy>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_SecureStoreServiceNotInstalled", CultureInfo.CurrentUICulture);
			return null;
		}
		SecureStoreServiceApplicationProxy value2 = ((SPPersistedObjectCollection<SPServiceApplicationProxy>)(object)((SPServiceProxy)value).ApplicationProxies).GetValue<SecureStoreServiceApplicationProxy>(ServiceAppProxyId);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value2)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "SecureStoreServiceApplicationProxy {0} is not found.", new object[1] { ServiceAppProxyId }));
			errorMessage = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, Resources.ResourceManager.GetString("SSSAdmin_ProxyNotFound", CultureInfo.CurrentUICulture), new object[1] { ServiceAppProxyId }));
		}
		return value2;
	}

	internal static SecureStoreCredential CreateCredential(string credVal, SecureStoreCredentialType credType)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		SecureString secureString = SecureStringHelper.MakeSecureString(credVal);
		return new SecureStoreCredential(secureString, credType);
	}

	internal static SecureStoreService CheckSecureStoreServiceContext(out string errorMessage)
	{
		errorMessage = string.Empty;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "The farm is unavailable.");
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_FarmObjectNotAvailable", CultureInfo.CurrentUICulture);
			return null;
		}
		SecureStoreService value = ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SecureStoreService>();
		if ((SPPersistedObject)null == (SPPersistedObject)(object)value)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "SecureStoreService is not installed");
			errorMessage = Resources.ResourceManager.GetString("SSSAdmin_SecureStoreServiceNotInstalled", CultureInfo.CurrentUICulture);
			return null;
		}
		return value;
	}

	internal static bool IsIndividualType(TargetApplicationType appType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)appType != 0 && (int)appType != 4)
		{
			return (int)appType == 2;
		}
		return true;
	}

	internal static bool IsTicketingType(TargetApplicationType appType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)appType != 2)
		{
			return (int)appType == 3;
		}
		return true;
	}

	internal static SecureStoreService GetService()
	{
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			return null;
		}
		return ((SPPersistedObjectCollection<SPService>)(object)local.Services).GetValue<SecureStoreService>();
	}

	internal static bool ValidateStringParameter(ref string para)
	{
		if (string.IsNullOrEmpty(para))
		{
			return false;
		}
		if (para.Trim().Length == 0)
		{
			return false;
		}
		para = para.Trim();
		return true;
	}

	internal static string[] SplitStringUsingComma(string source, StringSplitOptions option)
	{
		return source.Split(new char[1] { ',' }, option);
	}

	internal static OneTargetApplicationType GetApplicationTypeForUI(TargetApplicationType appType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		return (int)appType switch
		{
			2 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualTicketType", CultureInfo.CurrentUICulture), (TargetApplicationType)2), 
			4 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualRestrictedType", CultureInfo.CurrentUICulture), (TargetApplicationType)4), 
			0 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_IndividualType", CultureInfo.CurrentUICulture), (TargetApplicationType)0), 
			3 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupTicketType", CultureInfo.CurrentUICulture), (TargetApplicationType)3), 
			5 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupRestrictedType", CultureInfo.CurrentUICulture), (TargetApplicationType)5), 
			1 => new OneTargetApplicationType(Resources.ResourceManager.GetString("SSSAdmin_GroupType", CultureInfo.CurrentUICulture), (TargetApplicationType)1), 
			_ => null, 
		};
	}

	internal static void ULSLogNoContext(object item, string method)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "No context found in {0}.{1}", new object[2]
		{
			item.GetType().Name,
			method
		});
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, output);
	}

	internal static void ScenarioIdErrorHandler(object item, string method)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		ULSLogNoContext(item, method);
		throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_RequireScenarioId", CultureInfo.CurrentUICulture));
	}

	internal static string ConvertBoolToStringForJavascript(bool value)
	{
		if (value)
		{
			return "true";
		}
		return "false";
	}

	internal static bool CheckAtLeastOneServiceInstanceRunning()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)local)
		{
			foreach (SPServer item in (SPPersistedObjectCollection<SPServer>)(object)local.Servers)
			{
				if ((SPPersistedObject)(object)((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SecureStoreServiceInstance>() != (SPPersistedObject)null && (int)((SPPersistedObject)((SPPersistedObjectCollection<SPServiceInstance>)(object)item.ServiceInstances).GetValue<SecureStoreServiceInstance>()).Status == 0)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	internal static bool IsDefaultCredentialPage(Uri pageUrl, string targetAppId)
	{
		if (null == pageUrl)
		{
			throw new ArgumentNullException("pageUrl");
		}
		if (string.IsNullOrEmpty(targetAppId))
		{
			throw new ArgumentNullException("targetAppId");
		}
		try
		{
			Uri uri = GenerateDefaultCredentialPageUrl(targetAppId);
			return uri.Equals(pageUrl);
		}
		catch (UriFormatException)
		{
			return false;
		}
	}

	internal static Uri GenerateDefaultCredentialPageUrl(string targetAppId)
	{
		return new Uri(string.Format(CultureInfo.InvariantCulture, "/_layouts/SecureStoreSetCredentials.aspx?TargetAppId={0}", new object[1] { SPHttpUtility.UrlKeyValueEncode(targetAppId) }), UriKind.Relative);
	}

	[Conditional("DEBUG")]
	internal static void Enter(object item, string method)
	{
		string output = "Entering " + item.GetType().Name + "." + method;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, output);
	}

	[Conditional("DEBUG")]
	internal static void Leave(object item, string method)
	{
		string output = "Leaving " + item.GetType().Name + "." + method;
		ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, output);
	}
}
