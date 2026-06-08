using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005B9 RID: 1465
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "O365UserReleaseTrack", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum O365UserReleaseTrack
	{
		// Token: 0x040024EA RID: 9450
		[EnumMember]
		Other,
		// Token: 0x040024EB RID: 9451
		[EnumMember]
		StagedRolloutOne,
		// Token: 0x040024EC RID: 9452
		[EnumMember]
		StagedRolloutTwo,
		// Token: 0x040024ED RID: 9453
		[EnumMember]
		Compass
	}
}
