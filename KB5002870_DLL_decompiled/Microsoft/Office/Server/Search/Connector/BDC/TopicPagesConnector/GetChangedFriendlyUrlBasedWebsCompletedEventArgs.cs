using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetChangedFriendlyUrlBasedWebsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public FriendlyUrlBasedWeb[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (FriendlyUrlBasedWeb[])results[0];
		}
	}

	public string pagingToken
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[1];
		}
	}

	internal GetChangedFriendlyUrlBasedWebsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
