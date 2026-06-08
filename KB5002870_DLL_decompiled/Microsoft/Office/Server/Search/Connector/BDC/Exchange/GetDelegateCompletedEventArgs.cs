using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class GetDelegateCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public GetDelegateResponseMessageType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (GetDelegateResponseMessageType)results[0];
		}
	}

	internal GetDelegateCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
