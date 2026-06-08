using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class GetWithConversionCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public Message Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (Message)results[0];
		}
	}

	public GetWithConversionCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
