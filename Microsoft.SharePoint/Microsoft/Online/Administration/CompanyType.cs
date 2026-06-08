using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005D1 RID: 1489
	[DataContract(Name = "CompanyType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum CompanyType
	{
		// Token: 0x04002577 RID: 9591
		[EnumMember]
		CompanyTenant,
		// Token: 0x04002578 RID: 9592
		[EnumMember]
		MicrosoftSupportTenant,
		// Token: 0x04002579 RID: 9593
		[EnumMember]
		SyndicatePartnerTenant,
		// Token: 0x0400257A RID: 9594
		[EnumMember]
		SupportPartnerTenant,
		// Token: 0x0400257B RID: 9595
		[EnumMember]
		ResellerPartnerTenant
	}
}
