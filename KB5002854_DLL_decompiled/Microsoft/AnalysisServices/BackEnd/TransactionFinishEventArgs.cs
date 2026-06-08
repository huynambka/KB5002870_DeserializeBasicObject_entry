using System;

namespace Microsoft.AnalysisServices.BackEnd;

public class TransactionFinishEventArgs : EventArgs
{
	public GeminiThreadType SourceThreadType { get; private set; }

	public TransactionFinishEventArgs(GeminiThreadType sourceThreadType)
	{
		SourceThreadType = sourceThreadType;
	}
}
