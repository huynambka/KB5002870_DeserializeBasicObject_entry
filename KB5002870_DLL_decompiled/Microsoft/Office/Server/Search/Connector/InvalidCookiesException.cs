using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector;

internal class InvalidCookiesException : SearchException
{
	internal InvalidCookiesException()
		: base(ErrorCode.CONNECTOR_E_INVALID_COOKIES, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCookiesExceptionMessage, CultureInfo.InvariantCulture)))
	{
	}

	internal InvalidCookiesException(Exception innerException)
		: base(ErrorCode.CONNECTOR_E_INVALID_COOKIES, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCookiesExceptionMessage, CultureInfo.InvariantCulture)), innerException)
	{
	}
}
