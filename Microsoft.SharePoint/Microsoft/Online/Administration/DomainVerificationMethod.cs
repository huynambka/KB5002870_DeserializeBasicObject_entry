using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005DE RID: 1502
	[DataContract(Name = "DomainVerificationMethod", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum DomainVerificationMethod
	{
		// Token: 0x040025BB RID: 9659
		[EnumMember]
		None,
		// Token: 0x040025BC RID: 9660
		[EnumMember]
		DnsRecord,
		// Token: 0x040025BD RID: 9661
		[EnumMember]
		Email
	}
}
