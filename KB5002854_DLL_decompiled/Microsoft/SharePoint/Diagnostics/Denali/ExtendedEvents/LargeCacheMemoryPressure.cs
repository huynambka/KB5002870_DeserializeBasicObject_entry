using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LargeCacheMemoryPressure : SqlDenaliExtendedEvent
{
	public string CacheAddress { get; set; }

	public string DescriptorAddress { get; set; }

	public string UserDataAddress { get; set; }

	public ulong SizeInPages { get; set; }

	public double TimeToGenerate { get; set; }

	public ulong UseCount { get; set; }

	public double AverageInterval { get; set; }

	public double ProbabilityOfReuse { get; set; }

	public double Value { get; set; }

	public ulong CutoffIndex { get; set; }

	public double BenefitCutoff { get; set; }

	public bool WasRemoved { get; set; }

	public override string EventName => "sqlos.large_cache_memory_pressure";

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
			SizeInPages = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TimeToGenerate = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			UseCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			AverageInterval = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ProbabilityOfReuse = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Value = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			CutoffIndex = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			BenefitCutoff = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			WasRemoved = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
