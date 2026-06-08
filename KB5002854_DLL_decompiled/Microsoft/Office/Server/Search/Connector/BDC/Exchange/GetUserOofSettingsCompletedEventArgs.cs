using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class GetUserOofSettingsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public GetUserOofSettingsResponse Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (GetUserOofSettingsResponse)results[0];
		}
	}

	internal GetUserOofSettingsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
