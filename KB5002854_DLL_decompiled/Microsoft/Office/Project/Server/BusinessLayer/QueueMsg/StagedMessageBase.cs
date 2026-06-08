using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class StagedMessageBase
{
	private int _stage;

	public int Stage => _stage;

	public StagedMessageBase(int stage)
	{
		_stage = stage;
	}
}
