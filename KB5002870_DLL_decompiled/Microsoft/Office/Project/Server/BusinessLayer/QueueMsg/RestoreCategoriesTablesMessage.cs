using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreCategoriesTablesMessage : StagedMessageBase
{
	public RestoreCategoriesTablesMessage(int stage)
		: base(stage)
	{
	}
}
