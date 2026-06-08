using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class GetEventsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public GetEventsResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (GetEventsResponseType)results[0];
		}
	}

	internal GetEventsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
