using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C8 RID: 1480
	[DataContract(Name = "DomainCapabilities", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[Flags]
	internal enum DomainCapabilities
	{
		// Token: 0x0400252E RID: 9518
		[EnumMember]
		None = 0,
		// Token: 0x0400252F RID: 9519
		[EnumMember]
		Email = 1,
		// Token: 0x04002530 RID: 9520
		[EnumMember]
		Sharepoint = 2,
		// Token: 0x04002531 RID: 9521
		[EnumMember]
		OfficeCommunicationsOnline = 4,
		// Token: 0x04002532 RID: 9522
		[EnumMember]
		SharepointDefault = 8,
		// Token: 0x04002533 RID: 9523
		[EnumMember]
		FullRedelegation = 16,
		// Token: 0x04002534 RID: 9524
		[EnumMember]
		SharePointPublic = 128,
		// Token: 0x04002535 RID: 9525
		[EnumMember]
		OrgIdAuthentication = 256,
		// Token: 0x04002536 RID: 9526
		[EnumMember]
		Yammer = 512,
		// Token: 0x04002537 RID: 9527
		[EnumMember]
		Intune = 1024,
		// Token: 0x04002538 RID: 9528
		[EnumMember]
		All = 1951
	}
}
