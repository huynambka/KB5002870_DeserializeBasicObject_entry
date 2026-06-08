using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.Holds;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HoldsFieldControl : BaseFieldControl
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPFieldMultiChoiceValue val = new SPFieldMultiChoiceValue((string)((BaseFieldControl)this).ItemFieldValue);
		if (val.Count == 0)
		{
			output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.ItemNotOnHold));
			output.Write("<br>");
			output.Write(string.Concat("<a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "hold.aspx?List={", ((FormComponent)this).List.ID, "}&ID=", ((FormComponent)this).Item.ID, "'>", Utility.GetResourceString(PolicyResourceManager.Ids.AddToAHold), "</a>"));
			return;
		}
		output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.ItemOnFollowingHolds));
		SPList holdsList = Hold.GetHoldsList(((TemplateBasedControl)this).Web);
		for (int i = 0; i < val.Count; i++)
		{
			bool flag = false;
			SPListItem val2 = null;
			try
			{
				val2 = holdsList.GetItemById(Convert.ToInt32(val[i], NumberFormatInfo.InvariantInfo));
			}
			catch (ArgumentException)
			{
				flag = true;
			}
			if (i > 0)
			{
				output.Write(", ");
			}
			if (!flag)
			{
				output.Write("<a href='" + SPHttpUtility.UrlPathEncode(holdsList.ParentWebUrl + "/" + SPResourcePath.GetDecodedUrlOrDefault(holdsList.RootFolder.Path) + "/DispForm.aspx", false) + "?ID=" + ((SPItem)val2).ID.ToString(CultureInfo.InvariantCulture) + "'>");
				SPHttpUtility.HtmlEncode(val2.Title, (TextWriter)output);
				output.Write("</a>");
			}
			else
			{
				output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.UnknownHold));
			}
		}
		output.Write("<br>");
		output.Write(Utility.GetResourceString(PolicyResourceManager.Ids.CannotDeleteItemOnHold));
		output.Write("<br>");
		output.Write(string.Concat("<a href='", SPHttpUtility.UrlPathEncode(SPUtility.GetWebLayoutsFolder(((FormComponent)this).List.ParentWeb), false), "hold.aspx?List={", ((FormComponent)this).List.ID, "}&ID=", ((FormComponent)this).Item.ID, "'>", Utility.GetResourceString(PolicyResourceManager.Ids.AddRemoveHold), "</a>"));
	}
}
