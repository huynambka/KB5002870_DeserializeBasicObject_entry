using System;
using System.ComponentModel;

namespace Microsoft.AnalysisServices.BackEnd;

public class ExtendedCancelEventArgs : CancelEventArgs
{
	public Exception exception { get; set; }

	public ExtendedCancelEventArgs(Exception ex)
	{
		exception = ex;
	}
}
