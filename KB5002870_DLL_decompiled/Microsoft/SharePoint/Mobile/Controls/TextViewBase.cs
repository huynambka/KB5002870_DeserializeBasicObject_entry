using System.Drawing;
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
public abstract class TextViewBase : Literal
{
	private string c_fontTag = "font";

	private string c_boldTag = "b";

	private string c_colorAttribute = "color";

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

	public bool BoldFont { get; set; }

	public Color ForeColor { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (ForeColor != Color.Empty)
		{
			writer.WriteBeginTag(c_fontTag);
			writer.WriteAttribute(c_colorAttribute, ColorTranslator.ToHtml(ForeColor));
			writer.Write('>');
		}
		if (BoldFont)
		{
			writer.WriteFullBeginTag(c_boldTag);
		}
		base.Render(writer);
		if (BoldFont)
		{
			writer.WriteEndTag(c_boldTag);
		}
		if (ForeColor != Color.Empty)
		{
			writer.WriteEndTag(c_fontTag);
		}
		if (m_breakAfter)
		{
			writer.WriteBreak();
		}
	}
}
