using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebControls;
using Microsoft.Web.CommandUI;

namespace Microsoft.SharePoint.ApplicationPages;

public class ServiceApplicationsManagementPage : GlobalAdminPageBase
{
	protected override bool AccessibleByDelegatedAdminGroup => true;

	protected override void OnPreRender(EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Expected O, but got Unknown
		//IL_04a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b3: Expected O, but got Unknown
		//IL_04bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		SPFarm localOrThrow = SPFarm.LocalOrThrow;
		bool flag = localOrThrow.CurrentUserIsAdministrator();
		bool flag2 = flag && SPFarm.CurrentUserIsBoxAdministrator();
		base.OnPreRender(e);
		SPRibbon current = SPRibbon.GetCurrent((Page)this);
		if (current == null)
		{
			return;
		}
		((Ribbon)(object)current).CommandUIVisible = true;
		((Ribbon)(object)current).MakeTabAvailable("Ribbon.Read");
		((Ribbon)(object)current).MakeTabAvailable("Ribbon.SvcApp");
		((Ribbon)(object)current).InitialTabId = "Ribbon.SvcApp";
		((Ribbon)(object)current).Minimized = false;
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonCommand("SvcAppTab"));
		list.Add((IRibbonCommand)new SPRibbonCommand("SvcAppCreateGroup"));
		list.Add((IRibbonCommand)new SPRibbonCommand("SvcAppOperationsGroup"));
		list.Add((IRibbonCommand)new SPRibbonCommand("SvcAppSharingGroup"));
		list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Manage", "manage", null, ServiceApplicationNavigateOptions.None));
		if (flag)
		{
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Administrators", "admins", "/_admin/ServiceApplicationPermissions.aspx?PermissionType=AdministrationSecurity", ServiceApplicationNavigateOptions.AppendSelectionIdParameter | ServiceApplicationNavigateOptions.ModalDialog));
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Publish", "publish", "/_admin/ServiceApplicationPublish.aspx", ServiceApplicationNavigateOptions.AppendSelectionIdParameter | ServiceApplicationNavigateOptions.ModalDialog));
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Connect", null, "/_admin/ServiceApplicationConnect.aspx", ServiceApplicationNavigateOptions.ModalDialog));
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Permissions", "perms", null, ServiceApplicationNavigateOptions.ModalDialog));
		}
		if (flag2)
		{
			list.Add((IRibbonCommand)new SPRibbonCommand("SvcApp_New"));
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Delete", "delete", "/_admin/ServiceApplicationDelete.aspx", ServiceApplicationNavigateOptions.AppendSelectionIdParameter | ServiceApplicationNavigateOptions.ModalDialog));
			list.Add((IRibbonCommand)(object)new ServiceApplicationNavigateCommand("SvcApp_Properties", "edit", null, ServiceApplicationNavigateOptions.ModalDialog));
			SPRibbonMenu val2 = new SPRibbonMenu("Ribbon.SvcApp.Create.New.Menu");
			SPRibbonMenuSection val3 = new SPRibbonMenuSection();
			val2.Sections.Add(val3);
			int num = 0;
			foreach (SPService item in (SPPersistedObjectCollection<SPService>)(object)localOrThrow.Services)
			{
				try
				{
					IServiceAdministration val4 = (IServiceAdministration)(object)((item is IServiceAdministration) ? item : null);
					if (val4 == null)
					{
						continue;
					}
					Type[] applicationTypes = val4.GetApplicationTypes();
					foreach (Type type in applicationTypes)
					{
						SPPersistedTypeDescription applicationTypeDescription = val4.GetApplicationTypeDescription(type);
						if (applicationTypeDescription != null)
						{
							SPAdministrationLink createApplicationLink = val4.GetCreateApplicationLink(type);
							if (createApplicationLink != null && !string.IsNullOrEmpty(createApplicationLink.Url))
							{
								int num2 = ++num;
								string commandId = "SvcApp_New" + num2.ToString(CultureInfo.InvariantCulture);
								ServiceApplicationNavigateCommand serviceApplicationNavigateCommand = new ServiceApplicationNavigateCommand(commandId, null, createApplicationLink.Url, ServiceApplicationNavigateOptions.ModalDialog);
								val3.MenuItems.Add(new SPRibbonMenuItem(applicationTypeDescription.Name, (SPRibbonCommand)(object)serviceApplicationNavigateCommand, "/_layouts/images/ServiceApplication16.png"));
								list.Add((IRibbonCommand)(object)serviceApplicationNavigateCommand);
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1664643684u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add 'New' service application link for service '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
					{
						((SPPersistedObject)item).Name,
						((SPPersistedObject)item).Id,
						((object)item).GetType().FullName,
						ex.ToString()
					});
				}
			}
			val3.MenuItems.Sort();
			SPRibbonMenu val5 = new SPRibbonMenu("Ribbon.SvcApp.Create.Connect.Menu");
			SPRibbonMenuSection val6 = new SPRibbonMenuSection();
			val5.Sections.Add(val6);
			num = 0;
			foreach (SPServiceProxy item2 in (SPPersistedObjectCollection<SPServiceProxy>)(object)localOrThrow.ServiceProxies)
			{
				try
				{
					IServiceProxyAdministration val7 = (IServiceProxyAdministration)(object)((item2 is IServiceProxyAdministration) ? item2 : null);
					if (val7 == null)
					{
						continue;
					}
					Type[] proxyTypes = val7.GetProxyTypes();
					foreach (Type type2 in proxyTypes)
					{
						SPPersistedTypeDescription proxyTypeDescription = val7.GetProxyTypeDescription(type2);
						if (proxyTypeDescription != null)
						{
							SPAdministrationLink createProxyLink = val7.GetCreateProxyLink(type2);
							if (createProxyLink != null && !string.IsNullOrEmpty(createProxyLink.Url))
							{
								int num3 = ++num;
								string commandId2 = "SvcApp_Connect" + num3.ToString(CultureInfo.InvariantCulture);
								ServiceApplicationNavigateCommand serviceApplicationNavigateCommand2 = new ServiceApplicationNavigateCommand(commandId2, null, createProxyLink.Url, ServiceApplicationNavigateOptions.ModalDialog);
								val6.MenuItems.Add(new SPRibbonMenuItem(proxyTypeDescription.Name, (SPRibbonCommand)(object)serviceApplicationNavigateCommand2, "/_layouts/images/serviceapplication16.png"));
								list.Add((IRibbonCommand)(object)serviceApplicationNavigateCommand2);
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1664643685u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "Failed to add 'Connect' service application link for service proxy '{0}' ({1}) of type '{2}' (skipping). Exception: {3}", new object[4]
					{
						((SPPersistedObject)item2).Name,
						((SPPersistedObject)item2).Id,
						((object)item2).GetType().FullName,
						ex2.ToString()
					});
				}
			}
			val6.MenuItems.Sort();
			val.RegisterGetMenuXmlFunction((Control)this, "getNewMenuPopulationXml", (IRibbonMenu)(object)val2);
			val.RegisterGetMenuXmlFunction((Control)this, "getConnectMenuPopulationXml", (IRibbonMenu)(object)val5);
			list.Add((IRibbonCommand)new SPRibbonPopulateQueryCommand("SvcApp_PopulateNew", "getNewMenuPopulationXml"));
			list.Add((IRibbonCommand)new SPRibbonPopulateQueryCommand("SvcApp_PopulateConnect", "getConnectMenuPopulationXml"));
		}
		val.RegisterGetCommandsFunction((Control)this, "getGlobalCommands", (IEnumerable<IRibbonCommand>)list);
		val.RegisterCommandEnabledFunction((Control)this, "commandEnabled", (IEnumerable<IRibbonCommand>)list);
		val.RegisterHandleCommandFunction((Control)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		val.RegisterPageComponent((Control)this, "SP.UI.Admin.js", "/_layouts/SP.UI.Admin.js", "SP.UI.Admin.ServiceApplicationPageComponent");
	}

	protected void ServiceApplicationsGridView_RowDataBound(object sender, GridViewRowEventArgs args)
	{
		if (args.Row.RowType == DataControlRowType.DataRow && args.Row.DataItem is DataRowView dataRowView)
		{
			string value = "var fcheck;var retValue=true;try{fcheck=typeof(SP.UI.Admin.ServiceApplicationPageComponent.onItemSelected);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){retValue=SP.UI.Admin.ServiceApplicationPageComponent.onItemSelected(this);} return retValue;";
			string value2 = "var fcheck;var retValue=true;try{fcheck=typeof(SP.UI.Admin.ServiceApplicationPageComponent.onKeyDown);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){retValue=SP.UI.Admin.ServiceApplicationPageComponent.onKeyDown(event, this);} return retValue;";
			string value3 = "var fcheck;try{fcheck=typeof(SP.UI.Admin.ServiceApplicationPageComponent.onItemMouseOver);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.ServiceApplicationPageComponent.onItemMouseOver(this);}";
			string value4 = "var fcheck;try{fcheck=typeof(SP.UI.Admin.ServiceApplicationPageComponent.onItemMouseOut);}catch(e){fcheck='undefined';}if(fcheck != 'undefined'){SP.UI.Admin.ServiceApplicationPageComponent.onItemMouseOut(this);}";
			args.Row.Attributes.Add("onclick", value);
			args.Row.Attributes.Add("onkeydown", value2);
			args.Row.Attributes.Add("onmouseover", value3);
			args.Row.Attributes.Add("onmouseout", value4);
			if (dataRowView["Id"] is string value5)
			{
				args.Row.Attributes.Add("itemId", value5);
			}
			if (dataRowView["manage"] is string value6)
			{
				args.Row.Attributes.Add("manage", value6);
			}
			string text = dataRowView["delete"] as string;
			if (bool.TrueString == text)
			{
				args.Row.Attributes.Add("delete", null);
			}
			if (dataRowView["edit"] is string value7)
			{
				args.Row.Attributes.Add("edit", value7);
			}
			string text2 = dataRowView["publish"] as string;
			if (bool.TrueString == text2)
			{
				args.Row.Attributes.Add("publish", null);
			}
			string text3 = dataRowView["admins"] as string;
			if (bool.TrueString == text3)
			{
				args.Row.Attributes.Add("admins", null);
			}
			if (dataRowView["perms"] is string value8)
			{
				args.Row.Attributes.Add("perms", value8);
			}
		}
	}
}
