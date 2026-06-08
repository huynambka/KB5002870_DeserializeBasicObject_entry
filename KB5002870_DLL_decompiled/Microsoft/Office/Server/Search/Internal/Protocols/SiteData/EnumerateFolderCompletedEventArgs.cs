using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class EnumerateFolderCompletedEventArgs : AsyncCompletedEventArgs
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

	public _sFPUrl[] vUrls
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sFPUrl[])results[1];
		}
	}

	internal EnumerateFolderCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
