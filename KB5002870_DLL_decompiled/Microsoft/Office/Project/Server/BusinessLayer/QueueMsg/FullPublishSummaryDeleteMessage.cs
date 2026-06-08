using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class FullPublishSummaryDeleteMessage : StagedMessageBase
{
	public FullPublishSummaryDeleteMessage(int stage)
		: base(stage)
	{
	}
}
