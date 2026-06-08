using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Serializable]
internal class QLSTimerMessageBlob
{
	private int _sleepIterations;

	internal int SleepIterations
	{
		get
		{
			return _sleepIterations;
		}
		set
		{
			_sleepIterations = value;
		}
	}
}
