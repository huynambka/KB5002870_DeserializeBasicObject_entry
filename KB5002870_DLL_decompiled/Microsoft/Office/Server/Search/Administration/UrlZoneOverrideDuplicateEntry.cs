using System;

namespace Microsoft.Office.Server.Search.Administration;

internal class UrlZoneOverrideDuplicateEntry : Exception
{
	public UrlZoneOverrideDuplicateEntry()
	{
	}

	public UrlZoneOverrideDuplicateEntry(string message)
		: base(message)
	{
	}

	public UrlZoneOverrideDuplicateEntry(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
