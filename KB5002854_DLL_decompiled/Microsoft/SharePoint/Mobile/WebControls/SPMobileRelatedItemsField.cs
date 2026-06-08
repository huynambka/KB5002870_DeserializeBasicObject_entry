using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileRelatedItemsField : SPMobileBaseFieldControl
{
	protected override Control CreateControlForDisplay()
	{
		Panel panel = new Panel();
		if (SPContext.Current != null && SPContext.Current.List != null && SPContext.Current.ListItem != null)
		{
			RelatedItem[] array = null;
			try
			{
				array = RelatedItemManager.GetPageOneRelatedItems(SPContext.Current.ListItem);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2405058u, ULSCat.msoulscat_WSS_RelatedItems, ex, "Get related item failed in mobile view");
				throw;
			}
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length && i < 3; i++)
				{
					panel.Controls.Add(new SPMobileLink
					{
						Text = SPEncode.HtmlEncode(array[i].Title),
						NavigateUrl = array[i].Url
					});
				}
			}
		}
		return panel;
	}
}
