using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageProperty : Control
{
	private string m_PageTitle;

	private string m_PageImageUrl;

	private string m_PageDescription;

	public string Title
	{
		get
		{
			return m_PageTitle;
		}
		set
		{
			m_PageTitle = value;
		}
	}

	public string ImageUrl
	{
		get
		{
			return m_PageImageUrl;
		}
		set
		{
			m_PageImageUrl = value;
		}
	}

	public string Description
	{
		get
		{
			return m_PageDescription;
		}
		set
		{
			m_PageDescription = value;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		if (Page is IPJWebPage iPJWebPage)
		{
			if (m_PageTitle != null)
			{
				iPJWebPage.PageTitle = m_PageTitle;
			}
			if (m_PageDescription != null)
			{
				iPJWebPage.PageDescription = m_PageDescription;
			}
		}
	}
}
