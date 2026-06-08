using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.MobileControls
{
	// Token: 0x02003505 RID: 13573
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileGroupBoardWhereaboutListMyEditFormNavigation : SPMobileEditFormNavigation
	{
		// Token: 0x1700A2C6 RID: 41670
		// (get) Token: 0x0601F9ED RID: 129517 RVA: 0x00AF877C File Offset: 0x00AF697C
		public override SPItem Item
		{
			get
			{
				Control control = SPMobileUtility.FindControl("__Whereabout_SharedComponent", base.Form);
				SPMobileWhereaboutSharedComponent spmobileWhereaboutSharedComponent = control as SPMobileWhereaboutSharedComponent;
				if (spmobileWhereaboutSharedComponent == null)
				{
					return null;
				}
				return spmobileWhereaboutSharedComponent.LoginUserItem;
			}
		}

		// Token: 0x1700A2C7 RID: 41671
		// (get) Token: 0x0601F9EE RID: 129518 RVA: 0x00AF87AC File Offset: 0x00AF69AC
		protected override bool DisplayNavigation
		{
			get
			{
				return this.Item != null && base.DisplayNavigation;
			}
		}
	}
}
