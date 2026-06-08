using System;
using System.CodeDom.Compiler;
using System.ComponentModel;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.42")]
public class FindByPropertyCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public FindResults Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (FindResults)results[0];
		}
	}

	internal FindByPropertyCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
