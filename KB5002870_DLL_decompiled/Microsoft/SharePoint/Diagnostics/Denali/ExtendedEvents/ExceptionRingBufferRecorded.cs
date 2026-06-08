using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExceptionRingBufferRecorded : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ulong Timestamp { get; set; }

	public string TaskAddress { get; set; }

	public int ErrorNumber { get; set; }

	public int Severity { get; set; }

	public int State { get; set; }

	public bool UserDefined { get; set; }

	public SqlosExceptionOrigin Origin { get; set; }

	public long[] CallStack { get; set; }

	public override string EventName => "sqlos.exception_ring_buffer_recorded";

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
			TaskAddress = value;
			break;
		case 3:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Severity = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			State = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			UserDefined = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			Origin = (SqlosExceptionOrigin)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
			break;
		}
	}
}
