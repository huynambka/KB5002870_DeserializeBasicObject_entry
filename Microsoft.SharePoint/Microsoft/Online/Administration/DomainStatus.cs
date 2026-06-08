using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C9 RID: 1481
	[DataContract(Name = "DomainStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum DomainStatus
	{
		// Token: 0x0400253A RID: 9530
		[EnumMember]
		Unverified,
		// Token: 0x0400253B RID: 9531
		[EnumMember]
		Verified,
		// Token: 0x0400253C RID: 9532
		[EnumMember]
		PendingDeletion
	}
}
