using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005AB RID: 1451
	[DataContract(Name = "GroupMemberType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum GroupMemberType
	{
		// Token: 0x040023FB RID: 9211
		[EnumMember]
		User,
		// Token: 0x040023FC RID: 9212
		[EnumMember]
		Group,
		// Token: 0x040023FD RID: 9213
		[EnumMember]
		Contact,
		// Token: 0x040023FE RID: 9214
		[EnumMember]
		ServicePrincipal,
		// Token: 0x040023FF RID: 9215
		[EnumMember]
		Other
	}
}
