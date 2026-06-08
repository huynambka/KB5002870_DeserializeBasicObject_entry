using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005CF RID: 1487
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ContractType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum ContractType
	{
		// Token: 0x04002566 RID: 9574
		[EnumMember]
		MicrosoftSupportContract,
		// Token: 0x04002567 RID: 9575
		[EnumMember]
		SyndicationSupportContract,
		// Token: 0x04002568 RID: 9576
		[EnumMember]
		SupportPartnerContract,
		// Token: 0x04002569 RID: 9577
		[EnumMember]
		ResellerPartnerContract
	}
}
