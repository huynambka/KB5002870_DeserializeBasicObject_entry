using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D6 RID: 8918
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ApprovalMessage : FormComponent
	{
		// Token: 0x17006826 RID: 26662
		// (get) Token: 0x06015DF1 RID: 89585 RVA: 0x00860A23 File Offset: 0x0085EC23
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.Display && base.List != null && base.List.EnableModeration && base.Visible;
			}
		}

		// Token: 0x17006827 RID: 26663
		// (get) Token: 0x06015DF2 RID: 89586 RVA: 0x00860A4B File Offset: 0x0085EC4B
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DF3 RID: 89587 RVA: 0x00860A50 File Offset: 0x0085EC50
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.Visible)
			{
				output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("FormRequireApproval", new object[0])) + " <a href='javascript:HelpWindowKey(\"WSSEndUser_ContentApproval\")'>" + SPHttpUtility.HtmlEncode(SPResource.GetString("FormApprovalInfo", new object[0])) + "</a>");
			}
		}
	}
}
