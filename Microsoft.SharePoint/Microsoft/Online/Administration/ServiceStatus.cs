using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BE RID: 1470
	[DebuggerStepThrough]
	[DataContract(Name = "ServiceStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ServiceStatus : IExtensibleDataObject
	{
		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x060035F8 RID: 13816 RVA: 0x001F8C22 File Offset: 0x001F6E22
		// (set) Token: 0x060035F9 RID: 13817 RVA: 0x001F8C2A File Offset: 0x001F6E2A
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

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x001F8C33 File Offset: 0x001F6E33
		// (set) Token: 0x060035FB RID: 13819 RVA: 0x001F8C3B File Offset: 0x001F6E3B
		[DataMember]
		public ProvisioningStatus ProvisioningStatus
		{
			get
			{
				return this.ProvisioningStatusField;
			}
			set
			{
				this.ProvisioningStatusField = value;
			}
		}

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x001F8C44 File Offset: 0x001F6E44
		// (set) Token: 0x060035FD RID: 13821 RVA: 0x001F8C4C File Offset: 0x001F6E4C
		[DataMember]
		public ServicePlan ServicePlan
		{
			get
			{
				return this.ServicePlanField;
			}
			set
			{
				this.ServicePlanField = value;
			}
		}

		// Token: 0x04002502 RID: 9474
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002503 RID: 9475
		private ProvisioningStatus ProvisioningStatusField;

		// Token: 0x04002504 RID: 9476
		private ServicePlan ServicePlanField;
	}
}
