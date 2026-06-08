using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class PublishProjectMessage : StagedMessageBase
{
	public PublishProjectMessage(int stage)
		: base(stage)
	{
	}
}
