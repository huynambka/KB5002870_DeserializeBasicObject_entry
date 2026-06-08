using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AF RID: 1455
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "RoleMember", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class RoleMember : IExtensibleDataObject
	{
		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x0600350E RID: 13582 RVA: 0x001F8463 File Offset: 0x001F6663
		// (set) Token: 0x0600350F RID: 13583 RVA: 0x001F846B File Offset: 0x001F666B
		public ExtensionDataObject ExtensionData
		{
			get
			{
				return this.extensionDataField;
			}
			set
			{
				this.extensionDataField = value;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06003510 RID: 13584 RVA: 0x001F8474 File Offset: 0x001F6674
		// (set) Token: 0x06003511 RID: 13585 RVA: 0x001F847C File Offset: 0x001F667C
		[DataMember]
		public string DisplayName
		{
			get
			{
				return this.DisplayNameField;
			}
			set
			{
				this.DisplayNameField = value;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06003512 RID: 13586 RVA: 0x001F8485 File Offset: 0x001F6685
		// (set) Token: 0x06003513 RID: 13587 RVA: 0x001F848D File Offset: 0x001F668D
		[DataMember]
		public string EmailAddress
		{
			get
			{
				return this.EmailAddressField;
			}
			set
			{
				this.EmailAddressField = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06003514 RID: 13588 RVA: 0x001F8496 File Offset: 0x001F6696
		// (set) Token: 0x06003515 RID: 13589 RVA: 0x001F849E File Offset: 0x001F669E
		[DataMember]
		public bool? IsLicensed
		{
			get
			{
				return this.IsLicensedField;
			}
			set
			{
				this.IsLicensedField = value;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06003516 RID: 13590 RVA: 0x001F84A7 File Offset: 0x001F66A7
		// (set) Token: 0x06003517 RID: 13591 RVA: 0x001F84AF File Offset: 0x001F66AF
		[DataMember]
		public DateTime? LastDirSyncTime
		{
			get
			{
				return this.LastDirSyncTimeField;
			}
			set
			{
				this.LastDirSyncTimeField = value;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06003518 RID: 13592 RVA: 0x001F84B8 File Offset: 0x001F66B8
		// (set) Token: 0x06003519 RID: 13593 RVA: 0x001F84C0 File Offset: 0x001F66C0
		[DataMember]
		public Guid? ObjectId
		{
			get
			{
				return this.ObjectIdField;
			}
			set
			{
				this.ObjectIdField = value;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x0600351A RID: 13594 RVA: 0x001F84C9 File Offset: 0x001F66C9
		// (set) Token: 0x0600351B RID: 13595 RVA: 0x001F84D1 File Offset: 0x001F66D1
		[DataMember]
		public ProvisioningStatus? OverallProvisioningStatus
		{
			get
			{
				return this.OverallProvisioningStatusField;
			}
			set
			{
				this.OverallProvisioningStatusField = value;
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x0600351C RID: 13596 RVA: 0x001F84DA File Offset: 0x001F66DA
		// (set) Token: 0x0600351D RID: 13597 RVA: 0x001F84E2 File Offset: 0x001F66E2
		[DataMember]
		public RoleMemberType RoleMemberType
		{
			get
			{
				return this.RoleMemberTypeField;
			}
			set
			{
				this.RoleMemberTypeField = value;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x0600351E RID: 13598 RVA: 0x001F84EB File Offset: 0x001F66EB
		// (set) Token: 0x0600351F RID: 13599 RVA: 0x001F84F3 File Offset: 0x001F66F3
		[DataMember]
		public StrongAuthenticationRequirement[] StrongAuthenticationRequirements
		{
			get
			{
				return this.StrongAuthenticationRequirementsField;
			}
			set
			{
				this.StrongAuthenticationRequirementsField = value;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06003520 RID: 13600 RVA: 0x001F84FC File Offset: 0x001F66FC
		// (set) Token: 0x06003521 RID: 13601 RVA: 0x001F8504 File Offset: 0x001F6704
		[DataMember]
		public ValidationStatus? ValidationStatus
		{
			get
			{
				return this.ValidationStatusField;
			}
			set
			{
				this.ValidationStatusField = value;
			}
		}

		// Token: 0x04002484 RID: 9348
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002485 RID: 9349
		private string DisplayNameField;

		// Token: 0x04002486 RID: 9350
		private string EmailAddressField;

		// Token: 0x04002487 RID: 9351
		private bool? IsLicensedField;

		// Token: 0x04002488 RID: 9352
		private DateTime? LastDirSyncTimeField;

		// Token: 0x04002489 RID: 9353
		private Guid? ObjectIdField;

		// Token: 0x0400248A RID: 9354
		private ProvisioningStatus? OverallProvisioningStatusField;

		// Token: 0x0400248B RID: 9355
		private RoleMemberType RoleMemberTypeField;

		// Token: 0x0400248C RID: 9356
		private StrongAuthenticationRequirement[] StrongAuthenticationRequirementsField;

		// Token: 0x0400248D RID: 9357
		private ValidationStatus? ValidationStatusField;
	}
}
