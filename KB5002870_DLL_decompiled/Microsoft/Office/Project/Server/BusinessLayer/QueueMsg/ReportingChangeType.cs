using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Flags]
[Serializable]
internal enum ReportingChangeType
{
	Add = 1,
	Delete = 2,
	Alter = 4
}
