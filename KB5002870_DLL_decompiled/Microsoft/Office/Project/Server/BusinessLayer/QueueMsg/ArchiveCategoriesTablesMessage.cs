using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveCategoriesTablesMessage : StagedMessageBase
{
	public ArchiveCategoriesTablesMessage(int stage)
		: base(stage)
	{
	}
}
