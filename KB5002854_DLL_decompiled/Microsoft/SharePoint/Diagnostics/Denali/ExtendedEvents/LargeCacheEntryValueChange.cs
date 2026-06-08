using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LargeCacheEntryValueChange : SqlDenaliExtendedEvent
{
	public string CacheAddress { get; set; }

	public string DescriptorAddress { get; set; }

	public string UserDataAddress { get; set; }

	public SqlosLargeCacheEntryState State { get; set; }

	public ulong SizeInPages { get; set; }

	public double TimeToGenerate { get; set; }

	public ulong UseCount { get; set; }

	public double AverageInterval { get; set; }

	public double TimeSinceLastUse { get; set; }

	public double ProbabilityOfReuse { get; set; }

	public double OldValue { get; set; }

	public double NewValue { get; set; }

	public override string EventName => "sqlos.large_cache_entry_value_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CacheAddress = value;
			break;
		case 1:
			DescriptorAddress = value;
			break;
		case 2:
			UserDataAddress = value;
			break;
		case 3:
			State = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TimeToGenerate = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			AverageInterval = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TimeSinceLastUse = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			ProbabilityOfReuse = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			OldValue = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			NewValue = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
