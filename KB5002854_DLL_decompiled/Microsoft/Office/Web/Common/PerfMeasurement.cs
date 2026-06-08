namespace Microsoft.Office.Web.Common;

public class PerfMeasurement : OperationPerfMeasurement
{
	protected readonly PerfMeasurementId _id;

	public unsafe PerfMeasurement(PerfMeasurementId id, bool isSuccessfulDefault = true, string rootOperation = null)
		: base(((object)(*(PerfMeasurementId*)(&id))/*cast due to .constrained prefix*/).ToString(), isSuccessfulDefault, rootOperation)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		_id = id;
	}
}
