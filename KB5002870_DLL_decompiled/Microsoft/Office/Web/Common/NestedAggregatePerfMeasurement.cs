namespace Microsoft.Office.Web.Common;

public class NestedAggregatePerfMeasurement : AggregatePerfMeasurement
{
	private int _startedNestedMeasurements;

	public override bool AllowNestedMeasurement => true;

	public NestedAggregatePerfMeasurement(PerfMeasurementId id, bool isSuccessfulDefault = true, string rootOperation = null)
		: base(id)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public override void OnStart()
	{
		base.OnStart();
		checked
		{
			_startedNestedMeasurements++;
		}
	}

	public override void OnEnd()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		checked
		{
			if (_startedNestedMeasurements <= 0)
			{
				_hasError = true;
				Log.ShipAssertTag(4208074u, (LogCategory)385, false, "{0}: Calling end for nested measurement {1} but there are no active nested measurements. Performing no-op.", "PerfMeasurement", _id);
			}
			else
			{
				_startedNestedMeasurements--;
				if (_startedNestedMeasurements == 0)
				{
					base.OnEnd();
				}
			}
		}
	}
}
