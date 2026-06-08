using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogreaderProcessFilestreamInfo : SqlDenaliExtendedEvent
{
	public SqlserverLogOp LogOperation { get; set; }

	public ulong FsiRowsetId { get; set; }

	public ulong FsiTxtFileIdLow { get; set; }

	public ulong FsiTxtFileIdHigh { get; set; }

	public int FsiColOffset { get; set; }

	public ulong FsiCurrentLsn { get; set; }

	public ulong FsiBaseLsn { get; set; }

	public ushort FsiFilegroupId { get; set; }

	public uint FsiDbId { get; set; }

	public uint FsiInfoFlags { get; set; }

	public ulong FsiSize { get; set; }

	public ulong FsiOffset { get; set; }

	public ulong FsiOldSize { get; set; }

	public ulong FsiNewSize { get; set; }

	public ulong LogRowsetId { get; set; }

	public ulong LogTxtFileIdLow { get; set; }

	public ulong LogTxtFileIdHigh { get; set; }

	public ulong LogCurrentLsn { get; set; }

	public ulong LogBaseLsn { get; set; }

	public ushort LogFilegroupId { get; set; }

	public uint LogDbId { get; set; }

	public string BeginLsn { get; set; }

	public string EndLsn { get; set; }

	public override string EventName => "sqlserver.logreader_process_filestream_info";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			LogOperation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			FsiRowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FsiTxtFileIdLow = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FsiTxtFileIdHigh = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			FsiColOffset = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			FsiCurrentLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			FsiBaseLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			FsiFilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			FsiDbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			FsiInfoFlags = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			FsiSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			FsiOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			FsiOldSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			FsiNewSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			LogRowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			LogTxtFileIdLow = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			LogTxtFileIdHigh = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			LogCurrentLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			LogBaseLsn = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			LogFilegroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			LogDbId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			BeginLsn = value;
			break;
		case 22:
			EndLsn = value;
			break;
		}
	}
}
