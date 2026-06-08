using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C7 RID: 1479
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainAuthenticationType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum DomainAuthenticationType
	{
		// Token: 0x0400252B RID: 9515
		[EnumMember]
		Managed,
		// Token: 0x0400252C RID: 9516
		[EnumMember]
		Federated
	}
}
