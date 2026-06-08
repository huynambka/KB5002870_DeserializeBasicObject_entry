using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060A RID: 1546
	[DataContract(Name = "TenantTakeoverStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum TenantTakeoverStatus
	{
		// Token: 0x040026B2 RID: 9906
		[EnumMember]
		None,
		// Token: 0x040026B3 RID: 9907
		[EnumMember]
		Scheduled,
		// Token: 0x040026B4 RID: 9908
		[EnumMember]
		InProgress,
		// Token: 0x040026B5 RID: 9909
		[EnumMember]
		Complete,
		// Token: 0x040026B6 RID: 9910
		[EnumMember]
		Failed
	}
}
