using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022DB RID: 8923
	[ParseChildren(true)]
	[PersistChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DocumentLibraryFields : FormComponent
	{
		// Token: 0x17006830 RID: 26672
		// (get) Token: 0x06015E04 RID: 89604 RVA: 0x00860C37 File Offset: 0x0085EE37
		protected override string DefaultTemplateName
		{
			get
			{
				return "FileFormFields";
			}
		}

		// Token: 0x17006831 RID: 26673
		// (get) Token: 0x06015E05 RID: 89605 RVA: 0x00860C3E File Offset: 0x0085EE3E
		protected override string DefaultAlternateTemplateName
		{
			get
			{
				return "FolderFormFields";
			}
		}

		// Token: 0x17006832 RID: 26674
		// (get) Token: 0x06015E06 RID: 89606 RVA: 0x00860C45 File Offset: 0x0085EE45
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006833 RID: 26675
		// (get) Token: 0x06015E07 RID: 89607 RVA: 0x00860C48 File Offset: 0x0085EE48
		// (set) Token: 0x06015E08 RID: 89608 RVA: 0x00860CE1 File Offset: 0x0085EEE1
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (base.ItemContext.InSavePostBack)
				{
					return false;
				}
				if (!base.ItemContext.FormContext.IsFolder && base.List != null && base.List.BaseType != SPBaseType.DocumentLibrary)
				{
					return false;
				}
				SPContentTypeId parent = base.ItemContext.ListItem.ContentTypeId.Parent;
				return !parent.Equals(SPBuiltInContentTypeId.Message) && !parent.Equals(SPBuiltInContentTypeId.Discussion) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x17006834 RID: 26676
		// (get) Token: 0x06015E09 RID: 89609 RVA: 0x00860CEA File Offset: 0x0085EEEA
		protected override ITemplate ControlTemplate
		{
			get
			{
				if (base.ItemContext.FormContext.IsFolder)
				{
					return base.AlternateTemplate;
				}
				return base.Template;
			}
		}
	}
}
