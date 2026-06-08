using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000586 RID: 1414
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "UserViewType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum UserViewType
	{
		// Token: 0x0400234C RID: 9036
		[EnumMember]
		AllEnabledUsers,
		// Token: 0x0400234D RID: 9037
		[EnumMember]
		AllDisabledUsers,
		// Token: 0x0400234E RID: 9038
		[EnumMember]
		AllUnlicensedUsers,
		// Token: 0x0400234F RID: 9039
		[EnumMember]
		AllUsersWithErrors,
		// Token: 0x04002350 RID: 9040
		[EnumMember]
		CustomView
	}
}
