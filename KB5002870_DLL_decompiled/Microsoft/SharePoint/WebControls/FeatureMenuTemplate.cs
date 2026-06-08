using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class FeatureMenuTemplate : MenuTemplate
{
	private const string c_CommandUIRibbonCustom = "CommandUI.Ribbon.Custom";

	private string m_location = string.Empty;

	private string m_groupId = string.Empty;

	private string m_listTemplateId = string.Empty;

	private SPContext m_renderContext;

	private string m_featureScope;

	public string Location
	{
		get
		{
			return m_location;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_location = value;
			ViewState["Location"] = value;
		}
	}

	public string GroupId
	{
		get
		{
			return m_groupId;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_groupId = value;
			ViewState["GroupId"] = value;
		}
	}

	public string ListTemplateId
	{
		get
		{
			return m_listTemplateId;
		}
		set
		{
			if (value == null)
			{
				value = string.Empty;
			}
			m_listTemplateId = value;
			ViewState["ListTemplateId"] = value;
		}
	}

	internal SPContext RenderContext
	{
		get
		{
			if (m_renderContext == null)
			{
				TemplateBasedControl parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
				if (parentTemplateBasedControl != null)
				{
					m_renderContext = parentTemplateBasedControl.RenderContext;
				}
				else
				{
					m_renderContext = SPContext.Current;
				}
			}
			return m_renderContext;
		}
	}

	public string FeatureScope
	{
		get
		{
			return m_featureScope;
		}
		set
		{
			m_featureScope = value;
			ViewState["FeatureScope"] = value;
		}
	}

	public event EventHandler<AddMenuItemEventArgs> AddMenuItem;

	protected virtual void OnAddMenuItem(AddMenuItemEventArgs e)
	{
		if (this.AddMenuItem != null)
		{
			this.AddMenuItem(this, e);
		}
	}

	internal static bool ActionMatchesList(SPCustomActionElement action, SPList list, string listTemplateId)
	{
		bool flag = action.RegistrationType == null || action.RegistrationId == null || string.IsNullOrEmpty(listTemplateId) || (SPUtility.StsCompareStrings(action.RegistrationType, "List") && SPUtility.StsCompareStrings(action.RegistrationId, listTemplateId));
		if (!flag && action.RegistrationType != null && action.RegistrationId != null && list != null && list.HasListScopedUserCustomActions && SPUtility.StsCompareStrings(action.RegistrationType, "List") && SPUtility.StsCompareStrings(action.RegistrationId, list.InternalName))
		{
			flag = true;
		}
		return flag;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadViewState(object savedState)
	{
		base.LoadViewState(savedState);
		m_location = ViewState["Location"] as string;
		if (m_location == null)
		{
			m_location = string.Empty;
		}
		m_groupId = ViewState["GroupId"] as string;
		if (m_groupId == null)
		{
			m_groupId = string.Empty;
		}
		m_listTemplateId = ViewState["ListTemplateId"] as string;
		if (m_listTemplateId == null)
		{
			m_listTemplateId = string.Empty;
		}
		m_featureScope = ViewState["FeatureScope"] as string;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		if (string.IsNullOrEmpty(Location) || string.IsNullOrEmpty(GroupId))
		{
			return;
		}
		SPWeb web = RenderContext.Web;
		SPList list = RenderContext.List;
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPCustomActionElement> customMenuItemActions = availableProvider.GetCustomMenuItemActions(web, list, Location);
		if (web.UIVersion > 3 && (GroupId == "NewMenu" || GroupId == "UploadMenu" || GroupId == "ActionsMenu" || GroupId == "SettingsMenu"))
		{
			List<SPCustomActionElement> customMenuItemActions2 = availableProvider.GetCustomMenuItemActions(web, list, "CommandUI.Ribbon.Custom");
			foreach (SPCustomActionElement item in customMenuItemActions2)
			{
				customMenuItemActions.Add(item);
			}
		}
		if (customMenuItemActions.Count <= 0)
		{
			return;
		}
		foreach (SPCustomActionElement item2 in customMenuItemActions)
		{
			if ((item2.Location == "CommandUI.Ribbon.Custom" && !string.IsNullOrEmpty(item2.GroupId)) || (item2.Location != "CommandUI.Ribbon.Custom" && item2.GroupId != GroupId) || !ActionMatchesList(item2, list, ListTemplateId))
			{
				continue;
			}
			if (item2.ControlSrc != null || item2.ControlAssembly != null || item2.ControlClass != null)
			{
				Control control = null;
				try
				{
					control = item2.BuildCustomControl(Page);
				}
				catch (Exception ex)
				{
					string text = SPResource.GetString("FailedToCreateCustomControlForMenu", item2.Id, item2.FeatureDefinition.DisplayName, item2.FeatureDefinition.Id, item2.ControlSrc, item2.ControlAssembly, item2.ControlClass, ex.ToString());
					ULS.SendTraceTag(943224624u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "{0}", text);
				}
				if (control != null)
				{
					Controls.Add(control);
				}
				continue;
			}
			if (item2.Location != "CommandUI.Ribbon.Custom")
			{
				MenuItemTemplate menuItemTemplate = new MenuItemTemplate();
				menuItemTemplate.Description = item2.Description;
				menuItemTemplate.ClientOnClickNavigateUrl = SPCustomActionElement.ServerRelativeUrlFromTokenizedUrl(item2.UrlAction, web, list, null);
				menuItemTemplate.Text = item2.Title;
				menuItemTemplate.Sequence = item2.Sequence;
				menuItemTemplate.MenuGroupId = item2.MenuGroupId;
				menuItemTemplate.ImageUrl = item2.ServerRelativeImageUrl;
				OnAddMenuItem(new AddMenuItemEventArgs(menuItemTemplate));
				if (menuItemTemplate.Visible)
				{
					Controls.Add(menuItemTemplate);
				}
			}
			if (item2.Location != "Microsoft.SharePoint.StandardMenu" || item2.GroupId != "ViewSelectorMenu")
			{
				AddCustomActionToRibbon(web, list, item2);
			}
		}
	}

	private void AddCustomActionToRibbon(SPWeb web, SPList list, SPCustomActionElement customAction)
	{
		if (ToolBarMenuButton.GetParentViewToolBar(this) != null)
		{
			WebPart parentWebPart = ToolBarMenuButton.GetParentWebPart(this);
			customAction.RegisterWithRibbon(web, list, null, RenderContext, parentWebPart, Page, PAGETYPE.PAGE_VIEW);
		}
	}
}
