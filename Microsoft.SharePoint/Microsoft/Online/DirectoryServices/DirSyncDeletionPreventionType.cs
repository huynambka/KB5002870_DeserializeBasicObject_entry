using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.DirectoryServices
{
	// Token: 0x0200061A RID: 1562
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DirSyncDeletionPreventionType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.DirectoryServices")]
	internal enum DirSyncDeletionPreventionType
	{
		// Token: 0x040026E1 RID: 9953
		[EnumMember]
		Disabled,
		// Token: 0x040026E2 RID: 9954
		[EnumMember]
		EnabledForCount,
		// Token: 0x040026E3 RID: 9955
		[EnumMember]
		EnabledForPercentage
	}
}
