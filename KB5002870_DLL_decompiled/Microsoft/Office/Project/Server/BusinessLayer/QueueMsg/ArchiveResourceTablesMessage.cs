using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveResourceTablesMessage : StagedMessageBase
{
	public ArchiveResourceTablesMessage(int stage)
		: base(stage)
	{
	}
}
