using System;

namespace Microsoft.Office.Web.Common;

public class AggregatePerfMeasurement : PerfMeasurement
{
	private int _countMeasurements;

	public override string MeasuredInfoForLog => "[Count:" + _countMeasurements + "]";

	public override bool DontLogOnEnd => true;

	public AggregatePerfMeasurement(PerfMeasurementId id, bool isSuccessfulDefault = true, string rootOperation = null)
		: base(id, isSuccessfulDefault, rootOperation)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public override void OnStart()
	{
		if (!_wasStarted)
		{
			_startTime = DateTime.UtcNow;
		}
		_stopwatch.Start();
		checked
		{
			_countMeasurements++;
		}
	}

	public override void OnEnd()
	{
		_stopwatch.Stop();
	}
}
