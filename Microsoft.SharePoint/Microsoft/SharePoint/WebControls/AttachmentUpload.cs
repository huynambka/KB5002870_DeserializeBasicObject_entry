using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D4 RID: 8916
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class AttachmentUpload : FormComponent
	{
		// Token: 0x1700681E RID: 26654
		// (get) Token: 0x06015DE4 RID: 89572 RVA: 0x008608EA File Offset: 0x0085EAEA
		protected override string DefaultTemplateName
		{
			get
			{
				return "AttachmentUpload";
			}
		}

		// Token: 0x1700681F RID: 26655
		// (get) Token: 0x06015DE5 RID: 89573 RVA: 0x008608F1 File Offset: 0x0085EAF1
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				return "CSRAttachmentUpload";
			}
		}

		// Token: 0x17006820 RID: 26656
		// (get) Token: 0x06015DE6 RID: 89574 RVA: 0x008608F8 File Offset: 0x0085EAF8
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (base.IsClientRenderedForm)
				{
					return base.AlternateTemplate;
				}
				return base.Template;
			}
		}

		// Token: 0x17006821 RID: 26657
		// (get) Token: 0x06015DE7 RID: 89575 RVA: 0x0086090F File Offset: 0x0085EB0F
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006822 RID: 26658
		// (get) Token: 0x06015DE8 RID: 89576 RVA: 0x00860912 File Offset: 0x0085EB12
		// (set) Token: 0x06015DE9 RID: 89577 RVA: 0x00860940 File Offset: 0x0085EB40
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && (base.List != null && base.List.EnableAttachments) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06015DEA RID: 89578 RVA: 0x0086094C File Offset: 0x0085EB4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			string text = (base.DesignMode ? string.Empty : this.Page.Request.Browser.Browser);
			if (!base.DesignMode && !SPUtility.StsCompareStrings(text, "IE") && !SPUtility.StsCompareStrings(text, "IEMobile") && !SPUtility.StsCompareStrings(text, "Firefox"))
			{
				this.Page.Form.Enctype = "multipart/form-data";
			}
		}
	}
}
