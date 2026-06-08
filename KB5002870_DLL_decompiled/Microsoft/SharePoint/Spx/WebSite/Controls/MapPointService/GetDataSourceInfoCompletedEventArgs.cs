using System;
using System.CodeDom.Compiler;
using System.ComponentModel;

namespace Microsoft.SharePoint.Spx.WebSite.Controls.MapPointService;

[DesignerCategory("code")]
[GeneratedCode("System.Web.Services", "2.0.50727.42")]
public class GetDataSourceInfoCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public DataSource[] Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (DataSource[])results[0];
		}
	}

	internal GetDataSourceInfoCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
