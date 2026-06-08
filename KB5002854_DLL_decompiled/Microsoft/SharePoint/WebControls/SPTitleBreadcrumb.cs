using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:SPTitleBreadcrumb runat=\"server\" />")]
public class SPTitleBreadcrumb : SiteMapPath
{
	private int m_defaultParentLevelsDisplayed;

	private int m_parentLevelsDisplayedInFolder = 1;

	private bool m_welcomePageUsesWebTitle = true;

	private string m_centralAdminSiteMapProvider = "";

	private bool? m_renderCurrentNodeAsLink = null;

	public int DefaultParentLevelsDisplayed
	{
		get
		{
			return m_defaultParentLevelsDisplayed;
		}
		set
		{
			m_defaultParentLevelsDisplayed = value;
		}
	}

	public int ParentLevelsDisplayedInFolder
	{
		get
		{
			return m_parentLevelsDisplayedInFolder;
		}
		set
		{
			m_parentLevelsDisplayedInFolder = value;
		}
	}

	public bool WelcomePageUsesWebTitle
	{
		get
		{
			return m_welcomePageUsesWebTitle;
		}
		set
		{
			m_welcomePageUsesWebTitle = value;
		}
	}

	public string CentralAdminSiteMapProvider
	{
		get
		{
			return m_centralAdminSiteMapProvider;
		}
		set
		{
			m_centralAdminSiteMapProvider = value;
		}
	}

	public override bool RenderCurrentNodeAsLink
	{
		get
		{
			if (m_renderCurrentNodeAsLink.HasValue)
			{
				return m_renderCurrentNodeAsLink.Value;
			}
			return base.RenderCurrentNodeAsLink;
		}
		set
		{
			m_renderCurrentNodeAsLink = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		ParentLevelsDisplayed = m_defaultParentLevelsDisplayed;
		if (SPContext.IsListViewOrListFormPageApproximately)
		{
			SPContext sPContext = (SPContext.Current.HasRemoteContext ? SPContext.Current.GetRemoteContext() : SPContext.Current);
			if (sPContext.RootFolderUrl != sPContext.List.RootFolderUrl)
			{
				ParentLevelsDisplayed = m_parentLevelsDisplayedInFolder;
			}
			else
			{
				ParentLevelsDisplayed = m_defaultParentLevelsDisplayed;
			}
		}
		else
		{
			if (!m_renderCurrentNodeAsLink.HasValue)
			{
				RenderCurrentNodeAsLink = false;
			}
			if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 3 && !string.IsNullOrEmpty(m_centralAdminSiteMapProvider))
			{
				SiteMapProvider = CentralAdminSiteMapProvider;
			}
		}
		base.OnLoad(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		using (new SPMonitoredScope("SPTitleBreadcrumb Control Render", TraceSeverity.Verbose, new SPSqlQueryCounter(), new SPRequestUsageCounter()))
		{
			if (m_welcomePageUsesWebTitle && SPContext.Current != null && SPContext.Current.IsWebWelcomePage)
			{
				writer.Write(SPHttpUtility.HtmlEncode(SPContext.Current.Web.Title));
			}
			else
			{
				base.Render(writer);
			}
		}
	}
}
