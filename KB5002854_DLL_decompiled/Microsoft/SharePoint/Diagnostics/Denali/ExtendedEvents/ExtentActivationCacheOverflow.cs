using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExtentActivationCacheOverflow : SqlDenaliExtendedEvent
{
	public uint CacheMaxCount { get; set; }

	public uint CurrentOverflowCount { get; set; }

	public override string EventName => "sqlserver.extent_activation_cache_overflow";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CacheMaxCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CurrentOverflowCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
