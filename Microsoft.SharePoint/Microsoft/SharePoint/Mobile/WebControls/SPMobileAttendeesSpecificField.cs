using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200253A RID: 9530
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPMobileAttendeesSpecificField : SPMobileUserField
	{
		// Token: 0x06017672 RID: 95858 RVA: 0x008EE1D0 File Offset: 0x008EC3D0
		protected override Control CreateControlForNew()
		{
			this.LabelControl.Text = this.Web.CurrentUser.Name;
			return this.LabelControl;
		}

		// Token: 0x06017673 RID: 95859 RVA: 0x008EE1F3 File Offset: 0x008EC3F3
		protected override Control CreateControlForEdit()
		{
			return this.CreateControlForDisplay();
		}

		// Token: 0x06017674 RID: 95860 RVA: 0x008EE1FB File Offset: 0x008EC3FB
		public override bool TrySaveFieldValue()
		{
			if (this.PageType != PAGETYPE.PAGE_NEWFORM || this.ListItem == null || SPUtility.IsAnonymousAccess)
			{
				return false;
			}
			this.ListItem[this.InternalName] = GroupBoardMobileUtility.GetCurrentUserId();
			return true;
		}

		// Token: 0x06017675 RID: 95861 RVA: 0x008EE233 File Offset: 0x008EC433
		protected override BaseValidator[] CreateValidators()
		{
			return null;
		}
	}
}
