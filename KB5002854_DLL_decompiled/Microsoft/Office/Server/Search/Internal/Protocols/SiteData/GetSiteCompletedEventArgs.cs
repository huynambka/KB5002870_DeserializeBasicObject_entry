using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetSiteCompletedEventArgs : AsyncCompletedEventArgs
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

	public _sSiteMetadata sSiteMetadata
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sSiteMetadata)results[1];
		}
	}

	public _sWebWithTime[] vWebs
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sWebWithTime[])results[2];
		}
	}

	public string strUsers
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[3];
		}
	}

	public string strGroups
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[4];
		}
	}

	public string[] vGroups
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string[])results[5];
		}
	}

	internal GetSiteCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
