using System;
using System.Collections.Generic;
using Microsoft.Office.Server.PowerPoint.Conversion;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.PowerPoint.Administration;

internal sealed class PowerPointLoadBalancer : SPServiceLoadBalancer
{
	private readonly ConsistentHashUriCollection m_uriCollection;

	public IEnumerable<Uri> EndpointAddresses => ((SPServiceLoadBalancer)this).EndpointAddresses;

	public PowerPointLoadBalancer()
	{
		m_uriCollection = new ConsistentHashUriCollection(GetEndpointAddresses);
	}

	public PowerPointLoadBalancer(Uri serviceUri)
		: base(serviceUri)
	{
		m_uriCollection = new ConsistentHashUriCollection(GetEndpointAddresses);
	}

	private IEnumerable<Uri> GetEndpointAddresses()
	{
		return EndpointAddresses;
	}

	public override SPServiceLoadBalancerContext BeginOperation()
	{
		throw new NotSupportedException("The PowerPoint load balancer does not support load balanced operations");
	}

	public Uri GetEndpointAddress(string loadBalancingKey)
	{
		return m_uriCollection.GetUri(loadBalancingKey);
	}

	public void ReportFailedEndpointAddress(Uri failedEndpointAddress)
	{
		m_uriCollection.RemoveUri(failedEndpointAddress);
	}
}
