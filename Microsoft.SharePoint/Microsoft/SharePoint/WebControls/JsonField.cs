using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022AF RID: 8879
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class JsonField : TextField
	{
		// Token: 0x170067B7 RID: 26551
		// (get) Token: 0x06015CD5 RID: 89301 RVA: 0x0085A985 File Offset: 0x00858B85
		protected override string DefaultTemplateName
		{
			get
			{
				return "JsonField";
			}
		}

		// Token: 0x06015CD6 RID: 89302 RVA: 0x0085A98C File Offset: 0x00858B8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			base.Validate();
		}
	}
}
