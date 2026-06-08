using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000597 RID: 1431
	[DataContract(Name = "UserEnabledFilter", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum UserEnabledFilter
	{
		// Token: 0x04002383 RID: 9091
		[EnumMember]
		All,
		// Token: 0x04002384 RID: 9092
		[EnumMember]
		EnabledOnly,
		// Token: 0x04002385 RID: 9093
		[EnumMember]
		DisabledOnly
	}
}
