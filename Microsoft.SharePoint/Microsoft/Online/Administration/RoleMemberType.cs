using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B0 RID: 1456
	[DataContract(Name = "RoleMemberType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum RoleMemberType
	{
		// Token: 0x0400248F RID: 9359
		[EnumMember]
		User,
		// Token: 0x04002490 RID: 9360
		[EnumMember]
		Group,
		// Token: 0x04002491 RID: 9361
		[EnumMember]
		ServicePrincipal,
		// Token: 0x04002492 RID: 9362
		[EnumMember]
		Other
	}
}
