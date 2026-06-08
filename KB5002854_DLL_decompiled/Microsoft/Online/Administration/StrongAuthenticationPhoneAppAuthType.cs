using System;
using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.Administration;

[DataContract(Name = "StrongAuthenticationPhoneAppAuthType", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.Administration")]
[Flags]
[GeneratedCode("System.Runtime.Serialization", "4.0.0.0")]
internal enum StrongAuthenticationPhoneAppAuthType
{
	[EnumMember]
	Notification = 1,
	[EnumMember]
	OTP = 2
}
