using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditProfileInformationControl : WebControl
{
	public override void RenderControl(HtmlTextWriter writer)
	{
		base.RenderControl(writer);
		writer.Write(RetrieveHtml());
	}

	internal static string RetrieveHtml()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<div class=\"ms-status-msg ms-status-blue\" aria-live=\"polite\" aria-relevant=\"all\" style=\"display: block;\">");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)2020)));
		stringBuilder.Append("</div>");
		return stringBuilder.ToString();
	}
}
