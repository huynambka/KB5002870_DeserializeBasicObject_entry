using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000606 RID: 1542
	[DataContract(Name = "SubscriptionStatus", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum SubscriptionStatus
	{
		// Token: 0x040026A2 RID: 9890
		[EnumMember]
		Enabled,
		// Token: 0x040026A3 RID: 9891
		[EnumMember]
		Warning,
		// Token: 0x040026A4 RID: 9892
		[EnumMember]
		Suspended,
		// Token: 0x040026A5 RID: 9893
		[EnumMember]
		Deleted,
		// Token: 0x040026A6 RID: 9894
		[EnumMember]
		LockedOut,
		// Token: 0x040026A7 RID: 9895
		[EnumMember]
		Other
	}
}
