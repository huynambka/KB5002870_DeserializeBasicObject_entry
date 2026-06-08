using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x02000598 RID: 1432
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "GroupType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum GroupType
	{
		// Token: 0x04002387 RID: 9095
		[EnumMember]
		DistributionList,
		// Token: 0x04002388 RID: 9096
		[EnumMember]
		Security,
		// Token: 0x04002389 RID: 9097
		[EnumMember]
		MailEnabledSecurity
	}
}
