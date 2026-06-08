using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.4016")]
public class GetServerTimeZonesCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public GetServerTimeZonesResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (GetServerTimeZonesResponseType)results[0];
		}
	}

	internal GetServerTimeZonesCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
