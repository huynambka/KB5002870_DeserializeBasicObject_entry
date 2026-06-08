using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector;

internal class InvalidCredentialsException : SearchException
{
	internal InvalidCredentialsException()
		: base(ErrorCode.CONNECTOR_E_INVALID_CREDENTIALS, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCredentialsExceptionMessage, CultureInfo.InvariantCulture)))
	{
	}

	internal InvalidCredentialsException(Exception innerException)
		: base(ErrorCode.CONNECTOR_E_INVALID_CREDENTIALS, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCredentialsExceptionMessage, CultureInfo.InvariantCulture)), innerException)
	{
	}
}
