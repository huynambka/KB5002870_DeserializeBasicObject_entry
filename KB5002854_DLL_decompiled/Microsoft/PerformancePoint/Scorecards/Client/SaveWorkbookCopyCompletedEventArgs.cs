using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
public class SaveWorkbookCopyCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public Status[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (Status[])results[0];
		}
	}

	internal SaveWorkbookCopyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
