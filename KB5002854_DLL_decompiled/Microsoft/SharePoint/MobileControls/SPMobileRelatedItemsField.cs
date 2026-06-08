using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileRelatedItemsField : SPMobileBaseFieldControl
{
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
				ULS.SendExceptionTag(2405059u, ULSCat.msoulscat_WSS_RelatedItems, ex, "Get related item failed in mobile view");
				throw;
			}
			if (array.Length > 0)
			{
				for (int i = 0; i < array.Length && i < 3; i++)
				{
					panel.Controls.Add(new SPMobileLink
					{
						Text = array[i].Title,
						NavigateUrl = array[i].Url
					});
				}
			}
		}
		return panel;
	}
}
