using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200060C RID: 1548
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "DomainAvailability", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum DomainAvailability
	{
		// Token: 0x040026BB RID: 9915
		[EnumMember]
		AvailableImmediately,
		// Token: 0x040026BC RID: 9916
		[EnumMember]
		TakeoverScheduled,
		// Token: 0x040026BD RID: 9917
		[EnumMember]
		EmailVerifiedDomainTakeoverScheduled,
		// Token: 0x040026BE RID: 9918
		[EnumMember]
		Other
	}
}
