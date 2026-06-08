using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.Telemetry;

[DataContract]
public class PerfEntityMetric : AEntityMetric, IPerfEntityMetric, IEntityMetric
{
	private Func<DateTime> _getStartTimeUtc;

	private Func<DateTime> _getEndTimeUtc;

	[DataMember]
	private DateTime _startTimeUtc;

	[DataMember]
	private DateTime _endTimeUtc;

	internal DateTime StartTimeUtc => _startTimeUtc;

	internal DateTime EndTimeUtc => _endTimeUtc;

	public override string Type => "DurationMs";

	public int DurationMs => checked((int)(_endTimeUtc - _startTimeUtc).TotalMilliseconds);

	public PerfEntityMetric(string name)
		: base(name)
	{
		SetTimeCallbacks();
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		SetTimeCallbacks();
	}

	internal void SetTimeCallbacks(Func<DateTime> getStartTimeUtc = null, Func<DateTime> getEndTimeUtc = null)
	{
		_getStartTimeUtc = getStartTimeUtc ?? ((Func<DateTime>)(() => DateTime.UtcNow));
		_getEndTimeUtc = getEndTimeUtc ?? ((Func<DateTime>)(() => DateTime.UtcNow));
	}

	public void Start()
	{
		_startTimeUtc = _getStartTimeUtc();
	}

	public void End()
	{
		_endTimeUtc = _getEndTimeUtc();
	}

	public MetricScope StartScope()
	{
		Start();
		return new MetricScope(End);
	}

	public override object GetValueAndReset()
	{
		return DurationMs;
	}
}
