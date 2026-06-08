using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetAllContentSlicesCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public ContentSlice[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (ContentSlice[])results[0];
		}
	}

	internal GetAllContentSlicesCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
