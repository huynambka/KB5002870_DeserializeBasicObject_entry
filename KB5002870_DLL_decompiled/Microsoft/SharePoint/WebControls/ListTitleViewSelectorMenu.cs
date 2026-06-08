using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ListTitleViewSelectorMenu : ViewSelectorMenu
{
	private SPWebPartManager m_wpManager;

	private ClusteredDirectionalSeparatorArrow m_separatorArrow;

	private bool m_wpSingle;

	private bool m_wpSingleInit;

	private bool m_wpDesign;

	private bool m_wpDesignInit;

	private bool SingleWebPartPresentOnPage
	{
		get
		{
			if (m_wpManager == null)
			{
				m_wpManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
			}
			if (!m_wpSingleInit && m_wpManager != null && m_wpManager.WebParts != null)
			{
				m_wpSingleInit = true;
				m_wpSingle = m_wpManager.WebParts.Count == 1;
			}
			return m_wpSingle;
		}
	}

	private bool PageInDesignMode
	{
		get
		{
			if (m_wpManager == null)
			{
				m_wpManager = WebPartManager.GetCurrentWebPartManager(Page) as SPWebPartManager;
			}
			if (!m_wpDesignInit && m_wpManager != null)
			{
				m_wpDesignInit = true;
				m_wpDesign = m_wpManager.InDesignMode;
			}
			return m_wpDesign;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!SingleWebPartPresentOnPage)
			{
				return false;
			}
			return base.Visible;
		}
	}

	public override string Text
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string text = base.Text;
			if (string.IsNullOrEmpty(text))
			{
				return SPResource.GetString("ViewSelectorDefaultText");
			}
			return text;
		}
	}

	protected override void SetMenuItemProperties()
	{
		base.SetMenuItemProperties();
		base.MenuControl.ID = "ListTitleViewSelectorMenu";
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
		m_separatorArrow.ClassName = "ms-ltviewselectormenuseparator";
		Controls.Add(m_separatorArrow);
		base.CreateChildControls();
		base.MenuControl.UseDivForMenu = false;
		base.MenuControl.ToolTip = SPResource.GetString("ViewSelectorDefaultTooltip");
		base.MenuControl.MenuFormat = MenuFormat.ArrowAlwaysVisibleWithAlternateHover;
		if (SPUtility.ContextCompatibilityLevel >= 15)
		{
			base.MenuControl.ArrowImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
			base.MenuControl.ArrowImageWidth = 7;
			base.MenuControl.ArrowImageHeight = 4;
			base.MenuControl.ArrowImageOffsetX = 0;
			base.MenuControl.ArrowImageOffsetY = 262;
			base.MenuControl.HoverArrowImageUrl = "/_layouts/15/images/fgimg.png?rev=43";
			base.MenuControl.HoverArrowImageWidth = 7;
			base.MenuControl.HoverArrowImageHeight = 4;
			base.MenuControl.HoverArrowImageOffsetX = 0;
			base.MenuControl.HoverArrowImageOffsetY = 266;
		}
		else
		{
			base.MenuControl.ArrowImageUrl = "/_layouts/images/fgimg.png";
			base.MenuControl.ArrowImageWidth = 7;
			base.MenuControl.ArrowImageHeight = 4;
			base.MenuControl.ArrowImageOffsetX = 0;
			base.MenuControl.ArrowImageOffsetY = 326;
			base.MenuControl.HoverArrowImageUrl = "/_layouts/images/fgimg.png";
			base.MenuControl.HoverArrowImageWidth = 7;
			base.MenuControl.HoverArrowImageHeight = 4;
			base.MenuControl.HoverArrowImageOffsetX = 0;
			base.MenuControl.HoverArrowImageOffsetY = 330;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (PageInDesignMode)
		{
			if (m_separatorArrow != null)
			{
				m_separatorArrow.RenderControl(output);
			}
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
			htmlGenericControl.Attributes.Add("class", "ms-ltviewselectormenutitle");
			htmlGenericControl.InnerText = Text;
			htmlGenericControl.RenderControl(output);
		}
		else
		{
			base.MenuTemplateControl.Visible = false;
			base.Render(output);
		}
	}
}
