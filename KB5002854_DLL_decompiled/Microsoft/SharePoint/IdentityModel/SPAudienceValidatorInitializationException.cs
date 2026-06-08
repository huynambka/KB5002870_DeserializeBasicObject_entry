using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.IdentityModel;

[Serializable]
internal class SPAudienceValidatorInitializationException : Exception
{
	public SPAudienceValidatorInitializationException()
	{
	}

	protected SPAudienceValidatorInitializationException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
