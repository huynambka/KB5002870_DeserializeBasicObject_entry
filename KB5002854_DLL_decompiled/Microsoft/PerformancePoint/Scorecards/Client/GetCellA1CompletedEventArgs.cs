using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
public class GetCellA1CompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public object Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return results[0];
		}
	}

	public Status[] status
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (Status[])results[1];
		}
	}

	internal GetCellA1CompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
