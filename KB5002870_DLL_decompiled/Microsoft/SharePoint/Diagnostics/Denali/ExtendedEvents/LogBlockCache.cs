using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LogBlockCache : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong LogBlockId { get; set; }

	public ushort LogBlockSize { get; set; }

	public bool FromDisk { get; set; }

	public bool Incomplete { get; set; }

	public bool IsReadAhead { get; set; }

	public ulong PrivateConsumerId { get; set; }

	public string CacheBufferPointer { get; set; }

	public override string EventName => "sqlserver.log_block_cache";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			LogBlockSize = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FromDisk = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Incomplete = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			IsReadAhead = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			CacheBufferPointer = value;
			break;
		}
	}
}
