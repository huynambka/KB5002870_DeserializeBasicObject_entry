using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DE RID: 8926
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class InitContentType : FormComponent
	{
		// Token: 0x1700683A RID: 26682
		// (get) Token: 0x06015E15 RID: 89621 RVA: 0x00860FBC File Offset: 0x0085F1BC
		// (set) Token: 0x06015E16 RID: 89622 RVA: 0x00860FF8 File Offset: 0x0085F1F8
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && base.ControlMode == SPControlMode.Display && base.List != null && base.List.ContentTypesEnabled && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x1700683B RID: 26683
		// (get) Token: 0x06015E17 RID: 89623 RVA: 0x00861001 File Offset: 0x0085F201
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700683C RID: 26684
		// (get) Token: 0x06015E18 RID: 89624 RVA: 0x00861004 File Offset: 0x0085F204
		protected override string DefaultTemplateName
		{
			get
			{
				return "InitContentType";
			}
		}

		// Token: 0x06015E19 RID: 89625 RVA: 0x0086100C File Offset: 0x0085F20C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter w)
		{
			if (this.Visible)
			{
				Label label = (Label)this.TemplateContainer.FindControl("InitContentType");
				label.Text = SPHttpUtility.HtmlEncode(base.ItemContext.ContentType.Name);
			}
			base.Render(w);
		}
	}
}
