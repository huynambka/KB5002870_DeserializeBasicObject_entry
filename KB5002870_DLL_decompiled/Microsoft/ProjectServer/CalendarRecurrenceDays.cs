using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "0140FCEC-7FFC-40DC-835C-9CBF45344595")]
[Flags]
public enum CalendarRecurrenceDays
{
	NotSpecified = 0,
	Sunday = 1,
	Monday = 2,
	Tuesday = 4,
	Wednesday = 8,
	Thursday = 0x10,
	Friday = 0x20,
	Saturday = 0x40
}
