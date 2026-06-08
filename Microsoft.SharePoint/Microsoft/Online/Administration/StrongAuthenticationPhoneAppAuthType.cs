using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration
{
	// Token: 0x020005C1 RID: 1473
	[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
	[DataContract(Name = "StrongAuthenticationPhoneAppAuthType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
	[Flags]
	internal enum StrongAuthenticationPhoneAppAuthType
	{
		// Token: 0x0400250F RID: 9487
		[EnumMember]
		Notification = 1,
		// Token: 0x04002510 RID: 9488
		[EnumMember]
		OTP = 2
	}
}
