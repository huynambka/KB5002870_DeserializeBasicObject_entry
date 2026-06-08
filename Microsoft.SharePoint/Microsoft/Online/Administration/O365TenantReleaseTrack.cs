using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000601 RID: 1537
	[DataContract(Name = "O365TenantReleaseTrack", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum O365TenantReleaseTrack
	{
		// Token: 0x04002681 RID: 9857
		[EnumMember]
		Other,
		// Token: 0x04002682 RID: 9858
		[EnumMember]
		FirstRelease,
		// Token: 0x04002683 RID: 9859
		[EnumMember]
		StagedRollout
	}
}
