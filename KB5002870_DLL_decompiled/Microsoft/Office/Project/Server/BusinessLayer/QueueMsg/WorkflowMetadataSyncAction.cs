using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal enum WorkflowMetadataSyncAction
{
	AddOrUpdatePhase = 1,
	DeletePhase,
	AddOrUpdateStage,
	DeleteStage
}
