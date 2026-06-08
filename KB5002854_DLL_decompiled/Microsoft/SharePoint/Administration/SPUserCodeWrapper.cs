using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPUserCodeWrapper : MarshalByRefObject
{
	private SPUserCodeCachedAssemblyGroup userCodeAssemblyGroup;

	public SPUserCodeCachedAssemblyGroup UserCodeAssemblyGroup
	{
		get
		{
			return userCodeAssemblyGroup;
		}
		set
		{
			if (value == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908602u, ULSCat.msoulscat_WSS_UserCode, new ArgumentNullException("value"), null);
			}
			if (userCodeAssemblyGroup != null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717908784u, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("PropertyCanBeSetOnlyOnceException", "UserCodeAssemblyGroup")), null);
			}
			userCodeAssemblyGroup = value;
		}
	}

	public abstract object Execute(SPUserCodeExecutionContext executionContext);
}
