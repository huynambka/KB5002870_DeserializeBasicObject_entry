using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class ArchiveCustomFieldsTablesMessage : StagedMessageBase
{
	public ArchiveCustomFieldsTablesMessage(int stage)
		: base(stage)
	{
	}
}
