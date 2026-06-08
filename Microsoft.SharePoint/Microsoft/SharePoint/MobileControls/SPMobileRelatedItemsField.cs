using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002617 RID: 9751
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileRelatedItemsField : SPMobileBaseFieldControl
	{
		// Token: 0x06017BC8 RID: 97224 RVA: 0x009026A8 File Offset: 0x009008A8
		protected override MobileControl CreateControlForDisplay()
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
					ULS.SendExceptionTag(2405059U, ULSCat.msoulscat_WSS_RelatedItems, ex, "Get related item failed in mobile view", new object[0]);
					throw;
				}
				if (array.Length > 0)
				{
					int num = 0;
					while (num < array.Length && num < 3)
					{
						panel.Controls.Add(new SPMobileLink
						{
							Text = array[num].Title,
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
