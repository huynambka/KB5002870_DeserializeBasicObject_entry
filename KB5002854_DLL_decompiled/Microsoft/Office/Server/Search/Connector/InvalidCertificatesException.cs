using System;
using System.Globalization;

namespace Microsoft.Office.Server.Search.Connector;

internal class InvalidCertificatesException : SearchException
{
	internal InvalidCertificatesException()
		: base(ErrorCode.CONNECTOR_E_INVALID_CERTIFICATES, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCertificatesExceptionMessage, CultureInfo.InvariantCulture)))
	{
	}

	internal InvalidCertificatesException(Exception innerException)
		: base(ErrorCode.CONNECTOR_E_INVALID_CERTIFICATES, SearchException.FormatError(StringResourceManager.GetStringWithCultureInfo(LocStringId.ConnectorFramework_InvalidCertificatesExceptionMessage, CultureInfo.InvariantCulture)), innerException)
	{
	}
}
