using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CreationType : FormComponent
{
	public override bool ComponentRequiresPostback => false;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		SPListItem sPListItem = base.Item as SPListItem;
		string value = SPUtility.EmailSender(sPListItem);
		if (!string.IsNullOrEmpty(value))
		{
			string urlToEncode = Web.Url + "/" + SPUtility.ContextLayoutsFolder + "/EmailDetails.aspx?List=" + base.List.ID.ToString() + "&Item=" + sPListItem.ID.ToString(CultureInfo.InvariantCulture);
			output.Write("<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: false)) + "\" rel=\"sp_DialogLinkInternal\">" + SPHttpUtility.HtmlEncode(SPResource.GetString("CreationTypeEmailed")) + "</a>");
		}
	}
}
