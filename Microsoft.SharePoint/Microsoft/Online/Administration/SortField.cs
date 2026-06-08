using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000594 RID: 1428
	[DataContract(Name = "SortField", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum SortField
	{
		// Token: 0x04002379 RID: 9081
		[EnumMember]
		DisplayName,
		// Token: 0x0400237A RID: 9082
		[EnumMember]
		UserPrincipalName,
		// Token: 0x0400237B RID: 9083
		[EnumMember]
		None
	}
}
