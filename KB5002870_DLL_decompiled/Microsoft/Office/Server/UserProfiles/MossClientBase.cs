using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[Guid("D5C48B4A-7963-4f62-8F49-34836C27499D")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal abstract class MossClientBase<TChannel> : IDisposable where TChannel : class
{
	protected delegate void CodeBlock(TChannel channel);

	protected virtual bool RequireDelegation
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal MossClientBase(Microsoft.Office.Server.Administration.UserProfileApplicationProxy proxy, SPServiceLoadBalancer loadBalancer)
	{
	}

	protected virtual void ExecuteOnChannel(string operationName, CodeBlock codeBlock)
	{
	}

	protected abstract string VirtualPath();

	public void Dispose()
	{
	}
}
