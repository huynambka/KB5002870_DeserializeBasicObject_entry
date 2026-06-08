using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.Controls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TextBox : System.Web.UI.WebControls.TextBox
{
	private bool m_breakAfter = true;

	public bool BreakAfter
	{
		get
		{
			return m_breakAfter;
		}
		set
		{
			m_breakAfter = value;
		}
	}

	public bool Numeric { get; set; }

	public int Size
	{
		get
		{
			return MaxLength;
		}
		set
		{
			MaxLength = value;
		}
	}

	public new string Text
	{
		get
		{
			return base.Text;
		}
		set
		{
			base.Text = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		if (m_breakAfter)
		{
			writer.WriteBreak();
		}
	}
}
