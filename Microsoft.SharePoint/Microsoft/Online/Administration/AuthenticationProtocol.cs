using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005E0 RID: 1504
	[DataContract(Name = "AuthenticationProtocol", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum AuthenticationProtocol
	{
		// Token: 0x040025CC RID: 9676
		[EnumMember]
		WsFed,
		// Token: 0x040025CD RID: 9677
		[EnumMember]
		Samlp
	}
}
