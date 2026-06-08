using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x020025F3 RID: 9715
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileAttendeesSpecificField : SPMobileUserField
	{
		// Token: 0x06017ACD RID: 96973 RVA: 0x008FEEF9 File Offset: 0x008FD0F9
		protected override MobileControl CreateControlForNew()
		{
			this.LabelControl.Text = SPMobileUtility.GetEllipsisString(this.Web.CurrentUser.Name, base.OptionTextLengthLimit);
			return this.LabelControl;
		}

		// Token: 0x06017ACE RID: 96974 RVA: 0x008FEF27 File Offset: 0x008FD127
		protected override MobileControl CreateControlForEdit()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017ACF RID: 96975 RVA: 0x008FEF2F File Offset: 0x008FD12F
		public override bool TrySaveFieldValue()
		{
			if (this.PageType != PAGETYPE.PAGE_NEWFORM || this.ListItem == null || SPUtility.IsAnonymousAccess)
			{
				return false;
			}
			this.ListItem[this.InternalName] = GroupBoardMobileUtility.GetCurrentUserId();
			return true;
		}

		// Token: 0x06017AD0 RID: 96976 RVA: 0x008FEF67 File Offset: 0x008FD167
		protected override BaseValidator[] CreateValidators()
		{
			return null;
		}
	}
}
