using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPHtmlSelect : HtmlSelect
{
	private int m_width = 190;

	private int m_height = 150;

	public int Width
	{
		get
		{
			return m_width;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_width = value;
		}
	}

	public int Height
	{
		get
		{
			return m_height;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			m_height = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		ScriptLink.Register(this, Page, "groupeditempicker.js", localizable: false);
		base.Attributes.CssStyle.Add(SPFarm.Local.UseMinWidthForHtmlPicker ? "min-width" : "width", m_width + "px");
		base.Attributes.CssStyle.Add(HtmlTextWriterStyle.Height, m_height + "px");
		base.Attributes.CssStyle.Add(HtmlTextWriterStyle.Overflow, "auto");
	}
}
