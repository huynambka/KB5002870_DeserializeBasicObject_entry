using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D9 RID: 8921
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AssignToEmailMessage : FormComponent
	{
		// Token: 0x1700682C RID: 26668
		// (get) Token: 0x06015DFD RID: 89597 RVA: 0x00860BE1 File Offset: 0x0085EDE1
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && base.List.EnableAssignToEmail;
			}
		}

		// Token: 0x1700682D RID: 26669
		// (get) Token: 0x06015DFE RID: 89598 RVA: 0x00860BFD File Offset: 0x0085EDFD
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DFF RID: 89599 RVA: 0x00860C00 File Offset: 0x0085EE00
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			output.Write(SPHttpUtility.HtmlEncode(SPResource.GetString("AssignToEmailMessage", new object[0])));
		}
	}
}
