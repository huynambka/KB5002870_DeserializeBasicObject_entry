using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x0200059F RID: 1439
	[DataContract(Name = "ServicePrincipalCredentialUsage", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	internal enum ServicePrincipalCredentialUsage
	{
		// Token: 0x040023AB RID: 9131
		[EnumMember]
		Other,
		// Token: 0x040023AC RID: 9132
		[EnumMember]
		Sign,
		// Token: 0x040023AD RID: 9133
		[EnumMember]
		Verify
	}
}
