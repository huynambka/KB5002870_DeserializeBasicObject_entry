using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Project.Server.ExchangeSync;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.4016")]
public class SendItemCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public SendItemResponseType Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (SendItemResponseType)results[0];
		}
	}

	internal SendItemCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
