using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SqlStatementCompleted : SqlDenaliExtendedEvent
{
	public long Duration { get; set; }

	public ulong CpuTime { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public ulong RowCount { get; set; }

	public ulong LastRowCount { get; set; }

	public int LineNumber { get; set; }

	public int Offset { get; set; }

	public int OffsetEnd { get; set; }

	public string Statement { get; set; }

	public byte[] ParameterizedPlanHandle { get; set; }

	public override string EventName => "sqlserver.sql_statement_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			LastRowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			LineNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Offset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			OffsetEnd = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Statement = value;
			break;
		case 11:
			ParameterizedPlanHandle = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
