using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LargeCacheCachingDecision : SqlDenaliExtendedEvent
{
	public string CacheAddress { get; set; }

	public string DescriptorAddress { get; set; }

	public string UserDataAddress { get; set; }

	public bool IsInsertion { get; set; }

	public bool Decision { get; set; }

	public SqlosLargeCacheEntryState State { get; set; }

	public ulong SizeInPages { get; set; }

	public double TimeToGenerate { get; set; }

	public ulong UseCount { get; set; }

	public double AverageInterval { get; set; }

	public double ProbabilityOfReuse { get; set; }

	public double Value { get; set; }

	public double ValueOfMemory { get; set; }

	public override string EventName => "sqlos.large_cache_caching_decision";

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
			IsInsertion = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Decision = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			State = (SqlosLargeCacheEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			TimeToGenerate = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			AverageInterval = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			ProbabilityOfReuse = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			Value = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ValueOfMemory = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
