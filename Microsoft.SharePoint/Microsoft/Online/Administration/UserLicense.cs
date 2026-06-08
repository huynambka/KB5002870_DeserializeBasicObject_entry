using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B8 RID: 1464
	[DataContract(Name = "UserLicense", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class UserLicense : IExtensibleDataObject
	{
		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x001F8AAE File Offset: 0x001F6CAE
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x001F8AB6 File Offset: 0x001F6CB6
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

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x001F8ABF File Offset: 0x001F6CBF
		// (set) Token: 0x060035CF RID: 13775 RVA: 0x001F8AC7 File Offset: 0x001F6CC7
		[DataMember]
		public AccountSkuIdentifier AccountSku
		{
			get
			{
				return this.AccountSkuField;
			}
			set
			{
				this.AccountSkuField = value;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x060035D0 RID: 13776 RVA: 0x001F8AD0 File Offset: 0x001F6CD0
		// (set) Token: 0x060035D1 RID: 13777 RVA: 0x001F8AD8 File Offset: 0x001F6CD8
		[DataMember]
		public string AccountSkuId
		{
			get
			{
				return this.AccountSkuIdField;
			}
			set
			{
				this.AccountSkuIdField = value;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x001F8AE1 File Offset: 0x001F6CE1
		// (set) Token: 0x060035D3 RID: 13779 RVA: 0x001F8AE9 File Offset: 0x001F6CE9
		[DataMember]
		public Guid[] GroupsAssigningLicense
		{
			get
			{
				return this.GroupsAssigningLicenseField;
			}
			set
			{
				this.GroupsAssigningLicenseField = value;
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x001F8AF2 File Offset: 0x001F6CF2
		// (set) Token: 0x060035D5 RID: 13781 RVA: 0x001F8AFA File Offset: 0x001F6CFA
		[DataMember]
		public ServiceStatus[] ServiceStatus
		{
			get
			{
				return this.ServiceStatusField;
			}
			set
			{
				this.ServiceStatusField = value;
			}
		}

		// Token: 0x040024E4 RID: 9444
		private ExtensionDataObject extensionDataField;

		// Token: 0x040024E5 RID: 9445
		private AccountSkuIdentifier AccountSkuField;

		// Token: 0x040024E6 RID: 9446
		private string AccountSkuIdField;

		// Token: 0x040024E7 RID: 9447
		private Guid[] GroupsAssigningLicenseField;

		// Token: 0x040024E8 RID: 9448
		private ServiceStatus[] ServiceStatusField;
	}
}
