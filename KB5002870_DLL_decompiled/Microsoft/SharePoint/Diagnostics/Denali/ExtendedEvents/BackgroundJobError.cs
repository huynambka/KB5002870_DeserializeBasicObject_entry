using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BackgroundJobError : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint IndexId { get; set; }

	public SqlserverQpJobFailureType JobFailureType { get; set; }

	public int ErrorNumber { get; set; }

	public int ErrorSeverity { get; set; }

	public int ErrorState { get; set; }

	public int JobId { get; set; }

	public SqlserverQpJobType JobType { get; set; }

	public ulong Duration { get; set; }

	public ushort Retries { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.background_job_error";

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
			JobFailureType = (SqlserverQpJobFailureType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ErrorSeverity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			JobId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			JobType = (SqlserverQpJobType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Retries = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			DatabaseName = value;
			break;
		}
	}
}
