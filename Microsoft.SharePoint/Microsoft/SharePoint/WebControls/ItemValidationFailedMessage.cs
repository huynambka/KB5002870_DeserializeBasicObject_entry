using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022E4 RID: 8932
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ItemValidationFailedMessage : FormComponent
	{
		// Token: 0x1700684A RID: 26698
		// (get) Token: 0x06015E3B RID: 89659 RVA: 0x00861B18 File Offset: 0x0085FD18
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700684B RID: 26699
		// (get) Token: 0x06015E3C RID: 89660 RVA: 0x00861B1B File Offset: 0x0085FD1B
		// (set) Token: 0x06015E3D RID: 89661 RVA: 0x00861B40 File Offset: 0x0085FD40
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.Display && base.ItemContext.FormContext.ItemValidationFailure != null && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015E3E RID: 89662 RVA: 0x00861B4C File Offset: 0x0085FD4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			string text = "";
			if (base.ItemContext.FormContext.ItemValidationFailure != null)
			{
				text = base.ItemContext.FormContext.ItemValidationFailure.Message;
			}
			SPHttpUtility.NoEncode("<span class=\"ms-formvalidation\">", output);
			SPHttpUtility.HtmlEncode(text, output);
			SPHttpUtility.NoEncode("</span>", output);
		}
	}
}
