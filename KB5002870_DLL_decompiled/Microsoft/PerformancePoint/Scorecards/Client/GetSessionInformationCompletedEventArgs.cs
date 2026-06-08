using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
public class GetSessionInformationCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public string Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[0];
		}
	}

	public string uiCultureNameUsed
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[1];
		}
	}

	public string dataCultureNameUsed
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[2];
		}
	}

	public Status[] status
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (Status[])results[3];
		}
	}

	internal GetSessionInformationCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
