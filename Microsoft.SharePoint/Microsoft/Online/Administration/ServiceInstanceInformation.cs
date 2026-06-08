using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000602 RID: 1538
	[DataContract(Name = "ServiceInstanceInformation", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[DebuggerStepThrough]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal class ServiceInstanceInformation : IExtensibleDataObject
	{
		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x001FA214 File Offset: 0x001F8414
		// (set) Token: 0x06003891 RID: 14481 RVA: 0x001FA21C File Offset: 0x001F841C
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

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06003892 RID: 14482 RVA: 0x001FA225 File Offset: 0x001F8425
		// (set) Token: 0x06003893 RID: 14483 RVA: 0x001FA22D File Offset: 0x001F842D
		[DataMember]
		public string ServiceInstance
		{
			get
			{
				return this.ServiceInstanceField;
			}
			set
			{
				this.ServiceInstanceField = value;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06003894 RID: 14484 RVA: 0x001FA236 File Offset: 0x001F8436
		// (set) Token: 0x06003895 RID: 14485 RVA: 0x001FA23E File Offset: 0x001F843E
		[DataMember]
		public ServiceEndpoint[] ServiceInstanceEndpoints
		{
			get
			{
				return this.ServiceInstanceEndpointsField;
			}
			set
			{
				this.ServiceInstanceEndpointsField = value;
			}
		}

		// Token: 0x04002684 RID: 9860
		private ExtensionDataObject extensionDataField;

		// Token: 0x04002685 RID: 9861
		private string ServiceInstanceField;

		// Token: 0x04002686 RID: 9862
		private ServiceEndpoint[] ServiceInstanceEndpointsField;
	}
}
