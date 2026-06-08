using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LargeCacheSweep : SqlDenaliExtendedEvent
{
	public string CacheAddress { get; set; }

	public ulong EntriesSwept { get; set; }

	public ulong EntriesEvicted { get; set; }

	public ulong PagesSwept { get; set; }

	public ulong PagesEvicted { get; set; }

	public bool SimulationSweep { get; set; }

	public override string EventName => "sqlos.large_cache_sweep";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CacheAddress = value;
			break;
		case 1:
			EntriesSwept = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			EntriesEvicted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PagesSwept = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PagesEvicted = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			SimulationSweep = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
