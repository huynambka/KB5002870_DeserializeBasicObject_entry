using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Flags]
[Serializable]
internal enum ReportingProjectPublishType
{
	ProjectPublish = 1,
	ResourcePlanPublish = 2,
	All = 3
}
