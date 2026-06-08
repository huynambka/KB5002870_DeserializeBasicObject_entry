using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace Microsoft.Office.Web.Common.ClipboardServiceApi;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "4.0.0.0")]
public class GetAsImageCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public Stream Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (Stream)results[0];
		}
	}

	public GetAsImageCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
