using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D7 RID: 1495
	[DataContract(Name = "AuthorizedService", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum AuthorizedService
	{
		// Token: 0x0400259A RID: 9626
		[EnumMember]
		Blackberry,
		// Token: 0x0400259B RID: 9627
		[EnumMember]
		Other
	}
}
