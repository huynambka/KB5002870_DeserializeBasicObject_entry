using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Text;
using System.Web.UI;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;

public class ManageSSSvcApplication : SSSAdminBasePage, IPostBackEventHandler
{
	protected PageLevelError pageLevelError;

	protected TargetApplicationsSection TargetApplicationsSection;

	private Dictionary<string, NGenWrapper<bool>> ribbonCommandsForSSSvc;

	private string proxyName;

	private bool IsMasterSecretKeyGenerated;

	protected string ProxyName
	{
		get
		{
			if (string.IsNullOrEmpty(proxyName) && (SPPersistedObject)null != (SPPersistedObject)(object)base.CurrentProxy)
			{
				proxyName = SPHttpUtility.HtmlEncode(((SPPersistedObject)base.CurrentProxy).Name);
			}
			return proxyName;
		}
	}

	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnInit(EventArgs e)
	{
		((Page)(object)this).OnInit(e);
		ribbonCommandsForSSSvc = SSSAdminHelper.PopulateRibbonCommands();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((Control)(object)this).OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current != null)
		{
			SSSAdminHelper.InitializeRibbon(current, ((Control)(object)this).Page);
			SSSAdminHelper.SetRibbonClientData(((Control)(object)this).Page, ribbonCommandsForSSSvc, IsPartitioned: false, base.ServiceAppId);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		TargetApplicationsSection.CurrentProxy = base.CurrentProxy;
		if (!((Control)(object)this).Page.IsPostBack)
		{
			TargetApplicationsSection.ServiceAppId = base.ServiceAppId;
			TargetApplicationsSection.IsTenantAdmin = false;
		}
		InitializeGridView();
		RegisterPopupPageScript();
	}

	private void InitializeGridView()
	{
		//IL_0185: Expected O, but got Unknown
		//IL_0312: Expected O, but got Unknown
		try
		{
			string errorText;
			PrerequisiteStatus prerequisiteStatus = SSSAdminHelper.EnsurePrerequisite(base.CurrentProxy, out errorText);
			IsMasterSecretKeyGenerated = prerequisiteStatus != PrerequisiteStatus.noMasterkey;
			if (prerequisiteStatus == PrerequisiteStatus.noMasterkey)
			{
				pageLevelError.ErrorText = errorText;
				ConfigureRibbonButtons(RibbonConfigurationType.NeedToGenerateOrRefreshKey);
				return;
			}
			if (base.IsPartitioned)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Verbose, "Current secure store service application {0} is partitioned and it is accessed in central admin.", base.ServiceAppId);
				pageLevelError.ErrorText = SPHttpUtility.NoEncode(Resources.ResourceManager.GetString("SSSAdmin_ServiceAppIsPartitoned", CultureInfo.CurrentUICulture));
				ConfigureRibbonButtons(RibbonConfigurationType.NeedToGenerateOrRefreshKey);
				return;
			}
			IList<TargetApplication> applications;
			try
			{
				applications = base.CurrentProxy.GetApplications();
				TargetApplicationsSection.TargetApplications = applications;
			}
			catch (SecurityAccessDeniedException)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Access to Secure Store Service Application {0} was denied.", new object[1] { base.ServiceAppId }));
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_SecurityAccessDenied", CultureInfo.CurrentUICulture);
				ConfigureRibbonButtons(RibbonConfigurationType.NeedToGenerateOrRefreshKey);
				return;
			}
			catch (CommunicationException ex2)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex2.ToString());
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
				ConfigureRibbonButtons(RibbonConfigurationType.NeedToGenerateOrRefreshKey);
				return;
			}
			if (applications.Count > 0)
			{
				ConfigureRibbonButtons(RibbonConfigurationType.HasItem);
			}
			else
			{
				ConfigureRibbonButtons(RibbonConfigurationType.HasNoItem);
			}
		}
		catch (SecureStoreException ex3)
		{
			SecureStoreException ex4 = ex3;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Cannot get Secure Store Service Application {0}.", new object[1] { base.ServiceAppId }));
			pageLevelError.ErrorText = ((Exception)(object)ex4).Message;
			ConfigureRibbonButtons(RibbonConfigurationType.EnableGenerateAndRefreshKey);
		}
		catch (SecurityNegotiationException ex5)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex5.Message);
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (FaultException ex6)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex6.Message);
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (CommunicationException ex7)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex7.ToString());
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture);
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
		catch (WebException ex8)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex8.Message);
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture);
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
		catch (SPException ex9)
		{
			SPException ex10 = ex9;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ((Exception)(object)ex10).Message);
			pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding", CultureInfo.CurrentUICulture);
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
	}

	private void ConfigureRibbonButtons(RibbonConfigurationType configType)
	{
		if (ribbonCommandsForSSSvc == null)
		{
			throw new ArgumentException("ribbonCommandsForSSSvc");
		}
		switch (configType)
		{
		case RibbonConfigurationType.DisableAll:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = false;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcDeleteApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcEditApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcManageKey"] = false;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = false;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = false;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = false;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = false;
			break;
		case RibbonConfigurationType.HasItem:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = true;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = true;
			ribbonCommandsForSSSvc["SSSvcDeleteApplication"] = true;
			ribbonCommandsForSSSvc["SSSvcEditApplication"] = true;
			ribbonCommandsForSSSvc["SSSvcManageKey"] = true;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = true;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = true;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = true;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = true;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = true;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = true;
			break;
		case RibbonConfigurationType.HasNoItem:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = true;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = true;
			ribbonCommandsForSSSvc["SSSvcDeleteApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcEditApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcManageKey"] = true;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = true;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = true;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = false;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = false;
			break;
		case RibbonConfigurationType.NeedToGenerateOrRefreshKey:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = false;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcDeleteApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcEditApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcManageKey"] = true;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = true;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = IsMasterSecretKeyGenerated;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = false;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = false;
			break;
		case RibbonConfigurationType.EnableGenerateAndRefreshKey:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = false;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcDeleteApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcEditApplication"] = false;
			ribbonCommandsForSSSvc["SSSvcManageKey"] = true;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = true;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = true;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = false;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = false;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = false;
			break;
		}
	}

	private void RegisterPopupPageScript()
	{
		StringBuilder stringBuilder = new StringBuilder(200);
		stringBuilder.Append("\r\n                <script language=\"javascript\">");
		stringBuilder.Append("\r\n                //<![CDATA[\r\n                function PopUpChangeDBKeyPage()\r\n                {\r\n                    isFromRibbon = true;\r\n                    SP.UI.ModalDialog.commonModalDialogOpen(\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("ChangeDBKey.aspx?AppId=" + base.ServiceAppId));
		stringBuilder.Append("&scenarioid=changesssvckey\", SP.UI.$create_DialogOptions(), dialogCallback, null);\r\n                }\r\n\r\n                function RefreshKey()\r\n                {\r\n                    isFromRibbon = true;\r\n                    SP.UI.ModalDialog.commonModalDialogOpen(\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("ChangeDBKey.aspx?AppId="));
		stringBuilder.Append(base.ServiceAppId);
		stringBuilder.Append("&scenarioid=changesssvckey&");
		stringBuilder.Append("Mode");
		stringBuilder.Append("=");
		stringBuilder.Append(1.ToString(CultureInfo.InvariantCulture));
		stringBuilder.Append("\", SP.UI.$create_DialogOptions(), dialogCallback, null);\r\n                }");
		stringBuilder.Append("\r\n                //]]>\r\n                </script>\r\n            ");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__popupManageKeyPage", stringBuilder.ToString());
	}

	public void RaisePostBackEvent(string appIds)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		if (!SPUtility.ValidateFormDigest())
		{
			return;
		}
		if (string.IsNullOrEmpty(appIds))
		{
			throw new ArgumentNullException("appIds");
		}
		try
		{
			SPLongOperation val = new SPLongOperation((Page)(object)this);
			try
			{
				val.Begin();
				if (TargetApplicationsSection.DeleteTargetApplications(appIds, out var text))
				{
					val.End("ManageSSSvcApplication.aspx?AppId=" + base.ServiceAppId);
				}
				else
				{
					((GlobalAdminPageBase)this).RedirectToErrorPage(text);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (CommunicationException ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application {0}. Error message: {1}.", base.ServiceAppId, ex.ToString());
			((GlobalAdminPageBase)this).RedirectToErrorPage(Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding"));
		}
	}
}
