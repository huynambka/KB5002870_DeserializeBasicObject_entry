using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class UrlZoneOverrideMappingNotFound : Exception
{
	public UrlZoneOverrideMappingNotFound()
	{
	}

	public UrlZoneOverrideMappingNotFound(string message)
		: base(message)
	{
	}

	public UrlZoneOverrideMappingNotFound(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
