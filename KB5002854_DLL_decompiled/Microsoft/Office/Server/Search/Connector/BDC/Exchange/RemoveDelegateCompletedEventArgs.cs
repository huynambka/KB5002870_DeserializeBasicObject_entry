using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class RemoveDelegateCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public RemoveDelegateResponseMessageType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (RemoveDelegateResponseMessageType)results[0];
		}
	}

	internal RemoveDelegateCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
