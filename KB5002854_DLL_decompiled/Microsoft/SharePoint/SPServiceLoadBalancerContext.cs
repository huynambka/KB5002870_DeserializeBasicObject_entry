using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPServiceLoadBalancerContext
{
	public abstract Uri EndpointAddress { get; }

	public abstract SPServiceLoadBalancerStatus Status { get; set; }

	public virtual void EndOperation()
	{
	}
}
