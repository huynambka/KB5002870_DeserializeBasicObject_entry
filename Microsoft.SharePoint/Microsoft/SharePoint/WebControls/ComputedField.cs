using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022B5 RID: 8885
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ComputedField : BaseFieldControl
	{
		// Token: 0x170067CA RID: 26570
		// (get) Token: 0x06015D05 RID: 89349 RVA: 0x0085BC26 File Offset: 0x00859E26
		// (set) Token: 0x06015D06 RID: 89350 RVA: 0x0085BC39 File Offset: 0x00859E39
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.New && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015D07 RID: 89351 RVA: 0x0085BC42 File Offset: 0x00859E42
		public override void UpdateFieldValueInItem()
		{
		}

		// Token: 0x06015D08 RID: 89352 RVA: 0x0085BC44 File Offset: 0x00859E44
		protected override void RenderFieldForInput(HtmlTextWriter output)
		{
			this.RenderFieldForDisplay(output);
		}
	}
}
