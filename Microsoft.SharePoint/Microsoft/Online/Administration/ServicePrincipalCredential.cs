using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200059C RID: 1436
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServicePrincipalCredential", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	internal class ServicePrincipalCredential : IExtensibleDataObject
	{
		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06003463 RID: 13411 RVA: 0x001F7EBB File Offset: 0x001F60BB
		// (set) Token: 0x06003464 RID: 13412 RVA: 0x001F7EC3 File Offset: 0x001F60C3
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

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06003465 RID: 13413 RVA: 0x001F7ECC File Offset: 0x001F60CC
		// (set) Token: 0x06003466 RID: 13414 RVA: 0x001F7ED4 File Offset: 0x001F60D4
		[DataMember]
		public byte[] ApplicationKeyIdentifier
		{
			get
			{
				return this.ApplicationKeyIdentifierField;
			}
			set
			{
				this.ApplicationKeyIdentifierField = value;
			}
		}

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06003467 RID: 13415 RVA: 0x001F7EDD File Offset: 0x001F60DD
		// (set) Token: 0x06003468 RID: 13416 RVA: 0x001F7EE5 File Offset: 0x001F60E5
		[DataMember]
		public DateTime? EndDate
		{
			get
			{
				return this.EndDateField;
			}
			set
			{
				this.EndDateField = value;
			}
		}

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06003469 RID: 13417 RVA: 0x001F7EEE File Offset: 0x001F60EE
		// (set) Token: 0x0600346A RID: 13418 RVA: 0x001F7EF6 File Offset: 0x001F60F6
		[DataMember]
		public Guid? KeyGroupId
		{
			get
			{
				return this.KeyGroupIdField;
			}
			set
			{
				this.KeyGroupIdField = value;
			}
		}

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x0600346B RID: 13419 RVA: 0x001F7EFF File Offset: 0x001F60FF
		// (set) Token: 0x0600346C RID: 13420 RVA: 0x001F7F07 File Offset: 0x001F6107
		[DataMember]
		public Guid? KeyId
		{
			get
			{
				return this.KeyIdField;
			}
			set
			{
				this.KeyIdField = value;
			}
		}

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x0600346D RID: 13421 RVA: 0x001F7F10 File Offset: 0x001F6110
		// (set) Token: 0x0600346E RID: 13422 RVA: 0x001F7F18 File Offset: 0x001F6118
		[DataMember]
		public byte[] KeyReference
		{
			get
			{
				return this.KeyReferenceField;
			}
			set
			{
				this.KeyReferenceField = value;
			}
		}

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x001F7F21 File Offset: 0x001F6121
		// (set) Token: 0x06003470 RID: 13424 RVA: 0x001F7F29 File Offset: 0x001F6129
		[DataMember]
		public DateTime? StartDate
		{
			get
			{
				return this.StartDateField;
			}
			set
			{
				this.StartDateField = value;
			}
		}

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06003471 RID: 13425 RVA: 0x001F7F32 File Offset: 0x001F6132
		// (set) Token: 0x06003472 RID: 13426 RVA: 0x001F7F3A File Offset: 0x001F613A
		[DataMember]
		public ServicePrincipalCredentialType Type
		{
			get
			{
				return this.TypeField;
			}
			set
			{
				this.TypeField = value;
			}
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x06003473 RID: 13427 RVA: 0x001F7F43 File Offset: 0x001F6143
		// (set) Token: 0x06003474 RID: 13428 RVA: 0x001F7F4B File Offset: 0x001F614B
		[DataMember]
		public ServicePrincipalCredentialUsage? Usage
		{
			get
			{
				return this.UsageField;
			}
			set
			{
				this.UsageField = value;
			}
		}

		// Token: 0x17000EFF RID: 3839
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x001F7F54 File Offset: 0x001F6154
		// (set) Token: 0x06003476 RID: 13430 RVA: 0x001F7F5C File Offset: 0x001F615C
		[DataMember]
		public string Value
		{
			get
			{
				return this.ValueField;
			}
			set
			{
				this.ValueField = value;
			}
		}

		// Token: 0x04002394 RID: 9108
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002395 RID: 9109
		private byte[] ApplicationKeyIdentifierField;

		// Token: 0x04002396 RID: 9110
		private DateTime? EndDateField;

		// Token: 0x04002397 RID: 9111
		private Guid? KeyGroupIdField;

		// Token: 0x04002398 RID: 9112
		private Guid? KeyIdField;

		// Token: 0x04002399 RID: 9113
		private byte[] KeyReferenceField;

		// Token: 0x0400239A RID: 9114
		private DateTime? StartDateField;

		// Token: 0x0400239B RID: 9115
		private ServicePrincipalCredentialType TypeField;

		// Token: 0x0400239C RID: 9116
		private ServicePrincipalCredentialUsage? UsageField;

		// Token: 0x0400239D RID: 9117
		private string ValueField;
	}
}
