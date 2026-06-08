using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure;

[DataContract]
public sealed class AccessDeniedExceptionState : BdcExceptionState
{
	[DataMember]
	internal string CurrentIdentity;

	[DataMember]
	internal string SecurableObjectTypeName;

	[DataMember]
	internal string SecurableObjectName;

	public override BdcException ReconstructException => new AccessDeniedException(this);
}
