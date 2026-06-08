using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class ResolveNamesCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public ResolveNamesResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (ResolveNamesResponseType)results[0];
		}
	}

	internal ResolveNamesCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
