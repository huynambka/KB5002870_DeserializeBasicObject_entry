using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F0 RID: 1520
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DebuggerStepThrough]
	[DataContract(Name = "ReferencedObject", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal class ReferencedObject : IExtensibleDataObject
	{
		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06003770 RID: 14192 RVA: 0x001F988B File Offset: 0x001F7A8B
		// (set) Token: 0x06003771 RID: 14193 RVA: 0x001F9893 File Offset: 0x001F7A93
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

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06003772 RID: 14194 RVA: 0x001F989C File Offset: 0x001F7A9C
		// (set) Token: 0x06003773 RID: 14195 RVA: 0x001F98A4 File Offset: 0x001F7AA4
		[DataMember]
		public string CommonName
		{
			get
			{
				return this.CommonNameField;
			}
			set
			{
				this.CommonNameField = value;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06003774 RID: 14196 RVA: 0x001F98AD File Offset: 0x001F7AAD
		// (set) Token: 0x06003775 RID: 14197 RVA: 0x001F98B5 File Offset: 0x001F7AB5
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

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06003776 RID: 14198 RVA: 0x001F98BE File Offset: 0x001F7ABE
		// (set) Token: 0x06003777 RID: 14199 RVA: 0x001F98C6 File Offset: 0x001F7AC6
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

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06003778 RID: 14200 RVA: 0x001F98CF File Offset: 0x001F7ACF
		// (set) Token: 0x06003779 RID: 14201 RVA: 0x001F98D7 File Offset: 0x001F7AD7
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

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x0600377A RID: 14202 RVA: 0x001F98E0 File Offset: 0x001F7AE0
		// (set) Token: 0x0600377B RID: 14203 RVA: 0x001F98E8 File Offset: 0x001F7AE8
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

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x0600377C RID: 14204 RVA: 0x001F98F1 File Offset: 0x001F7AF1
		// (set) Token: 0x0600377D RID: 14205 RVA: 0x001F98F9 File Offset: 0x001F7AF9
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

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x0600377E RID: 14206 RVA: 0x001F9902 File Offset: 0x001F7B02
		// (set) Token: 0x0600377F RID: 14207 RVA: 0x001F990A File Offset: 0x001F7B0A
		[DataMember]
		public ReferencedObjectType ObjectType
		{
			get
			{
				return this.ObjectTypeField;
			}
			set
			{
				this.ObjectTypeField = value;
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06003780 RID: 14208 RVA: 0x001F9913 File Offset: 0x001F7B13
		// (set) Token: 0x06003781 RID: 14209 RVA: 0x001F991B File Offset: 0x001F7B1B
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

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06003782 RID: 14210 RVA: 0x001F9924 File Offset: 0x001F7B24
		// (set) Token: 0x06003783 RID: 14211 RVA: 0x001F992C File Offset: 0x001F7B2C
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

		// Token: 0x040025E6 RID: 9702
		private ExtensionDataObject extensionDataField;

		// Token: 0x040025E7 RID: 9703
		private string CommonNameField;

		// Token: 0x040025E8 RID: 9704
		private string DisplayNameField;

		// Token: 0x040025E9 RID: 9705
		private string EmailAddressField;

		// Token: 0x040025EA RID: 9706
		private bool? IsLicensedField;

		// Token: 0x040025EB RID: 9707
		private DateTime? LastDirSyncTimeField;

		// Token: 0x040025EC RID: 9708
		private Guid? ObjectIdField;

		// Token: 0x040025ED RID: 9709
		private ReferencedObjectType ObjectTypeField;

		// Token: 0x040025EE RID: 9710
		private ProvisioningStatus? OverallProvisioningStatusField;

		// Token: 0x040025EF RID: 9711
		private ValidationStatus? ValidationStatusField;
	}
}
