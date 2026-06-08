using System;

namespace Microsoft.Office.Server.Administration;

internal sealed class LicensingException : Exception
{
	internal LicensingException(string message)
		: base(message)
	{
	}

	internal LicensingException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
