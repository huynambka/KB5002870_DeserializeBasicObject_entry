using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EnumerateMySiteHostBucketsCompletedEventArgs : AsyncCompletedEventArgs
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

	public _PortalItem[] vItems
	{
		get
		{
			RaiseExceptionIfNecessary();
			return (_PortalItem[])results[1];
		}
	}

	internal EnumerateMySiteHostBucketsCompletedEventArgs(object[] results, Exception exception, bool cancelled, object userState)
		: base(exception, cancelled, userState)
	{
		this.results = results;
	}
}
