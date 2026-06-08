using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AD RID: 13741
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class UnboundAssociationReferenceError : TypeDescriptorError
	{
		// Token: 0x0601FF4E RID: 130894 RVA: 0x00B1392B File Offset: 0x00B11B2B
		internal UnboundAssociationReferenceError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.tDAssociationReferenceName = errorStruct.TDAssociationReferenceName;
			this.tDAssociationEntityReferenceName = errorStruct.TDAssociationEntityReferenceName;
			this.tDAssociationEntityReferenceNamespace = errorStruct.TDAssociationEntityReferenceNamespace;
		}

		// Token: 0x0601FF4F RID: 130895 RVA: 0x00B13958 File Offset: 0x00B11B58
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundAssociationReferencesRemainAfterActivation"), new object[]
			{
				base.ContainingTypeDescriptorName,
				base.ContainingParameterName,
				base.ContainingMethodName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace,
				this.TDAssociationReferenceName,
				this.TDAssociationEntityReferenceName,
				this.TDAssociationEntityReferenceNamespace
			});
		}

		// Token: 0x1700A41A RID: 42010
		// (get) Token: 0x0601FF50 RID: 130896 RVA: 0x00B139DD File Offset: 0x00B11BDD
		protected string TDAssociationReferenceName
		{
			get
			{
				return this.tDAssociationReferenceName;
			}
		}

		// Token: 0x1700A41B RID: 42011
		// (get) Token: 0x0601FF51 RID: 130897 RVA: 0x00B139E5 File Offset: 0x00B11BE5
		protected string TDAssociationEntityReferenceName
		{
			get
			{
				return this.tDAssociationEntityReferenceName;
			}
		}

		// Token: 0x1700A41C RID: 42012
		// (get) Token: 0x0601FF52 RID: 130898 RVA: 0x00B139ED File Offset: 0x00B11BED
		protected string TDAssociationEntityReferenceNamespace
		{
			get
			{
				return this.tDAssociationEntityReferenceNamespace;
			}
		}

		// Token: 0x0601FF53 RID: 130899 RVA: 0x00B139F5 File Offset: 0x00B11BF5
		public AssociationReference GetAssociationReference(AdministrationMetadataCatalog catalog)
		{
			return new AssociationReference(this.TDAssociationReferenceName, new EntityReference(this.TDAssociationEntityReferenceNamespace, this.TDAssociationEntityReferenceName, catalog), catalog);
		}

		// Token: 0x0401A3A7 RID: 107431
		private string tDAssociationReferenceName;

		// Token: 0x0401A3A8 RID: 107432
		private string tDAssociationEntityReferenceName;

		// Token: 0x0401A3A9 RID: 107433
		private string tDAssociationEntityReferenceNamespace;
	}
}
