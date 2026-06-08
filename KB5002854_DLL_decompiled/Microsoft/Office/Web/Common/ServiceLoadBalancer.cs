using System;

namespace Microsoft.Office.Web.Common;

public abstract class ServiceLoadBalancer
{
	public abstract OfficeServiceType AgentType { get; }

	public virtual string GetLoadBalancedUri(ILoadBalancerSessionIdentifier identifier)
	{
		if (identifier == null)
		{
			throw new ArgumentNullException("identifier");
		}
		return GetLoadBalancedUri(identifier.LoadBalancerSessionId);
	}

	public abstract string GetLoadBalancedUri(string id);

	public abstract void ReportFailedUri(string uri);
}
