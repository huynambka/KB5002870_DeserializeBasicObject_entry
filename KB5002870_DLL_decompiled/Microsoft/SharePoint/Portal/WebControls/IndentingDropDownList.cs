using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class IndentingDropDownList : DropDownList
{
	protected override void RenderContents(HtmlTextWriter writer)
	{
		ListItemCollection listItemCollection = Items;
		int count = listItemCollection.Count;
		if (count <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			ListItem listItem = listItemCollection[i];
			if (!listItem.Enabled)
			{
				continue;
			}
			writer.WriteBeginTag("option");
			if (listItem.Selected)
			{
				if (flag)
				{
					VerifyMultiSelect();
				}
				flag = true;
				writer.WriteAttribute("selected", "selected");
			}
			writer.WriteAttribute("value", listItem.Value, fEncode: true);
			if (listItem.Attributes != null && listItem.Attributes.Count > 0)
			{
				listItem.Attributes.Render(writer);
			}
			if (Page != null)
			{
				Page.ClientScript.RegisterForEventValidation(UniqueID, listItem.Value);
			}
			writer.Write('>');
			writer.Write(HttpUtility.HtmlEncode(listItem.Text).Replace(" ", "&nbsp;"));
			writer.WriteEndTag("option");
			writer.WriteLine();
		}
	}
}
