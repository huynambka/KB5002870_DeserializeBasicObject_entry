using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector;

internal class BadRequestException : SearchException
{
	internal BadRequestException(Uri requestUri)
		: base(ErrorCode.PRTH_E_BAD_REQUEST, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_BadRequestExceptionMessage, CultureInfo.InvariantCulture), requestUri))
	{
	}

	internal BadRequestException(Uri requestUri, Exception innerException)
		: base(ErrorCode.PRTH_E_BAD_REQUEST, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_BadRequestExceptionMessage, CultureInfo.InvariantCulture), requestUri), innerException)
	{
	}
}
