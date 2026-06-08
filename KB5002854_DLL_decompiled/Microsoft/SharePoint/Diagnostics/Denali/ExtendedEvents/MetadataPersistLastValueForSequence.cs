using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class MetadataPersistLastValueForSequence : SqlDenaliExtendedEvent
{
	public int SequenceObjectId { get; set; }

	public string PersistedValue { get; set; }

	public override string EventName => "sqlserver.metadata_persist_last_value_for_sequence";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SequenceObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PersistedValue = value;
			break;
		}
	}
}
