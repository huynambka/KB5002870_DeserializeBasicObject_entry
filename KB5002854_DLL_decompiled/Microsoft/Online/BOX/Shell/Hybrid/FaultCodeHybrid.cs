using System.CodeDom.Compiler;
using System.Runtime.Serialization;

namespace Microsoft.Online.BOX.Shell.Hybrid;

[DataContract(Name = "FaultCodeHybrid", Namespace = "http://schemas.datacontract.org/2004/07/Microsoft.Online.BOX.Shell.Hybrid")]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
internal enum FaultCodeHybrid
{
	[EnumMember]
	InvalidCertificate,
	[EnumMember]
	InvalidHeader,
	[EnumMember]
	InvalidBrandInfo,
	[EnumMember]
	InvalidUserInfo,
	[EnumMember]
	InvalidOptions,
	[EnumMember]
	OperationFailure,
	[EnumMember]
	InvalidWorkloadId,
	[EnumMember]
	InvalidCultureName,
	[EnumMember]
	ParameterNotSupplied,
	[EnumMember]
	InvalidTenantInfo,
	[EnumMember]
	OperationDisabled
}
