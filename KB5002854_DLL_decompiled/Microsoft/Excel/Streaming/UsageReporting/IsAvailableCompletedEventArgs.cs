using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Excel.Streaming.UsageReporting;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "4.0.30319.34209")]
public class IsAvailableCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public bool IsAvailableResult
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (bool)results[0];
		}
	}

	public bool IsAvailableResultSpecified
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (bool)results[1];
		}
	}

	internal IsAvailableCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
