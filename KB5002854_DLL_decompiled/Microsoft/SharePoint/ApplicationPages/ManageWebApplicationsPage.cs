using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageWebApplicationsPage : GlobalAdminPageBase
{
	protected string VIcue;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		base.OnPreRender(e);
		VIcue = SPHttpUtility.HtmlEncode(AdminUtil.GetResource("webappsadm_selectioncontext"));
		SPRibbon current = SPRibbon.GetCurrent((Page)this);
		if (current != null)
		{
			((Ribbon)(object)current).CommandUIVisible = true;
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
			((Ribbon)(object)current).MakeTabAvailable("Ribbon.WebApp");
			((Ribbon)(object)current).InitialTabId = "Ribbon.WebApp";
			((Ribbon)(object)current).Minimized = false;
			SPRibbonScriptManager val = new SPRibbonScriptManager();
			List<IRibbonCommand> list = new List<IRibbonCommand>();
			bool admin = SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin();
			list.Add((IRibbonCommand)new SPRibbonCommand("WebAppTab"));
			list.Add((IRibbonCommand)new SPRibbonCommand("WebAppContributeGroup"));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_New", "extendvs.aspx", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.NoSelect | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Extend", "extendwebfarm.aspx?WebApplicationId=", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_DeleteTop", "DeleteWebApplication.aspx?WebApplicationId=", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Delete", "DeleteWebApplication.aspx?WebApplicationId=", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_DeleteIIS", "unextendvs.aspx?WebApplicationId=", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)new SPRibbonCommand("WebAppManageGroup"));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_SettingsTop", "vsgeneralsettings.aspx?type=gen&WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Settings", "vsgeneralsettings.aspx?type=gen&WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_ResourceThrottling", "vsgeneralsettings.aspx?type=res&WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Workflow", "workflowAdmin.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Outgoing", "VSEmail.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_OutgoingXms", "VSXms.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Features", "ManageWebAppFeatures.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Paths", "scprefix.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Connections", "ApplicationAssociationsDialog.aspx?Editable=false&ApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_SharePointDesigner", "SharePointDesignerAdmin.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)new SPRibbonCommand("WebAppSecurityGroup"));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_AuthProviders", "authenticationproviders.aspx?WebApplicationId=", WebApplicationNavigateOptions.Privileged | WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_SelfSite", "ConfigSSC.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.DisableForCentralAdmin | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_BlockedFiles", "BlockedFileType.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_UserPermissions", "vsmask.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.DisableForCentralAdmin | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_WebPart", "SPSecuritySettings.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)new SPRibbonCommand("WebAppPolicyGroup"));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_GeneralPolicy", "policy.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.DisableForCentralAdmin | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_Anonymous", "policyanon.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.DisableForCentralAdmin | WebApplicationNavigateOptions.ModalDialog, admin));
			list.Add((IRibbonCommand)(object)new WebApplicationNavigateCommand("WebApp_PermissionPolicy", "policyroles.aspx?WebApplicationId=", WebApplicationNavigateOptions.AppendSelectionIdParameter | WebApplicationNavigateOptions.DisableForCentralAdmin | WebApplicationNavigateOptions.ModalDialog, admin));
			val.RegisterGetCommandsFunction((Control)this, "getGlobalCommands", (IEnumerable<IRibbonCommand>)list);
			val.RegisterCommandEnabledFunction((Control)this, "commandEnabled", (IEnumerable<IRibbonCommand>)list);
			val.RegisterHandleCommandFunction((Control)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
			val.RegisterPageComponent((Control)this, "SP.UI.Admin.js", "/_layouts/SP.UI.Admin.js", "SP.UI.Admin.WebApplicationPageComponent");
		}
	}

	protected void WebApplicationsGridView_RowDataBound(object sender, GridViewRowEventArgs args)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SPFarm local = SPFarm.Local;
		if ((SPPersistedObject)null == (SPPersistedObject)(object)local)
		{
			throw new SPException(SPResource.GetString("NoFarmObject", new object[0]));
		}
		if (args != null && args.Row.RowType == DataControlRowType.DataRow && args.Row.DataItem is DataRowView dataRowView)
		{
			string text = "var fcheck;try{fcheck=typeof(SP.UI.Admin.WebApplicationPageComponent.onItemSelected);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.WebApplicationPageComponent.onItemSelected(this);}";
			string value = "var fcheck;try{fcheck=typeof(SP.UI.Admin.WebApplicationPageComponent.onKeyDown);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.WebApplicationPageComponent.onKeyDown(event, this);}";
			string value2 = "var fcheck;try{fcheck=typeof(SP.UI.Admin.WebApplicationPageComponent.onItemMouseOver);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.WebApplicationPageComponent.onItemMouseOver(this);}";
			string value3 = "var fcheck;try{fcheck=typeof(SP.UI.Admin.WebApplicationPageComponent.onItemMouseOut);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.WebApplicationPageComponent.onItemMouseOut(this);}";
			args.Row.Attributes.Add("onclick", "javascript:TableSelect(this);" + text);
			args.Row.Attributes.Add("onkeydown", value);
			args.Row.Attributes.Add("onmouseover", value2);
			args.Row.Attributes.Add("onmouseout", value3);
			string value4 = dataRowView["Id"] as string;
			if (!string.IsNullOrEmpty(value4))
			{
				args.Row.Attributes.Add("Id", value4);
			}
			string text2 = dataRowView["IsCentralAdmin"] as string;
			args.Row.Attributes.Add("IsCentralAdmin", WebApplicationNavigateCommand.ToClientScript(!string.IsNullOrEmpty(text2) && text2.Equals("1", StringComparison.OrdinalIgnoreCase)));
		}
	}
}
