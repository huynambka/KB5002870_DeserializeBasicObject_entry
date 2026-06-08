using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[MdsCompliant(IsCompliant = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PublishingSiteActionsMenuCustomizer : WebControl
{
	private const string ConfigXmlFileName = "SiteAction";

	private XmlConsoleDataSource myDataSource;

	public PublishingSiteActionsMenuCustomizer()
	{
		if (!ConsoleVisibleUtilities.CanShowSiteActionsMenuItems)
		{
			Enabled = false;
			Visible = false;
			return;
		}
		base.Attributes.Add("ControlType", GetType().Name);
		myDataSource = new XmlConsoleDataSource();
		myDataSource.ConfigurationProvider = "SiteAction";
		myDataSource.IsBuiltInConfiguration = true;
	}

	internal void addChildrenRecursive(Control parentControl, IHierarchicalEnumerable myHE, ToolBarMenuButton siteActionMenu)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		bool flag = SPContext.Current.Web.UIVersion == 3;
		foreach (object item in myHE)
		{
			IHierarchyData hierarchyData = myHE.GetHierarchyData(item);
			PublishingMenuItem publishingMenuItem = new PublishingMenuItem(hierarchyData as ConsoleHierarchyData, item);
			if ((flag && publishingMenuItem.UIVersion == 4) || (!flag && publishingMenuItem.UIVersion == 3))
			{
				continue;
			}
			if (hierarchyData.HasChildren)
			{
				SubMenuTemplate val = new SubMenuTemplate();
				val.Text = publishingMenuItem.DisplayText;
				((Control)(object)val).ID = publishingMenuItem.ID;
				val.ImageUrl = publishingMenuItem.ImageUrl;
				val.Sequence = publishingMenuItem.Sequence;
				val.MenuGroupId = publishingMenuItem.MenuGroupId;
				val.Description = publishingMenuItem.Description;
				if (publishingMenuItem.Enabled)
				{
					addChildrenRecursive((Control)(object)val, hierarchyData.GetChildren(), siteActionMenu);
					parentControl.Controls.Add((Control)(object)val);
					continue;
				}
				MenuItemTemplate val2 = new MenuItemTemplate();
				val2.Text = publishingMenuItem.DisplayText;
				((Control)(object)val2).ID = publishingMenuItem.ID;
				val2.ImageUrl = publishingMenuItem.ImageUrl;
				val2.Description = publishingMenuItem.Description;
				val2.Sequence = publishingMenuItem.Sequence;
				val2.MenuGroupId = publishingMenuItem.MenuGroupId;
				parentControl.Controls.Add((Control)(object)val2);
				siteActionMenu.MenuControl.DisabledMenuItems.Add(val2);
				continue;
			}
			if (publishingMenuItem.IsSeparator)
			{
				MenuSeparatorTemplate val3 = new MenuSeparatorTemplate();
				val3.Sequence = publishingMenuItem.Sequence;
				parentControl.Controls.Add((Control)(object)val3);
				continue;
			}
			MenuItemTemplate val4;
			if (publishingMenuItem.ConfigMenu == ConfigMenuOptions.Add)
			{
				val4 = new MenuItemTemplate();
			}
			else
			{
				MenuItemTemplate val5 = siteActionMenu.GetMenuItem(publishingMenuItem.ChangedNodeID);
				if (val5 == null)
				{
					ConsoleUtilities.ShowError((Exception)new SPException(), new ConsoleError(Resources.GetFormattedString("SpecifiedActionIdDoesNotExistError", publishingMenuItem.ChangedNodeID)));
					val5 = new MenuItemTemplate();
				}
				if (publishingMenuItem.ConfigMenu == ConfigMenuOptions.Modify)
				{
					val4 = val5;
				}
				else
				{
					val4 = new MenuItemTemplate();
					((Control)(object)val4).Visible = true;
					((Control)(object)val5).Visible = false;
				}
			}
			if (publishingMenuItem.ConfigMenu != ConfigMenuOptions.Delete)
			{
				bool flag2 = publishingMenuItem.ConfigMenu == ConfigMenuOptions.Replace;
				if (flag2 || !string.IsNullOrEmpty(publishingMenuItem.DisplayText))
				{
					val4.Text = publishingMenuItem.DisplayText;
				}
				if (flag2 || !string.IsNullOrEmpty(publishingMenuItem.ID))
				{
					((Control)(object)val4).ID = publishingMenuItem.ID;
				}
				if (flag2 || !string.IsNullOrEmpty(publishingMenuItem.ImageUrl))
				{
					val4.ImageUrl = publishingMenuItem.ImageUrl;
				}
				if (flag2 || !string.IsNullOrEmpty(publishingMenuItem.Description))
				{
					val4.Description = publishingMenuItem.Description;
				}
				val4.Sequence = publishingMenuItem.Sequence;
				val4.MenuGroupId = publishingMenuItem.MenuGroupId;
				if (publishingMenuItem.ClientOnClickScript.Length != 0)
				{
					val4.ClientOnClickScript = publishingMenuItem.ClientOnClickScript;
				}
				else if (!string.IsNullOrEmpty(publishingMenuItem.NavigateUrl))
				{
					val4.ClientOnClickNavigateUrl = publishingMenuItem.NavigateUrl;
				}
				if (publishingMenuItem.ClientOnClickScript.ToUpperInvariant() == ConsoleUtilities.DeadLink.ToUpperInvariant())
				{
					publishingMenuItem.Enabled = false;
				}
				if (!publishingMenuItem.Enabled)
				{
					siteActionMenu.MenuControl.DisabledMenuItems.Add(val4);
				}
			}
			if (publishingMenuItem.ConfigMenu == ConfigMenuOptions.Add || publishingMenuItem.ConfigMenu == ConfigMenuOptions.Replace)
			{
				parentControl.Controls.Add((Control)(object)val4);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		if (Enabled)
		{
			ToolBarMenuButton menuControl = ToolBarMenuButton.GetMenuControl((Control)this);
			myDataSource.Page = ((Control)(object)menuControl).Page;
			Controls.Add(myDataSource);
			base.OnLoad(e);
			myDataSource.ForceInitLoad(e);
			if (Page.IsCallback)
			{
				OnPreRender(e);
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		if (!Enabled)
		{
			return;
		}
		if (myDataSource != null)
		{
			ToolBarMenuButton menuControl = ToolBarMenuButton.GetMenuControl((Control)this);
			if (menuControl == null)
			{
				ULS.SendTraceTag(926442346u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "WSS Site Action Menu was not populated with Publishing Actions, because the menu was not found: {0}", CommonUtilities.CurrentUri.AbsoluteUri);
			}
			HierarchicalDataSourceView hierarchicalView = myDataSource.GetHierarchicalView("");
			IHierarchicalEnumerable myHE = hierarchicalView.Select();
			addChildrenRecursive(this, myHE, menuControl);
		}
		base.OnPreRender(e);
	}
}
