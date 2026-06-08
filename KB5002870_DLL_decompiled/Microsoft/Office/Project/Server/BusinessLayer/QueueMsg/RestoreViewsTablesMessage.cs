using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreViewsTablesMessage : StagedMessageBase
{
	public RestoreViewsTablesMessage(int stage)
		: base(stage)
	{
	}
}
