using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HoldStatusFieldControl : BaseFieldControl
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (((BaseFieldControl)this).ItemFieldValue == null)
		{
			output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.HoldActive));
			output.Write("<br>");
			output.Write(string.Concat("<a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "searchAndAddToHold.aspx?ID=", ((FormComponent)this).Item.ID, "&List=", ((FormComponent)this).List.ID, "'>", Utility.GetResourceString(PolicyResourceManager.Ids.SearchAndAddToHold), "</a>"));
			output.Write("<br>");
			output.Write(string.Concat("<a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "releasehold.aspx?ID=", ((FormComponent)this).Item.ID, "&List=", ((FormComponent)this).List.ID, "'>", Utility.GetResourceString(PolicyResourceManager.Ids.ReleaseHold), "</a>"));
		}
		else
		{
			output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.HoldPendingRelease));
		}
		output.Write("<br>");
		output.Write(string.Concat("<a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "holdreport.aspx?ID=", ((FormComponent)this).Item.ID, "&List=", ((FormComponent)this).List.ID, "'>", Utility.GetResourceString(PolicyResourceManager.Ids.ViewHoldReport), "</a>"));
	}
}
