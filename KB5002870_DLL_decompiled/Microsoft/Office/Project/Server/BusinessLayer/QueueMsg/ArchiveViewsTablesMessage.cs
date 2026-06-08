using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveViewsTablesMessage : StagedMessageBase
{
	public ArchiveViewsTablesMessage(int stage)
		: base(stage)
	{
	}
}
