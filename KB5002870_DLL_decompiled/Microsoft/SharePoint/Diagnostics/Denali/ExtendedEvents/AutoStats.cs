using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AutoStats : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint IndexId { get; set; }

	public int JobId { get; set; }

	public SqlserverQpJobType JobType { get; set; }

	public SqlserverStatisticsUpdateStatus Status { get; set; }

	public ulong Duration { get; set; }

	public ushort Retries { get; set; }

	public bool Success { get; set; }

	public int LastError { get; set; }

	public uint Count { get; set; }

	public string StatisticsList { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.auto_stats";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			JobId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			JobType = (SqlserverQpJobType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Status = (SqlserverStatisticsUpdateStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Retries = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Success = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			LastError = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Count = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			StatisticsList = value;
			break;
		case 12:
			DatabaseName = value;
			break;
		}
	}
}
