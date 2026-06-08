using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class FullPublishDeleteMessage : StagedMessageBase
{
	public FullPublishDeleteMessage(int stage)
		: base(stage)
	{
	}
}
