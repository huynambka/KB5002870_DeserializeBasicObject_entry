using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.4016")]
public class SyncFolderItemsCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public SyncFolderItemsResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (SyncFolderItemsResponseType)results[0];
		}
	}

	internal SyncFolderItemsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
