using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
public class GetWebCompletedEventArgs : AsyncCompletedEventArgs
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

	public _sWebMetadata sWebMetadata
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sWebMetadata)results[1];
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

	public _sListWithTime[] vLists
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sListWithTime[])results[3];
		}
	}

	public _sFPUrl[] vFPUrls
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_sFPUrl[])results[4];
		}
	}

	public string strRoles
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string)results[5];
		}
	}

	public string[] vRolesUsers
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string[])results[6];
		}
	}

	public string[] vRolesGroups
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (string[])results[7];
		}
	}

	internal GetWebCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
