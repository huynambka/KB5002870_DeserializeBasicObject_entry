using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

public class RoundRobinLoadBalancerContext
{
	private readonly ImsLoadBalancer roundRobinLoadBalancer;

	private readonly LoadBalancedUriEndpoint initialEndpoint;

	private LoadBalancedUriEndpoint endpoint;

	private LoadBalancedUriEndpoint lastFailedEndpoint;

	private QueryPerformanceCounterManager queryPerformanceCounterManager;

	public LoadBalancedUriEndpoint Endpoint => endpoint;

	public LoadBalancerStatus Status { get; set; }

	public Uri EndpointAddress => endpoint.Address;

	internal RoundRobinLoadBalancerContext(ImsLoadBalancer loadBalancer, LoadBalancedUriEndpoint endpoint, QueryPerformanceCounterManager queryPerformanceCounterManager)
	{
		if (loadBalancer == null)
		{
			throw new ArgumentNullException("loadBalancer");
		}
		if (endpoint == null)
		{
			throw new ArgumentNullException("endpoint");
		}
		roundRobinLoadBalancer = loadBalancer;
		this.queryPerformanceCounterManager = queryPerformanceCounterManager;
		initialEndpoint = endpoint;
		lastFailedEndpoint = null;
		this.endpoint = endpoint;
		this.endpoint.Update(LoadBalancerStatus.Succeeded, LoadBalancedUriEndpoint.QueryProgress.Begin);
	}

	public void EndOperation()
	{
		roundRobinLoadBalancer.EndOperation(this);
	}

	public bool IsProbeExpired()
	{
		return (DateTime.UtcNow - endpoint.LastSuccessfulProbe).TotalMilliseconds > (double)roundRobinLoadBalancer.ProbeInterval;
	}

	internal void RecordSuccessfulInvocation()
	{
		lastFailedEndpoint = null;
		endpoint.LastSuccessfulProbe = DateTime.UtcNow;
	}

	internal void ProbeBeforeNextInvocation()
	{
		endpoint.LastSuccessfulProbe = DateTime.MinValue;
	}

	internal void RecordServiceProperties(IDictionary<string, string> serviceProperties)
	{
		endpoint.ServiceProperties = serviceProperties;
	}

	internal void NextEndpoint(string operationName, string failMessage, FailureCategory failureCategory)
	{
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if (failureCategory == FailureCategory.NoFailure)
		{
			lastFailedEndpoint = null;
		}
		else
		{
			if (queryPerformanceCounterManager != null)
			{
				bool flag = lastFailedEndpoint != null && lastFailedEndpoint.Address != null && endpoint != null && endpoint.Address != null && !endpoint.Address.Equals(lastFailedEndpoint.Address);
				if (flag)
				{
					ULS.SendTraceTag(5271587u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "ImsLoadBalancer:  consecutive query failure on endpoints {0} and {1}", lastFailedEndpoint.Address, endpoint.Address);
				}
				queryPerformanceCounterManager.RecordFailure(failureCategory, flag);
			}
			lastFailedEndpoint = endpoint;
		}
		roundRobinLoadBalancer.EndOperation(this);
		endpoint = roundRobinLoadBalancer.GetNextOnlineEndpoint(endpoint, initialEndpoint);
		Status = LoadBalancerStatus.Succeeded;
		if (endpoint.Address == initialEndpoint.Address)
		{
			roundRobinLoadBalancer.EndOperation(this);
			roundRobinLoadBalancer.Reset();
			ImsEvents.SendAllQueryProcessingComponentsFailedEvent();
			throw new SPException(string.Format(CultureInfo.InvariantCulture, "Tried IMS endpoints for operation {0}: {1}", new object[2] { operationName, failMessage }));
		}
	}
}
