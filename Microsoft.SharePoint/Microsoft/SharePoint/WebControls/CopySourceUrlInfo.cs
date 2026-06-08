using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D1 RID: 8913
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CopySourceUrlInfo : FormComponent
	{
		// Token: 0x17006817 RID: 26647
		// (get) Token: 0x06015DD4 RID: 89556 RVA: 0x00860697 File Offset: 0x0085E897
		// (set) Token: 0x06015DD5 RID: 89557 RVA: 0x008606D6 File Offset: 0x0085E8D6
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.New && !base.ItemContext.InSavePostBack && this.ListItem.CopySource != null && this.ListItem.CopySource.Length != 0 && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006818 RID: 26648
		// (get) Token: 0x06015DD6 RID: 89558 RVA: 0x008606DF File Offset: 0x0085E8DF
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06015DD7 RID: 89559 RVA: 0x008606E4 File Offset: 0x0085E8E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			SPHttpUtility.HtmlEncode(SPResource.GetString("CopyCopyOf", new object[] { this.ListItem.CopySource }), output);
		}
	}
}
