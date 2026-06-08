using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class GetHistoryCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public History Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (History)results[0];
		}
	}

	public GetHistoryCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
