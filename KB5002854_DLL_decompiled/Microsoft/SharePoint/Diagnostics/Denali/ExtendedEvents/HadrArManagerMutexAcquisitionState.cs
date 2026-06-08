using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrArManagerMutexAcquisitionState : SqlDenaliExtendedEvent
{
	public SqlserverHadrMutexAcquisitionState AcquisitionState { get; set; }

	public override string EventName => "sqlserver.hadr_ar_manager_mutex_acquisition_state";

	public override void SetData(int id, string value)
	{
		if (id == 0)
		{
			AcquisitionState = (SqlserverHadrMutexAcquisitionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
