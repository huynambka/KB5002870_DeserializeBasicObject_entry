using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class UpdateDelegateCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public UpdateDelegateResponseMessageType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (UpdateDelegateResponseMessageType)results[0];
		}
	}

	internal UpdateDelegateCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
