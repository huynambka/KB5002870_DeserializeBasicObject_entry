using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PageCompressionTracing : SqlDenaliExtendedEvent
{
	public SqlserverEventOpcode Opcode { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public ulong RowsetId { get; set; }

	public ulong CallDuration { get; set; }

	public override string EventName => "sqlserver.page_compression_tracing";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			CallDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
