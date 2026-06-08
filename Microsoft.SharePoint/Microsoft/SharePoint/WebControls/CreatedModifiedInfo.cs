using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022CD RID: 8909
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class CreatedModifiedInfo : FormComponent
	{
		// Token: 0x17006808 RID: 26632
		// (get) Token: 0x06015DB8 RID: 89528 RVA: 0x008600DC File Offset: 0x0085E2DC
		// (set) Token: 0x06015DB9 RID: 89529 RVA: 0x008600FE File Offset: 0x0085E2FE
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return !base.ItemContext.InSavePostBack && base.ControlMode != SPControlMode.New && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006809 RID: 26633
		// (get) Token: 0x06015DBA RID: 89530 RVA: 0x00860107 File Offset: 0x0085E307
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700680A RID: 26634
		// (get) Token: 0x06015DBB RID: 89531 RVA: 0x0086010A File Offset: 0x0085E30A
		protected override string DefaultTemplateName
		{
			get
			{
				if (base.List == null || !base.List.EnableVersioning)
				{
					return "CreatedModifiedInfo";
				}
				return "CreatedModifiedVersionInfo";
			}
		}

		// Token: 0x1700680B RID: 26635
		// (get) Token: 0x06015DBC RID: 89532 RVA: 0x0086012C File Offset: 0x0085E32C
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				return "CreatedVersionInfo";
			}
		}

		// Token: 0x1700680C RID: 26636
		// (get) Token: 0x06015DBD RID: 89533 RVA: 0x00860133 File Offset: 0x0085E333
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (!base.ItemContext.IsCurrentItemVersion)
				{
					return base.AlternateTemplate;
				}
				return base.Template;
			}
		}
	}
}
