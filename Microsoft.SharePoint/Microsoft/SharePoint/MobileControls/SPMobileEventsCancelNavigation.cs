using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200268F RID: 9871
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileEventsCancelNavigation : SPMobileCancelNavigation
	{
		// Token: 0x1700733D RID: 29501
		// (get) Token: 0x06017DD0 RID: 97744 RVA: 0x009093D8 File Offset: 0x009075D8
		protected override bool DisplayNavigation
		{
			get
			{
				if (base.DisplayNavigation)
				{
					return !SPMobileUtility.NeedRecurrenceId(this.Item, this.SharePointContext);
				}
				return base.DisplayNavigation;
			}
		}
	}
}
