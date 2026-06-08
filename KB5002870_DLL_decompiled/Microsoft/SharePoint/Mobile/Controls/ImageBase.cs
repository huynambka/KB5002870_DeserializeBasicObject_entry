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
public abstract class ImageBase : System.Web.UI.WebControls.Image
{
	private const string c_anchorTag = "a";

	private const string c_linkAttribute = "href";

	private const string c_anchorNamePrefix = "#";

	private bool m_breakAfter;

	public AttributeCollection CustomAttributes => base.Attributes;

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

	public string NavigateUrl { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(NavigateUrl))
		{
			writer.WriteBeginTag("a");
			writer.WriteAttribute("href", NavigateUrl);
			writer.Write('>');
		}
		base.Render(writer);
		if (!string.IsNullOrEmpty(NavigateUrl))
		{
			writer.WriteEndTag("a");
		}
		if (m_breakAfter)
		{
			writer.WriteBreak();
		}
		else
		{
			writer.WriteLine("&nbsp;");
		}
	}
}
