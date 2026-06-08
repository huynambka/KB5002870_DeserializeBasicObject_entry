using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveProjectMessage : StagedMessageBase
{
	public ArchiveProjectMessage(int stage)
		: base(stage)
	{
	}
}
