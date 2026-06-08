using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class FormItemHorizontalLine : Control
{
	private int m_height = 1;

	public int Height
	{
		get
		{
			return m_height;
		}
		set
		{
			m_height = value;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<tr><td colspan=\"2\" class=\"ms-sectionline\" height=\"" + HttpEncodingUtility.HtmlAttributeEncode(Height.ToString(CultureInfo.CurrentCulture)) + "\"></td></tr>");
	}
}
