using System;
using System.Collections.Generic;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.Office.SecureStoreService.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.SharePoint.ClientExtensions.SecureStoreAdministration;
using Microsoft.Office.SharePoint.ClientExtensions.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.Office.SharePoint.ClientExtensions.TenantSecureStoreAdministration;

public class ManageSSSvcApplication : SSSAdminBasePage, IPostBackEventHandler
{
	protected PageLevelError pageLevelError;

	protected Label pageLevelErrorLabel;

	protected TargetApplicationsSection TargetApplicationsSection;

	private Dictionary<string, NGenWrapper<bool>> ribbonCommandsForSSSvc;

	private string proxyName;

	protected Panel SSSRibbonHolder;

	protected string ProxyName
	{
		get
		{
			if (string.IsNullOrEmpty(proxyName))
			{
				try
				{
					if ((SPPersistedObject)null != (SPPersistedObject)(object)base.CurrentProxy)
					{
						proxyName = ((SPPersistedObject)base.CurrentProxy).Name;
					}
				}
				catch (SPException)
				{
					proxyName = string.Empty;
				}
			}
			return proxyName;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current == null && SSSRibbonHolder != null)
		{
			SPRibbon child = new SPRibbon();
			SSSRibbonHolder.Controls.Add((Control)(object)child);
			SPPageManager child2 = new SPPageManager();
			SSSRibbonHolder.Controls.Add((Control)(object)child2);
			current = SPRibbon.GetCurrent((Page)(object)this);
			if (current == null)
			{
				ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Ribbon couldn't be added to the current page.");
				return;
			}
		}
		ribbonCommandsForSSSvc = SSSAdminHelper.PopulateRibbonCommands();
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)(object)this);
		if (current != null)
		{
			SSSAdminHelper.InitializeRibbon(current, ((Control)(object)this).Page);
			((Ribbon)(object)current).TrimById("Ribbon.SSSvcAdmin.PermissionManagement");
			((Ribbon)(object)current).TrimById("Ribbon.SSSvcAdmin.KeyManagement");
			SSSAdminHelper.SetRibbonClientData(((Control)(object)this).Page, ribbonCommandsForSSSvc, IsPartitioned: true, null);
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00ad: Expected O, but got Unknown
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)SPOperationId.SPOTenantAdmin_V1_SecureStoreOnLoad), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPComponentId.SPOTenantAdmin), NullableEnum.op_Implicit((Enum)SPFeatureId.SPOTenantAdmin_V1), NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)null), false, (string)null, default(Guid), default(Guid));
		((QosEventBase)val).SetResult((QosErrorType)0, (string)null, 0, (string)null);
		SPLogger.LogEvent(val, SPLogLevel.Information, "OnLoad", "d:\\dbs\\el\\zlt\\dev\\lobiserver\\ClientExtensions\\TenantSSSvcAdminUI\\TA_ManageSSSvcApplication.aspx.cs", 178);
		try
		{
			base.OnLoad(e);
			if (!((Control)(object)this).Page.IsPostBack)
			{
				TargetApplicationsSection.IsTenantAdmin = true;
			}
			TargetApplicationsSection.CurrentProxy = base.CurrentProxy;
			InitializeGridView();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.High, "Error occured while getting the default Secure Store Application proxy. Error message: {0}.", ((Exception)(object)ex2).Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ((Exception)(object)ex2).Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ((Exception)(object)ex2).Message;
			}
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
	}

	private void InitializeGridView()
	{
		//IL_0078: Expected O, but got Unknown
		//IL_022e: Expected O, but got Unknown
		try
		{
			string errorMessage;
			PrerequisiteStatus prerequisiteStatus = SSSAdminHelper.EnsurePrerequisite(base.CurrentProxy, out errorMessage);
			if (prerequisiteStatus == PrerequisiteStatus.noMasterkey)
			{
				if (SPUtility.ContextCompatibilityLevel == 14)
				{
					pageLevelError.ErrorText = errorMessage;
				}
				else
				{
					pageLevelErrorLabel.Text = errorMessage;
				}
				ConfigureRibbonButtons(RibbonConfigurationType.NeedToGenerateOrRefreshKey);
				return;
			}
			IList<TargetApplication> applications = base.CurrentProxy.GetApplications();
			TargetApplicationsSection.TargetApplications = applications;
			if (applications.Count > 0)
			{
				ConfigureRibbonButtons(RibbonConfigurationType.HasItem);
			}
			else
			{
				ConfigureRibbonButtons(RibbonConfigurationType.HasNoItem);
			}
		}
		catch (SecureStoreException ex)
		{
			SecureStoreException ex2 = ex;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ((Exception)(object)ex2).Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ((Exception)(object)ex2).Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ((Exception)(object)ex2).Message;
			}
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
		catch (SecurityNegotiationException ex3)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ex3.Message);
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (FaultException ex4)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ex4.Message);
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		catch (CommunicationException ex5)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ex5.ToString());
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
		catch (WebException ex6)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ex6.Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			else
			{
				pageLevelErrorLabel.Text = Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding");
			}
			ConfigureRibbonButtons(RibbonConfigurationType.DisableAll);
		}
		catch (SPException ex7)
		{
			SPException ex8 = ex7;
			ULS.SendTraceTag(0u, ULSCat.msoulscat_SPS_SecureStoreService, ULSTraceLevel.Unexpected, "Error occured while managing Secure Store Application. Error message: {0}.", ((Exception)(object)ex8).Message);
			if (SPUtility.ContextCompatibilityLevel == 14)
			{
				pageLevelError.ErrorText = ((Exception)(object)ex8).Message;
			}
			else
			{
				pageLevelErrorLabel.Text = ((Exception)(object)ex8).Message;
			}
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
			ribbonCommandsForSSSvc["SSSvcManageKey"] = false;
			ribbonCommandsForSSSvc["SSSvcChangeKey"] = false;
			ribbonCommandsForSSSvc["SSSvcRefreshKey"] = false;
			ribbonCommandsForSSSvc["SSSvcManageCredentials"] = true;
			ribbonCommandsForSSSvc["SSSvcSetCredentials"] = true;
			ribbonCommandsForSSSvc["SSSvcManagePermissions"] = true;
			ribbonCommandsForSSSvc["SSSvcSetPermissions"] = false;
			break;
		case RibbonConfigurationType.HasNoItem:
			ribbonCommandsForSSSvc["SSSvcAdminTab"] = true;
			ribbonCommandsForSSSvc["SSSvcManageApplications"] = true;
			ribbonCommandsForSSSvc["SSSvcNewApplication"] = true;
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
		case RibbonConfigurationType.NeedToGenerateOrRefreshKey:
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
		}
	}

	public void RaisePostBackEvent(string appIds)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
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
				if (TargetApplicationsSection.DeleteTargetApplications(appIds, out var errorMessage))
				{
					val.End("TA_ManageSSSvcApplication.aspx");
					return;
				}
				throw new SPException(errorMessage);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (CommunicationException)
		{
			throw new SPException(Resources.ResourceManager.GetString("SSSAdmin_ServiceInstanceNotResponding"));
		}
	}
}
