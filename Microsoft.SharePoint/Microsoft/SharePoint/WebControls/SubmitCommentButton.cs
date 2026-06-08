using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200233C RID: 9020
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SubmitCommentButton : SaveButton
	{
		// Token: 0x0601620F RID: 90639 RVA: 0x008777F8 File Offset: 0x008759F8
		protected override bool SaveItem()
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(this.Context.Request, "ID");
			if (value == null)
			{
				throw new SPException(SPResource.GetString("PostIdNotSpecified", new object[0]));
			}
			int value2 = value.Value;
			base.ItemContext.Item["PostTitle"] = value2;
			if (string.IsNullOrEmpty((string)base.ItemContext.Item["Title"]))
			{
				SPList splist = null;
				foreach (object obj in base.ItemContext.Web.Lists)
				{
					SPList splist2 = (SPList)obj;
					if (splist2.BaseTemplate == SPListTemplateType.Posts)
					{
						splist = splist2;
						break;
					}
				}
				if (splist != null)
				{
					SPListItem itemById = splist.GetItemById(value2);
					base.ItemContext.Item["Title"] = SPResource.GetString("BlogCommentDefaultReplyPrefix", new object[0]) + itemById["Title"];
				}
			}
			bool flag = base.SaveItem();
			if (flag)
			{
				ArrayList fieldControlCollection = base.ItemContext.FormContext.FieldControlCollection;
				foreach (object obj2 in fieldControlCollection)
				{
					Control control = (Control)obj2;
					if (control is BaseFieldControl)
					{
						BaseFieldControl baseFieldControl = (BaseFieldControl)control;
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
}
