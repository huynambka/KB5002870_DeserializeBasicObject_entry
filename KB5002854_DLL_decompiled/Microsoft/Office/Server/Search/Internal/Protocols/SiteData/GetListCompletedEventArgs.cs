using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetListCompletedEventArgs : AsyncCompletedEventArgs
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

	public _sListMetadata sListMetadata
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sListMetadata)results[1];
		}
	}

	public _sProperty[] vProperties
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sProperty[])results[2];
		}
	}

	internal GetListCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
