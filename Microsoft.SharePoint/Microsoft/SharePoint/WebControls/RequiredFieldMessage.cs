using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CC RID: 8908
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class RequiredFieldMessage : FormComponent
	{
		// Token: 0x17006805 RID: 26629
		// (get) Token: 0x06015DB2 RID: 89522 RVA: 0x0086000A File Offset: 0x0085E20A
		protected override string DefaultTemplateName
		{
			get
			{
				return "RequiredFieldMessage";
			}
		}

		// Token: 0x17006806 RID: 26630
		// (get) Token: 0x06015DB3 RID: 89523 RVA: 0x00860011 File Offset: 0x0085E211
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006807 RID: 26631
		// (get) Token: 0x06015DB4 RID: 89524 RVA: 0x00860014 File Offset: 0x0085E214
		// (set) Token: 0x06015DB5 RID: 89525 RVA: 0x00860036 File Offset: 0x0085E236
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.Display && !base.ItemContext.InSavePostBack && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015DB6 RID: 89526 RVA: 0x00860040 File Offset: 0x0085E240
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			this.EnsureChildControls();
			bool flag = false;
			foreach (object obj in base.FieldControlCollection)
			{
				Control control = (Control)obj;
				if (control.Visible && control is BaseFieldControl && ((BaseFieldControl)control).Field != null && ((BaseFieldControl)control).Field.Required)
				{
					flag = true;
					break;
				}
			}
			this.Visible = flag;
		}
	}
}
