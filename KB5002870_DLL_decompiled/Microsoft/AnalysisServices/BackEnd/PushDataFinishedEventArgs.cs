using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class PushDataFinishedEventArgs : EventArgs
{
	public PushedDataInfo PushedDataInfo { get; private set; }

	public PushDataFinishedEventArgs(PushedDataInfo pushedDataInfo)
	{
		PushedDataInfo = pushedDataInfo;
	}
}
