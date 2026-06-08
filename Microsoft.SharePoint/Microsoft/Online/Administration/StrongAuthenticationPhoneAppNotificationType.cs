using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C2 RID: 1474
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "StrongAuthenticationPhoneAppNotificationType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum StrongAuthenticationPhoneAppNotificationType
	{
		// Token: 0x04002512 RID: 9490
		[EnumMember]
		Unspecified,
		// Token: 0x04002513 RID: 9491
		[EnumMember]
		Invalid,
		// Token: 0x04002514 RID: 9492
		[EnumMember]
		APNS,
		// Token: 0x04002515 RID: 9493
		[EnumMember]
		C2DM,
		// Token: 0x04002516 RID: 9494
		[EnumMember]
		GCM,
		// Token: 0x04002517 RID: 9495
		[EnumMember]
		MPNS,
		// Token: 0x04002518 RID: 9496
		[EnumMember]
		BPS
	}
}
