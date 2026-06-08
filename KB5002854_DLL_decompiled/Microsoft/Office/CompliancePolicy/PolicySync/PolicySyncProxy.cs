using System;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public class PolicySyncProxy : IPolicySyncWebserviceClient, IDisposable
{
	private readonly ServiceProxyPool<IPolicySyncWebserviceClient> proxyPool;

	private readonly ServiceProxyIdentity identity;

	private PolicySyncProxy(EndpointAddress endpointAddress, X509Certificate2 certificate, string partnerName, ExecutionLog logProvider)
	{
		identity = new ServiceProxyIdentity(endpointAddress, certificate, partnerName);
		proxyPool = ServiceProxyPoolsManager<IPolicySyncWebserviceClient>.Instance.GetOrCreateProxyPool(identity, logProvider);
	}

	private PolicySyncProxy(EndpointAddress endpointAddress, ICredentials credentials, string partnerName, ExecutionLog logProvider)
	{
		identity = new ServiceProxyIdentity(endpointAddress, credentials, partnerName);
		proxyPool = ServiceProxyPoolsManager<IPolicySyncWebserviceClient>.Instance.GetOrCreateProxyPool(identity, logProvider);
	}

	public static PolicySyncProxy GetOrCreate(EndpointAddress endpointAddress, X509Certificate2 certificate, string partnerName, ExecutionLog logProvider)
	{
		ArgumentValidator.ThrowIfNull("endpointAddress", endpointAddress);
		ArgumentValidator.ThrowIfNull("certificate", certificate);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		ArgumentValidator.ThrowIfNullOrEmpty("partnerName", partnerName);
		return new PolicySyncProxy(endpointAddress, certificate, partnerName, logProvider);
	}

	public static PolicySyncProxy GetOrCreate(EndpointAddress endpointAddress, ICredentials credentials, string partnerName, ExecutionLog logProvider)
	{
		ArgumentValidator.ThrowIfNull("endpointAddress", endpointAddress);
		ArgumentValidator.ThrowIfNull("credentials", credentials);
		ArgumentValidator.ThrowIfNull("logProvider", logProvider);
		ArgumentValidator.ThrowIfNullOrEmpty("partnerName", partnerName);
		return new PolicySyncProxy(endpointAddress, credentials, partnerName, logProvider);
	}

	public PolicyChange GetSingleTenantChanges(TenantCookie tenantCookie)
	{
		ArgumentValidator.ThrowIfNull("tenantCookie", tenantCookie);
		PolicyChangeBatch policyChangeBatch = null;
		TenantCookieCollection tenantCookies = new TenantCookieCollection(tenantCookie.Workload, tenantCookie.ObjectType);
		tenantCookies[tenantCookie.TenantId] = tenantCookie;
		proxyPool.CallServiceWithRetry(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyChangeBatch = proxy.Client.GetChanges(new GetChangesRequest
			{
				CallerContext = SyncCallerContext.Create(identity.PartnerName),
				TenantCookies = tenantCookies
			});
		}, $"sync GetSingleTenantChanges - tenantId: {tenantCookie.TenantId}.");
		return GetPolicyChangeFromBatch(tenantCookie, policyChangeBatch);
	}

	public IAsyncResult BeginGetSingleTenantChanges(TenantCookie tenantCookie, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("tenantCookie", tenantCookie);
		TenantCookieCollection tenantCookies = new TenantCookieCollection(tenantCookie.Workload, tenantCookie.ObjectType);
		tenantCookies[tenantCookie.TenantId] = tenantCookie;
		IAsyncResult result = null;
		proxyPool.CallServiceWithRetryAsyncBegin(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			AsyncCallStateObject stateObject2 = new AsyncCallStateObject(stateObject, proxy, tenantCookie);
			result = proxy.Client.BeginGetChanges(new GetChangesRequest
			{
				CallerContext = SyncCallerContext.Create(identity.PartnerName),
				TenantCookies = tenantCookies
			}, userCallback, stateObject2);
		}, $"async BeginGetSingleTenantChanges - tenantId: {tenantCookie.TenantId}.");
		return result;
	}

	public PolicyChange EndGetSingleTenantChanges(IAsyncResult asyncResult)
	{
		ArgumentValidator.ThrowIfNull("asyncResult", asyncResult);
		PolicyChangeBatch policyChangeBatch = null;
		AsyncCallStateObject asyncCallStateObject = (AsyncCallStateObject)asyncResult.AsyncState;
		proxyPool.CallServiceWithRetryAsyncEnd(asyncCallStateObject.ProxyToUse, delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyChangeBatch = proxy.Client.EndGetChanges(asyncResult);
		}, "async EndGetSingleTenantChanges");
		return GetPolicyChangeFromBatch(asyncCallStateObject.TenantCookie, policyChangeBatch);
	}

	public PolicyChangeBatch GetChanges(GetChangesRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		PolicyChangeBatch policyChangeBatch = null;
		proxyPool.CallServiceWithRetry(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyChangeBatch = proxy.Client.GetChanges(request);
		}, "sync GetChanges");
		return policyChangeBatch;
	}

	public IAsyncResult BeginGetChanges(GetChangesRequest request, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		IAsyncResult result = null;
		proxyPool.CallServiceWithRetryAsyncBegin(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			AsyncCallStateObject stateObject2 = new AsyncCallStateObject(stateObject, proxy);
			result = proxy.Client.BeginGetChanges(request, userCallback, stateObject2);
		}, "async BeginGetChanges");
		return result;
	}

	public PolicyChangeBatch EndGetChanges(IAsyncResult asyncResult)
	{
		PolicyChangeBatch policyChangeBatch = null;
		AsyncCallStateObject asyncCallStateObject = (AsyncCallStateObject)asyncResult.AsyncState;
		proxyPool.CallServiceWithRetryAsyncEnd(asyncCallStateObject.ProxyToUse, delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyChangeBatch = proxy.Client.EndGetChanges(asyncResult);
		}, "async EndGetChanges");
		return policyChangeBatch;
	}

	public PolicyConfigurationBase GetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects)
	{
		ArgumentValidator.ThrowIfNull("callerContext", callerContext);
		ArgumentValidator.ThrowIfNull("tenantId", tenantId);
		ArgumentValidator.ThrowIfNull("objectType", objectType);
		ArgumentValidator.ThrowIfNull("objectId", objectId);
		PolicyConfigurationBase policyConfigurationBase = null;
		proxyPool.CallServiceWithRetry(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyConfigurationBase = proxy.Client.GetObject(callerContext, tenantId, objectType, objectId, includeDeletedObjects);
		}, $"sync GetObject - partnerName: {callerContext.PartnerName}, tenantId: {tenantId}, objectType: {objectType}, objectId: {objectId}, includeDeletedObjects: {includeDeletedObjects}.");
		return policyConfigurationBase;
	}

	public IAsyncResult BeginGetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("callerContext", callerContext);
		ArgumentValidator.ThrowIfNull("tenantId", tenantId);
		ArgumentValidator.ThrowIfNull("objectType", objectType);
		ArgumentValidator.ThrowIfNull("objectId", objectId);
		IAsyncResult result = null;
		proxyPool.CallServiceWithRetryAsyncBegin(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			AsyncCallStateObject stateObject2 = new AsyncCallStateObject(stateObject, proxy);
			result = proxy.Client.BeginGetObject(callerContext, tenantId, objectType, objectId, includeDeletedObjects, userCallback, stateObject2);
		}, $"async BeginGetObject - partnerName: {callerContext.PartnerName}, tenantId: {tenantId}, objectType: {objectType}, objectId: {objectId}, includeDeletedObjects: {includeDeletedObjects}.");
		return result;
	}

	public PolicyConfigurationBase EndGetObject(IAsyncResult asyncResult)
	{
		PolicyConfigurationBase policyConfigurationBase = null;
		AsyncCallStateObject asyncCallStateObject = (AsyncCallStateObject)asyncResult.AsyncState;
		proxyPool.CallServiceWithRetryAsyncEnd(asyncCallStateObject.ProxyToUse, delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			policyConfigurationBase = proxy.Client.EndGetObject(asyncResult);
		}, "async EndGetObject");
		return policyConfigurationBase;
	}

	public void PublishStatus(PublishStatusRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		proxyPool.CallServiceWithRetry(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			proxy.Client.PublishStatus(request);
		}, "sync PublishStatus");
	}

	public IAsyncResult BeginPublishStatus(PublishStatusRequest request, AsyncCallback userCallback, object stateObject)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		IAsyncResult result = null;
		proxyPool.CallServiceWithRetryAsyncBegin(delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			AsyncCallStateObject stateObject2 = new AsyncCallStateObject(stateObject, proxy);
			result = proxy.Client.BeginPublishStatus(request, userCallback, stateObject2);
		}, "async BeginPublishStatus");
		return result;
	}

	public void EndPublishStatus(IAsyncResult asyncResult)
	{
		AsyncCallStateObject asyncCallStateObject = (AsyncCallStateObject)asyncResult.AsyncState;
		proxyPool.CallServiceWithRetryAsyncEnd(asyncCallStateObject.ProxyToUse, delegate(IPooledServiceProxy<IPolicySyncWebserviceClient> proxy)
		{
			proxy.Client.EndPublishStatus(asyncResult);
		}, "async EndGetObject");
	}

	public void PublishMonitoringStatus(PublishMonitoringStatusRequest request)
	{
		throw new NotImplementedException();
	}

	public void SetMaxNumberOfProxiesInPool(uint maxNumberOfProxiesInPool)
	{
		ArgumentValidator.ThrowIfZero("maxNumberOfProxiesInPool", maxNumberOfProxiesInPool);
		proxyPool.MaxNumberOfClientProxies = maxNumberOfProxiesInPool;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}

	private static PolicyChange GetPolicyChangeFromBatch(TenantCookie tenantCookie, PolicyChangeBatch policyChangeBatch)
	{
		PolicyChange policyChange = null;
		if (policyChangeBatch != null && tenantCookie != null)
		{
			policyChange = new PolicyChange();
			policyChange.Changes = policyChangeBatch.Changes;
			TenantCookie tenantCookie2 = null;
			if (policyChangeBatch.NewCookies != null)
			{
				policyChangeBatch.NewCookies.TryGetCookie(tenantCookie.TenantId, out tenantCookie2);
			}
			policyChange.NewCookie = tenantCookie2;
		}
		return policyChange;
	}
}
