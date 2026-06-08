using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrArCriticalSectionEntryState : SqlDenaliExtendedEvent
{
	public SqlserverHadrCriticalSectionEntryState EntryState { get; set; }

	public string IdOrName { get; set; }

	public override string EventName => "sqlserver.hadr_ar_critical_section_entry_state";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			EntryState = (SqlserverHadrCriticalSectionEntryState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IdOrName = value;
			break;
		}
	}
}
