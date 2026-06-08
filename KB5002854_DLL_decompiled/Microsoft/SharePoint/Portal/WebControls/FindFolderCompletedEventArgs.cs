using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.SharePoint.Portal.WebControls;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.42")]
public class FindFolderCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public FindFolderResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (FindFolderResponseType)results[0];
		}
	}

	internal FindFolderCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
