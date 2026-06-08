using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.ApplicationServices;

[Serializable]
internal class SPGenericOAuthException : SPOAuthException
{
	public SPGenericOAuthException()
		: base("invalid_client", SPOAuthErrorCode.GenericException, SPResource.GetString(CultureInfo.InvariantCulture, "GenericOAuthErrorOccured"), 403)
	{
	}

	public SPGenericOAuthException(Exception innerException)
		: base("invalid_client", SPOAuthErrorCode.GenericException, SPResource.GetString(CultureInfo.InvariantCulture, "GenericOAuthErrorOccured"), 403, innerException)
	{
	}

	protected SPGenericOAuthException(SerializationInfo serializationInfo, StreamingContext streamingContext)
		: base(serializationInfo, streamingContext)
	{
	}
}
