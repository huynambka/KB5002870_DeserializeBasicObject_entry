using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This control is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CollaborationServerMetaTag : Control
{
	protected override void Render(HtmlTextWriter output)
	{
		output.Write("<meta");
		HttpEncodingUtility.HtmlAttributeEncode("name", "CollaborationServer", output);
		HttpEncodingUtility.HtmlAttributeEncode("Content", StringResourceManager.GetString((LocStringId)5929), output);
		output.Write(">");
		base.Render(output);
	}
}
