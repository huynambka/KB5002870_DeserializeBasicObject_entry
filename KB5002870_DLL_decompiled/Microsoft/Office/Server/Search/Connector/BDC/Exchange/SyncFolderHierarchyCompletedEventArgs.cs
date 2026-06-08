using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Connector.BDC.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
public class SyncFolderHierarchyCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public SyncFolderHierarchyResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (SyncFolderHierarchyResponseType)results[0];
		}
	}

	internal SyncFolderHierarchyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
