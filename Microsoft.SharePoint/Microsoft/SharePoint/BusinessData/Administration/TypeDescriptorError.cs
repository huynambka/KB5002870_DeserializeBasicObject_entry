using System;
using System.Security.Permissions;
using Microsoft.SharePoint.BusinessData.SharedService;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration
{
	// Token: 0x020035AB RID: 13739
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public abstract class TypeDescriptorError : ParameterError
	{
		// Token: 0x0601FF43 RID: 130883 RVA: 0x00B137D0 File Offset: 0x00B119D0
		protected TypeDescriptorError(ActivationErrorRecordStruct errorStruct)
			: base(errorStruct)
		{
			this.containingTypeDescriptorName = errorStruct.ContainingTypeDescriptorName;
			this.containingTypeDescriptorId = errorStruct.ContainingTypeDescriptorId;
		}

		// Token: 0x0601FF44 RID: 130884 RVA: 0x00B137F1 File Offset: 0x00B119F1
		public override MetadataObject GetObjectInError(AdministrationMetadataCatalog catalog)
		{
			if (base.ErrorObject == null)
			{
				base.ErrorObject = TypeDescriptor.GetById(this.containingTypeDescriptorId, catalog);
			}
			return base.ErrorObject;
		}

		// Token: 0x1700A414 RID: 42004
		// (get) Token: 0x0601FF45 RID: 130885 RVA: 0x00B13813 File Offset: 0x00B11A13
		protected string ContainingTypeDescriptorName
		{
			get
			{
				return this.containingTypeDescriptorName;
			}
		}

		// Token: 0x1700A415 RID: 42005
		// (get) Token: 0x0601FF46 RID: 130886 RVA: 0x00B1381B File Offset: 0x00B11A1B
		protected uint ContainingTypeDescriptorId
		{
			get
			{
				return this.containingTypeDescriptorId;
			}
		}

		// Token: 0x0401A3A1 RID: 107425
		private string containingTypeDescriptorName;

		// Token: 0x0401A3A2 RID: 107426
		private uint containingTypeDescriptorId;
	}
}
