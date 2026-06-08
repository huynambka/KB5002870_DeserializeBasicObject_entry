using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AC RID: 13740
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class UnboundIdentifierReferenceError : TypeDescriptorError
	{
		// Token: 0x0601FF47 RID: 130887 RVA: 0x00B13823 File Offset: 0x00B11A23
		internal UnboundIdentifierReferenceError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.tDIDReferenceName = errorStruct.TDIDReferenceName;
			this.tDIDTypeName = errorStruct.TDIDReferenceTypeName;
			this.tDIDEntityReferenceName = errorStruct.TDIDEntityReferenceName;
			this.tDIDEntityReferenceNamespace = errorStruct.TDIDEntityReferenceNamespace;
		}

		// Token: 0x0601FF48 RID: 130888 RVA: 0x00B1385C File Offset: 0x00B11A5C
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_EntityActivate_UnboundIdentifierReferencesRemainAfterActivation"), new object[]
			{
				base.ContainingTypeDescriptorName,
				base.ContainingParameterName,
				base.ContainingMethodName,
				base.ContainingEntityName,
				base.ContainingEntityVersion.ToString(),
				base.ContainingEntityNamespace,
				this.TDIDReferenceName,
				this.TDIDTypeName,
				this.TDIDEntityReferenceName,
				this.TDIDEntityReferenceNamespace
			});
		}

		// Token: 0x1700A416 RID: 42006
		// (get) Token: 0x0601FF49 RID: 130889 RVA: 0x00B138EB File Offset: 0x00B11AEB
		protected string TDIDReferenceName
		{
			get
			{
				return this.tDIDReferenceName;
			}
		}

		// Token: 0x1700A417 RID: 42007
		// (get) Token: 0x0601FF4A RID: 130890 RVA: 0x00B138F3 File Offset: 0x00B11AF3
		protected string TDIDTypeName
		{
			get
			{
				return this.tDIDTypeName;
			}
		}

		// Token: 0x1700A418 RID: 42008
		// (get) Token: 0x0601FF4B RID: 130891 RVA: 0x00B138FB File Offset: 0x00B11AFB
		protected string TDIDEntityReferenceName
		{
			get
			{
				return this.tDIDEntityReferenceName;
			}
		}

		// Token: 0x1700A419 RID: 42009
		// (get) Token: 0x0601FF4C RID: 130892 RVA: 0x00B13903 File Offset: 0x00B11B03
		protected string TDIDEntityReferenceNamespace
		{
			get
			{
				return this.tDIDEntityReferenceNamespace;
			}
		}

		// Token: 0x0601FF4D RID: 130893 RVA: 0x00B1390B File Offset: 0x00B11B0B
		public IdentifierReference GetIdentifierReference(AdministrationMetadataCatalog catalog)
		{
			return new IdentifierReference(this.TDIDReferenceName, new EntityReference(this.TDIDEntityReferenceNamespace, this.TDIDEntityReferenceName, catalog), catalog);
		}

		// Token: 0x0401A3A3 RID: 107427
		private string tDIDReferenceName;

		// Token: 0x0401A3A4 RID: 107428
		private string tDIDTypeName;

		// Token: 0x0401A3A5 RID: 107429
		private string tDIDEntityReferenceName;

		// Token: 0x0401A3A6 RID: 107430
		private string tDIDEntityReferenceNamespace;
	}
}
