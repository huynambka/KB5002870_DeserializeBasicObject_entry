using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E1 RID: 1505
	[DataContract(Name = "DomainVerificationMode", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum DomainVerificationMode
	{
		// Token: 0x040025CF RID: 9679
		[EnumMember]
		DnsTxtRecord,
		// Token: 0x040025D0 RID: 9680
		[EnumMember]
		DnsMXRecord,
		// Token: 0x040025D1 RID: 9681
		[EnumMember]
		Other
	}
}
