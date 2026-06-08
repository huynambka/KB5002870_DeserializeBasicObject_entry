using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AC RID: 1452
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ProvisioningStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum ProvisioningStatus
	{
		// Token: 0x04002401 RID: 9217
		[EnumMember]
		None,
		// Token: 0x04002402 RID: 9218
		[EnumMember]
		Success,
		// Token: 0x04002403 RID: 9219
		[EnumMember]
		Error,
		// Token: 0x04002404 RID: 9220
		[EnumMember]
		PendingInput,
		// Token: 0x04002405 RID: 9221
		[EnumMember]
		Disabled,
		// Token: 0x04002406 RID: 9222
		[EnumMember]
		PendingActivation
	}
}
