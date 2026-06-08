using System.Collections;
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
public class SubmitCommentButton : SaveButton
{
	protected override bool SaveItem()
	{
		int? value = SPRequestParameterUtility.GetValue<int?>(Context.Request, "ID");
		if (!value.HasValue)
		{
			throw new SPException(SPResource.GetString("PostIdNotSpecified"));
		}
		int value2 = value.Value;
		base.ItemContext.Item["PostTitle"] = value2;
		if (string.IsNullOrEmpty((string)base.ItemContext.Item["Title"]))
		{
			SPList sPList = null;
			foreach (SPList list in base.ItemContext.Web.Lists)
			{
				if (list.BaseTemplate == SPListTemplateType.Posts)
				{
					sPList = list;
					break;
				}
			}
			if (sPList != null)
			{
				SPListItem itemById = sPList.GetItemById(value2);
				base.ItemContext.Item["Title"] = SPResource.GetString("BlogCommentDefaultReplyPrefix") + itemById["Title"];
			}
		}
		if (base.SaveItem())
		{
			ArrayList fieldControlCollection = base.ItemContext.FormContext.FieldControlCollection;
			foreach (Control item in fieldControlCollection)
			{
				if (item is BaseFieldControl)
				{
					BaseFieldControl baseFieldControl = (BaseFieldControl)item;
					if (baseFieldControl.Visible)
					{
						baseFieldControl.Value = null;
					}
				}
			}
		}
		return false;
	}
}
