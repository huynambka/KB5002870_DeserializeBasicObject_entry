using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200059E RID: 1438
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "ServicePrincipalCredentialType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	internal enum ServicePrincipalCredentialType
	{
		// Token: 0x040023A6 RID: 9126
		[EnumMember]
		Other,
		// Token: 0x040023A7 RID: 9127
		[EnumMember]
		Asymmetric,
		// Token: 0x040023A8 RID: 9128
		[EnumMember]
		Symmetric,
		// Token: 0x040023A9 RID: 9129
		[EnumMember]
		Password
	}
}
