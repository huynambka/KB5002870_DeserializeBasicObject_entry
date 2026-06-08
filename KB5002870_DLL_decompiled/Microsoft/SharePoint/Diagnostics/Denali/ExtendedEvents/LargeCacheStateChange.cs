using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LargeCacheStateChange : SqlDenaliExtendedEvent
{
	public string CacheAddress { get; set; }

	public string DescriptorAddress { get; set; }

	public string UserDataAddress { get; set; }

	public SqlosLargeCacheEntryState StartState { get; set; }

	public SqlosLargeCacheEntryState EndState { get; set; }

	public ulong SizeInPages { get; set; }

	public double TimeToGenerate { get; set; }

	public ulong UseCount { get; set; }

	public double AverageInterval { get; set; }

	public double ProbabilityOfReuse { get; set; }

	public double Value { get; set; }

	public override string EventName => "sqlos.large_cache_state_change";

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
			StartState = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EndState = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			TimeToGenerate = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			AverageInterval = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			ProbabilityOfReuse = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Value = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
