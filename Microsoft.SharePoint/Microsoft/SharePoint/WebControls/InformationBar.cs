using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DA RID: 8922
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class InformationBar : FormComponent
	{
		// Token: 0x1700682E RID: 26670
		// (get) Token: 0x06015E01 RID: 89601 RVA: 0x00860C25 File Offset: 0x0085EE25
		protected override string DefaultTemplateName
		{
			get
			{
				return "InformationBar";
			}
		}

		// Token: 0x1700682F RID: 26671
		// (get) Token: 0x06015E02 RID: 89602 RVA: 0x00860C2C File Offset: 0x0085EE2C
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}
	}
}
