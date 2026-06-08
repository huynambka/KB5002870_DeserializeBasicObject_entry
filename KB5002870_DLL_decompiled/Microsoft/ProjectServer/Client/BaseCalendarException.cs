using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.BaseCalendarException", ServerTypeId = "{6031a46b-1ad4-483d-9f44-95f56434d534}")]
public class BaseCalendarException : CalendarException
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public BaseCalendarException(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}
}
