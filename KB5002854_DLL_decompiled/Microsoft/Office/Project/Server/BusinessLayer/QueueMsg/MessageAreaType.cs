using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal enum MessageAreaType
{
	Epm = 1,
	Timesheet = 2,
	Wss = 4,
	All = 7
}
