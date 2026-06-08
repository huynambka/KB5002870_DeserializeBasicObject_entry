using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Flags]
[Serializable]
internal enum ReportingResourceChangeType
{
	NonTimephasedChange = 1,
	TimePhasedCapacity = 2,
	All = 3
}
