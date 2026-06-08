using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ExemptFieldControl : BaseFieldControl
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		try
		{
			SPListItem itemById = ((FormComponent)this).List.GetItemById(Convert.ToInt32(((FormComponent)this).Item.ID));
			Policy policy = Policy.GetPolicy(itemById.ContentType);
			if (policy == null)
			{
				return;
			}
		}
		catch
		{
			return;
		}
		if (((BaseFieldControl)this).ItemFieldValue == null || 1 == 0)
		{
			output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.ItemInPolicy));
			output.Write(string.Concat(" <a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "exemptpolicy.aspx?List={", ((FormComponent)this).List.ID, "}&ID=", ((FormComponent)this).Item.ID, "&Op=set'>", Utility.GetResourceString(PolicyResourceManager.Ids.ExemptItem), "</a>"));
		}
		else
		{
			output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.ItemOutOfPolicy));
			output.Write(string.Concat(" <a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "exemptpolicy.aspx?List={", ((FormComponent)this).List.ID, "}&ID=", ((FormComponent)this).Item.ID, "&Op=remove'>", Utility.GetResourceString(PolicyResourceManager.Ids.RemoveExemption), "</a>"));
		}
	}
}
