using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005BD RID: 1469
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum UserType
	{
		// Token: 0x040024FE RID: 9470
		[EnumMember]
		Other,
		// Token: 0x040024FF RID: 9471
		[EnumMember]
		Member,
		// Token: 0x04002500 RID: 9472
		[EnumMember]
		Guest,
		// Token: 0x04002501 RID: 9473
		[EnumMember]
		Viral
	}
}
