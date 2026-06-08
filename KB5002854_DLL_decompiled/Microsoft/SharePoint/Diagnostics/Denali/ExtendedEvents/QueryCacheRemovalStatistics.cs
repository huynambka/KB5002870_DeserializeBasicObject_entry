using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class QueryCacheRemovalStatistics : SqlDenaliExtendedEvent
{
	public ulong RecompileCount { get; set; }

	public SqlserverStatisticObjectType CompiledObjectType { get; set; }

	public int CompiledObjectId { get; set; }

	public int BeginOffset { get; set; }

	public int EndOffset { get; set; }

	public byte[] PlanHandle { get; set; }

	public byte[] SqlHandle { get; set; }

	public string ExecutionStatistics { get; set; }

	public override string EventName => "sqlserver.query_cache_removal_statistics";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			RecompileCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CompiledObjectType = (SqlserverStatisticObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			CompiledObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			BeginOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EndOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			PlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 6:
			SqlHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 7:
			ExecutionStatistics = value;
			break;
		}
	}
}
