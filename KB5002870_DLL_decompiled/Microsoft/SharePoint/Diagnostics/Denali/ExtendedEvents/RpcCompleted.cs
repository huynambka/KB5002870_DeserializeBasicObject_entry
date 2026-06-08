using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RpcCompleted : SqlDenaliExtendedEvent
{
	public ulong CpuTime { get; set; }

	public ulong Duration { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public SqlserverRpcReturnResult Result { get; set; }

	public ulong RowCount { get; set; }

	public SqlserverConnectionResetOption ConnectionResetOption { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public byte[] DataStream { get; set; }

	public string OutputParameters { get; set; }

	public override string EventName => "sqlserver.rpc_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
			Result = (SqlserverRpcReturnResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			RowCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ConnectionResetOption = (SqlserverConnectionResetOption)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			ObjectName = value;
			break;
		case 9:
			Statement = value;
			break;
		case 10:
			DataStream = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 11:
			OutputParameters = value;
			break;
		}
	}
}
