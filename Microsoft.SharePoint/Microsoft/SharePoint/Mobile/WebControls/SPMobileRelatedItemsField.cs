using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002560 RID: 9568
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileRelatedItemsField : SPMobileBaseFieldControl
	{
		// Token: 0x06017784 RID: 96132 RVA: 0x008F200C File Offset: 0x008F020C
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
					ULS.SendExceptionTag(2405058U, ULSCat.msoulscat_WSS_RelatedItems, ex, "Get related item failed in mobile view", new object[0]);
					throw;
				}
				if (array.Length > 0)
				{
					int num = 0;
					while (num < array.Length && num < 3)
					{
						panel.Controls.Add(new SPMobileLink
						{
							Text = SPEncode.HtmlEncode(array[num].Title),
							NavigateUrl = array[num].Url
						});
						num++;
					}
				}
			}
			return panel;
		}
	}
}
