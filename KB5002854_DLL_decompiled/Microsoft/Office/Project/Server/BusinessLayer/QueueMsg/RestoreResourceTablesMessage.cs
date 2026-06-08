using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreResourceTablesMessage : StagedMessageBase
{
	public RestoreResourceTablesMessage(int stage)
		: base(stage)
	{
	}
}
