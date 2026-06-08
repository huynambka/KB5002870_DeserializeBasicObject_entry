using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CF RID: 8911
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ItemHiddenVersion : FormComponent
	{
		// Token: 0x17006811 RID: 26641
		// (get) Token: 0x06015DC8 RID: 89544 RVA: 0x00860460 File Offset: 0x0085E660
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && (this.ListItem == null || !this.ListItem.HasExternalDataSource) && (base.ControlMode == SPControlMode.Edit || base.Visible);
			}
		}

		// Token: 0x17006812 RID: 26642
		// (get) Token: 0x06015DC9 RID: 89545 RVA: 0x00860497 File Offset: 0x0085E697
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006813 RID: 26643
		// (get) Token: 0x06015DCA RID: 89546 RVA: 0x0086049A File Offset: 0x0085E69A
		protected override string DefaultTemplateName
		{
			get
			{
				return "ItemHiddenVersion";
			}
		}

		// Token: 0x06015DCB RID: 89547 RVA: 0x008604A4 File Offset: 0x0085E6A4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this.EnsureChildControls();
			base.OnLoad(e);
			if (base.ControlMode != SPControlMode.Edit || this.ListItem == null || this.ListItem.HasExternalDataSource)
			{
				return;
			}
			if (this.Page.IsPostBack && !base.InDesign)
			{
				HtmlInputHidden htmlInputHidden = (HtmlInputHidden)this.TemplateContainer.FindControl("owshiddenversion");
				if (htmlInputHidden == null)
				{
					throw new ArgumentException("Corrupted ItemHiddenVersion template.");
				}
				if (!string.IsNullOrEmpty(htmlInputHidden.Value))
				{
					this.ListItem["owshiddenversion"] = htmlInputHidden.Value;
				}
			}
		}

		// Token: 0x06015DCC RID: 89548 RVA: 0x0086053C File Offset: 0x0085E73C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (base.ControlMode != SPControlMode.Edit || this.ListItem == null || this.ListItem.HasExternalDataSource)
			{
				return;
			}
			HtmlInputHidden htmlInputHidden = (HtmlInputHidden)this.TemplateContainer.FindControl("owshiddenversion");
			if (htmlInputHidden == null)
			{
				throw new ArgumentException("Corrupted ItemHiddenVersion template.");
			}
			int num;
			if (this.ListItem["owshiddenversion"] is int)
			{
				num = (int)this.ListItem["owshiddenversion"];
			}
			else
			{
				num = Convert.ToInt32(this.ListItem["owshiddenversion"], CultureInfo.InvariantCulture);
			}
			htmlInputHidden.Value = num.ToString(CultureInfo.InvariantCulture);
		}
	}
}
