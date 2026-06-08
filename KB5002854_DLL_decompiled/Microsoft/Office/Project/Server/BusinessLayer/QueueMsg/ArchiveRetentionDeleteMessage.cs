using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveRetentionDeleteMessage : StagedMessageBase
{
	public ArchiveRetentionDeleteMessage(int stage)
		: base(stage)
	{
	}
}
