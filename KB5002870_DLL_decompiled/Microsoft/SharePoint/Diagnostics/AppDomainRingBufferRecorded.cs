using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class AppDomainRingBufferRecorded : SqlExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public long AppDomainAddress { get; set; }

	public ushort DatabaseId { get; set; }

	public uint OwnerId { get; set; }

	public int Generation { get; set; }

	public uint References { get; set; }

	public uint WeakReferences { get; set; }

	public long TaskAddress { get; set; }

	public string Action { get; set; }

	public string Type { get; set; }

	public string State { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.app_domain_ring_buffer_recorded";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			AppDomainAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			OwnerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			Generation = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			References = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			WeakReferences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TaskAddress = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Action = value;
			break;
		case 10:
			Type = value;
			break;
		case 11:
			State = value;
			break;
		case 12:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
