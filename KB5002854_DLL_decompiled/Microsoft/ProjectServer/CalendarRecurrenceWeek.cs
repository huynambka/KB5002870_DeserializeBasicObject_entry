using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "40819042-E6C2-417D-960A-F79938F115C5")]
public enum CalendarRecurrenceWeek
{
	NotSpecified,
	First,
	Second,
	Third,
	Fourth,
	Last
}
