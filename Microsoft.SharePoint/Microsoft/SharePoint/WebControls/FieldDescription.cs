using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002298 RID: 8856
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class FieldDescription : FieldMetadata
	{
		// Token: 0x17006762 RID: 26466
		// (get) Token: 0x06015BF2 RID: 89074 RVA: 0x00854334 File Offset: 0x00852534
		// (set) Token: 0x06015BF3 RID: 89075 RVA: 0x00854370 File Offset: 0x00852570
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.Display && (this.Field == null || (!string.IsNullOrEmpty(this.Field.Description) && this.Field.Type != SPFieldType.User)) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015BF4 RID: 89076 RVA: 0x0085437C File Offset: 0x0085257C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (this.Field != null && !string.IsNullOrEmpty(this.Field.Description))
			{
				output.Write("<span class=\"ms-metadata\">");
				output.Write(SPHttpUtility.NoEncode(SPUtility.AutoHyperLinking(this.Web, this.Field.Description)));
				output.Write("</span>");
			}
		}
	}
}
