using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.PerformancePoint.Scorecards.Client;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "3.5.21022.8")]
public class GetParametersCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public ParameterInfo[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (ParameterInfo[])results[0];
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

	internal GetParametersCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
