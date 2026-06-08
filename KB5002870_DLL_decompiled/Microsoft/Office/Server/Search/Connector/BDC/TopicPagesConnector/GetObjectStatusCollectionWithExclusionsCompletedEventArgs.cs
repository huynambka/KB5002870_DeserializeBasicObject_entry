using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetObjectStatusCollectionWithExclusionsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public PublishingObjectStatus[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (PublishingObjectStatus[])results[0];
		}
	}

	internal GetObjectStatusCollectionWithExclusionsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
