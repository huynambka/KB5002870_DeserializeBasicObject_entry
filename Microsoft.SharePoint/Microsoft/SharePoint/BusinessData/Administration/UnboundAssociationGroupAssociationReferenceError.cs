using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035B1 RID: 13745
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class UnboundAssociationGroupAssociationReferenceError : AssociationGroupError
	{
		// Token: 0x0601FF5D RID: 130909 RVA: 0x00B13D64 File Offset: 0x00B11F64
		internal UnboundAssociationGroupAssociationReferenceError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.agAssociationReferenceName = errorStruct.AGAssociationReferenceName;
			this.agAssociationEntityReferenceName = errorStruct.AGAssociationEntityReferenceName;
			this.agAssociationEntityReferenceNamespace = errorStruct.AGAssociationEntityReferenceNamespace;
		}

		// Token: 0x0601FF5E RID: 130910 RVA: 0x00B13D94 File Offset: 0x00B11F94
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundAssociationGroupAssociationReferencesRemainAfterActivation"), new object[]
			{
				base.ContainingAssociationGroupName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace,
				this.AGAssociationReferenceName,
				this.AGAssociationEntityReferenceName,
				this.AGAssociationEntityReferenceNamespace
			});
		}

		// Token: 0x1700A41E RID: 42014
		// (get) Token: 0x0601FF5F RID: 130911 RVA: 0x00B13E06 File Offset: 0x00B12006
		protected string AGAssociationReferenceName
		{
			get
			{
				return this.agAssociationReferenceName;
			}
		}

		// Token: 0x1700A41F RID: 42015
		// (get) Token: 0x0601FF60 RID: 130912 RVA: 0x00B13E0E File Offset: 0x00B1200E
		protected string AGAssociationEntityReferenceName
		{
			get
			{
				return this.agAssociationEntityReferenceName;
			}
		}

		// Token: 0x1700A420 RID: 42016
		// (get) Token: 0x0601FF61 RID: 130913 RVA: 0x00B13E16 File Offset: 0x00B12016
		protected string AGAssociationEntityReferenceNamespace
		{
			get
			{
				return this.agAssociationEntityReferenceNamespace;
			}
		}

		// Token: 0x0601FF62 RID: 130914 RVA: 0x00B13E1E File Offset: 0x00B1201E
		public AssociationGroupAssociationReference GetAssociationGroupAssociationReference(AdministrationMetadataCatalog catalog)
		{
			return new AssociationGroupAssociationReference(this.AGAssociationReferenceName, new EntityReference(this.AGAssociationEntityReferenceNamespace, this.AGAssociationEntityReferenceName, catalog), false, 0U, 0U, 0, catalog);
		}

		// Token: 0x0401A3AD RID: 107437
		private string agAssociationReferenceName;

		// Token: 0x0401A3AE RID: 107438
		private string agAssociationEntityReferenceName;

		// Token: 0x0401A3AF RID: 107439
		private string agAssociationEntityReferenceNamespace;
	}
}
