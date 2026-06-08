using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.4016")]
public class GetUserAvailabilityCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public GetUserAvailabilityResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (GetUserAvailabilityResponseType)results[0];
		}
	}

	internal GetUserAvailabilityCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
