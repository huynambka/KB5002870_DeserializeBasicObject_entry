using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Designer(typeof(SPNavigationManagerDesigner))]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPNavigationManager : Panel
{
	private const string m_strTreeView = "TreeView";

	private const string m_strQuickLaunch = "QuickLaunch";

	private const string m_strQuickLinksText = "QuickLinksText";

	private SPWeb m_web;

	private string m_ql;

	private string m_containedCtl;

	private bool m_forceVisible;

	public string QuickLaunchControlId
	{
		get
		{
			return m_ql;
		}
		set
		{
			m_ql = value;
		}
	}

	public string ContainedControl
	{
		get
		{
			return m_containedCtl;
		}
		set
		{
			m_containedCtl = value;
		}
	}

	public bool ForceVisible
	{
		get
		{
			return m_forceVisible;
		}
		set
		{
			m_forceVisible = value;
			Visible = CalculateVisible();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		m_web = SPContext.Current.Web;
		Visible = CalculateVisible();
	}

	internal bool CalculateVisible()
	{
		if (ForceVisible)
		{
			return true;
		}
		if (m_web == null)
		{
			m_web = SPContext.Current.Web;
		}
		if (ContainedControl == "TreeView")
		{
			return m_web.TreeViewEnabled;
		}
		if (ContainedControl == "QuickLaunch")
		{
			return m_web.QuickLaunchEnabled;
		}
		if (ContainedControl == "QuickLinksText")
		{
			if (m_web.UIVersion >= 4)
			{
				return m_web.QuickLaunchEnabled;
			}
			if (!m_web.QuickLaunchEnabled)
			{
				return m_web.TreeViewEnabled;
			}
			return true;
		}
		throw new SPException(SPResource.GetString("HierarchySpecifyContainedControl"));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (base.Site != null && base.Site.DesignMode && !CalculateVisible())
		{
			return;
		}
		if (m_web.HideSiteContentsLink)
		{
			HideSiteContentsLink();
		}
		bool flag = true;
		if (ContainedControl == "TreeView")
		{
			SPTreeView sPTreeView = (SPTreeView)FindControl("WebTreeViewV4");
			if (sPTreeView != null)
			{
				flag = sPTreeView.Visible;
			}
		}
		if (flag)
		{
			base.Render(writer);
		}
	}

	private void HideSiteContentsLink()
	{
		ContentPlaceHolder contentPlaceHolder = null;
		for (MasterPage master = Page.Master; master != null; master = master.Master)
		{
			if (master.FindControl("PlaceHolderLeftNavBar") is ContentPlaceHolder contentPlaceHolder2)
			{
				contentPlaceHolder = contentPlaceHolder2;
			}
		}
		if (contentPlaceHolder == null)
		{
			return;
		}
		ContentPlaceHolder contentPlaceHolder3 = (ContentPlaceHolder)contentPlaceHolder.FindControl("PlaceHolderQuickLaunchBottom");
		if (contentPlaceHolder3 != null)
		{
			SPLinkButton sPLinkButton = (SPLinkButton)contentPlaceHolder3.FindControl("idNavLinkViewAll");
			if (sPLinkButton != null)
			{
				sPLinkButton.Visible = false;
			}
		}
	}
}
