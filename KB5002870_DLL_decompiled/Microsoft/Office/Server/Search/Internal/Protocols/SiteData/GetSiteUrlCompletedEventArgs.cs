using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetSiteUrlCompletedEventArgs : AsyncCompletedEventArgs
{
	private object[] results;

	public uint Result
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (uint)results[0];
		}
	}

	public string siteUrl
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[1];
		}
	}

	public string siteId
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[2];
		}
	}

	internal GetSiteUrlCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
