using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ConnectivityRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public SqlserverConnectivityRecordType Type { get; set; }

	public SqlserverConnectivityRecordSource Source { get; set; }

	public ushort SessionId { get; set; }

	public uint OsError { get; set; }

	public uint SniError { get; set; }

	public uint SniConsumerError { get; set; }

	public int SniProvider { get; set; }

	public uint State { get; set; }

	public ushort LocalPort { get; set; }

	public ushort RemotePort { get; set; }

	public uint TdsInputBufferError { get; set; }

	public uint TdsOutputBufferError { get; set; }

	public uint TdsInputBufferBytes { get; set; }

	public SqlserverConnectivityRecordTdsFlag TdsFlags { get; set; }

	public uint TotalLoginTimeMs { get; set; }

	public uint LoginTaskEnqueuedMs { get; set; }

	public uint NetworkWritesMs { get; set; }

	public uint NetworkReadsMs { get; set; }

	public uint SslProcessingMs { get; set; }

	public uint SspiProcessingMs { get; set; }

	public uint LoginTriggerAndResourceGovernorProcessingMs { get; set; }

	public Guid ConnectionId { get; set; }

	public Guid ConnectionPeerId { get; set; }

	public string LocalHost { get; set; }

	public string RemoteHost { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlserver.connectivity_ring_buffer_recorded";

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
			Type = (SqlserverConnectivityRecordType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Source = (SqlserverConnectivityRecordSource)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SessionId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			OsError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			SniError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			SniConsumerError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			SniProvider = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			State = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			LocalPort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			RemotePort = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			TdsInputBufferError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			TdsOutputBufferError = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			TdsInputBufferBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			TdsFlags = (SqlserverConnectivityRecordTdsFlag)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			TotalLoginTimeMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 17:
			LoginTaskEnqueuedMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 18:
			NetworkWritesMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 19:
			NetworkReadsMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 20:
			SslProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 21:
			SspiProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 22:
			LoginTriggerAndResourceGovernorProcessingMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 23:
			ConnectionId = Guid.Parse(value);
			break;
		case 24:
			ConnectionPeerId = Guid.Parse(value);
			break;
		case 25:
			LocalHost = value;
			break;
		case 26:
			RemoteHost = value;
			break;
		case 27:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
