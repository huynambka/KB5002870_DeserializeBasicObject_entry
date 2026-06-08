using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000614 RID: 1556
	[DataContract(Name = "DomainDnsRecordError", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum DomainDnsRecordError
	{
		// Token: 0x040026D3 RID: 9939
		[EnumMember]
		Unknown,
		// Token: 0x040026D4 RID: 9940
		[EnumMember]
		ServiceUnlicensedOrPendingProvision
	}
}
