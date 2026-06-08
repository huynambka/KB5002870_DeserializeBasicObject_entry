using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreCustomFieldsTablesMessage : StagedMessageBase
{
	public RestoreCustomFieldsTablesMessage(int stage)
		: base(stage)
	{
	}
}
