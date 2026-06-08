using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrAgConfigDataMutexAcquisitionState : SqlDenaliExtendedEvent
{
	public SqlserverHadrMutexAcquisitionState AcquisitionState { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_ag_config_data_mutex_acquisition_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			AcquisitionState = (SqlserverHadrMutexAcquisitionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IdOrName = value;
			break;
		}
	}
}
