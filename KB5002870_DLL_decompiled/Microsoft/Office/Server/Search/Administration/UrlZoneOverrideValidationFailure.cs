using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class UrlZoneOverrideValidationFailure : Exception
{
	public UrlZoneOverrideValidationFailure()
	{
	}

	public UrlZoneOverrideValidationFailure(string message)
		: base(message)
	{
	}

	public UrlZoneOverrideValidationFailure(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
