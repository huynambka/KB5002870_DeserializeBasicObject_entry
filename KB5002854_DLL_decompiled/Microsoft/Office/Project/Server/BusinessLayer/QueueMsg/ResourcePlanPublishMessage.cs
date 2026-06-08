using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ResourcePlanPublishMessage : StagedMessageBase
{
	public ResourcePlanPublishMessage(int stage)
		: base(stage)
	{
	}
}
