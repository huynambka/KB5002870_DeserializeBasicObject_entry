using System.Runtime.Serialization;

namespace Microsoft.BusinessData.Infrastructure;

[DataContract]
[KnownType(typeof(AccessDeniedExceptionState))]
public class BdcExceptionState
{
	[DataMember]
	internal string Message;

	[DataMember]
	internal string ServerStackTrace;

	[DataMember]
	internal string InnerExceptionTypeFullName;

	[DataMember]
	internal string InnerExceptionToStringed;

	public virtual BdcException ReconstructException => new BdcException(this);
}
