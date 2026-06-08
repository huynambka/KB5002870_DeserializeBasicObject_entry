using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class RestoreProjectMessage : StagedMessageBase
{
	public RestoreProjectMessage(int stage)
		: base(stage)
	{
	}
}
