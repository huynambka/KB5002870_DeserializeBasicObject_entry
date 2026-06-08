using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005F8 RID: 1528
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "LicenseErrorType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum LicenseErrorType
	{
		// Token: 0x04002628 RID: 9768
		[EnumMember]
		MutuallyExclusiveViolation,
		// Token: 0x04002629 RID: 9769
		[EnumMember]
		DependencyViolation,
		// Token: 0x0400262A RID: 9770
		[EnumMember]
		ProhibitedInUsageLocationViolation,
		// Token: 0x0400262B RID: 9771
		[EnumMember]
		RestrictedInUsageLocationViolation,
		// Token: 0x0400262C RID: 9772
		[EnumMember]
		OnPremiseMailboxViolation,
		// Token: 0x0400262D RID: 9773
		[EnumMember]
		Other
	}
}
