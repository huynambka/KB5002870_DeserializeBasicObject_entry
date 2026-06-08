using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class QLSTimerMessage : QLSWithLazyBlob<QLSTimerMessageBlob>
{
	internal int SleepIterations
	{
		get
		{
			return base.QLSBlob.SleepIterations;
		}
		set
		{
			base.QLSBlob.SleepIterations = value;
		}
	}

	public QLSTimerMessage(object blob)
		: base(blob)
	{
	}
}
