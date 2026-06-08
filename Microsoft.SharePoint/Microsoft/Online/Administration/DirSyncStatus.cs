using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000600 RID: 1536
	[DataContract(Name = "DirSyncStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum DirSyncStatus
	{
		// Token: 0x0400267B RID: 9851
		[EnumMember]
		Disabled,
		// Token: 0x0400267C RID: 9852
		[EnumMember]
		Enabled,
		// Token: 0x0400267D RID: 9853
		[EnumMember]
		PendingEnabled,
		// Token: 0x0400267E RID: 9854
		[EnumMember]
		PendingDisabled,
		// Token: 0x0400267F RID: 9855
		[EnumMember]
		Other
	}
}
