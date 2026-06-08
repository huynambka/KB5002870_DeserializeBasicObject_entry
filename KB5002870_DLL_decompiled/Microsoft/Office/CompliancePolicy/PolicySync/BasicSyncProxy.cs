using System;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public sealed class BasicSyncProxy : IPolicySyncWebserviceClient, IDisposable
{
	private static Func<IPolicySyncWebservice> mockWebserviceFactory;

	private readonly IPolicySyncWebservice webserviceProxy;

	private readonly string partnerName;

	private ChannelFactory<IPolicySyncWebservice> channelFactoryToDispose;

	internal BasicSyncProxy(IPolicySyncWebservice webserviceProxy, ChannelFactory<IPolicySyncWebservice> channelFactory, string partnerName)
	{
		if (webserviceProxy == null)
		{
			throw new ArgumentNullException("webserviceProxy");
		}
		if (string.IsNullOrWhiteSpace(partnerName))
		{
			throw new ArgumentNullException("partnerName");
		}
		this.webserviceProxy = webserviceProxy;
		channelFactoryToDispose = channelFactory;
		this.partnerName = partnerName;
	}

	public static BasicSyncProxy Create(EndpointAddress endpoint, X509Certificate2 certificate, string partnerName)
	{
		if (endpoint == null)
		{
			throw new ArgumentNullException("endpoint");
		}
		if (certificate == null)
		{
			throw new ArgumentNullException("certificate");
		}
		if (string.IsNullOrWhiteSpace(partnerName))
		{
			throw new ArgumentNullException("partnerName");
		}
		ChannelFactory<IPolicySyncWebservice> channelFactory = null;
		IPolicySyncWebservice policySyncWebservice;
		if (mockWebserviceFactory == null)
		{
			WSHttpBinding wSHttpBinding = new WSHttpBinding(SecurityMode.Transport);
			wSHttpBinding.MaxReceivedMessageSize = 26214400L;
			wSHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Certificate;
			channelFactory = new ChannelFactory<IPolicySyncWebservice>(wSHttpBinding, endpoint);
			channelFactory.Credentials.ClientCertificate.Certificate = certificate;
			policySyncWebservice = channelFactory.CreateChannel(endpoint);
		}
		else
		{
			policySyncWebservice = mockWebserviceFactory();
		}
		return new BasicSyncProxy(policySyncWebservice, channelFactory, partnerName);
	}

	public PolicyChange GetSingleTenantChanges(TenantCookie tenantCookie)
	{
		ArgumentValidator.ThrowIfNull("tenantCookie", tenantCookie);
		PolicyChange policyChange = null;
		TenantCookieCollection tenantCookieCollection = new TenantCookieCollection(tenantCookie.Workload, tenantCookie.ObjectType);
		tenantCookieCollection[tenantCookie.TenantId] = tenantCookie;
		PolicyChangeBatch changes = webserviceProxy.GetChanges(new GetChangesRequest
		{
			CallerContext = SyncCallerContext.Create(partnerName),
			TenantCookies = tenantCookieCollection
		});
		if (changes != null)
		{
			policyChange = new PolicyChange();
			policyChange.Changes = changes.Changes;
			TenantCookie tenantCookie2 = null;
			if (changes.NewCookies != null)
			{
				changes.NewCookies.TryGetCookie(tenantCookie.TenantId, out tenantCookie2);
			}
			policyChange.NewCookie = tenantCookie2;
		}
		return policyChange;
	}

	public IAsyncResult BeginGetSingleTenantChanges(TenantCookie tenantCookie, AsyncCallback userCallback, object stateObject)
	{
		throw new NotImplementedException();
	}

	public PolicyChange EndGetSingleTenantChanges(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public PolicyChangeBatch GetChanges(GetChangesRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		return webserviceProxy.GetChanges(request);
	}

	public IAsyncResult BeginGetChanges(GetChangesRequest request, AsyncCallback userCallback, object stateObject)
	{
		throw new NotImplementedException();
	}

	public PolicyChangeBatch EndGetChanges(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public PolicyConfigurationBase GetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects)
	{
		ArgumentValidator.ThrowIfNull("callerContext", callerContext);
		return webserviceProxy.GetObject(callerContext, tenantId, objectType, objectId, includeDeletedObjects);
	}

	public IAsyncResult BeginGetObject(SyncCallerContext callerContext, Guid tenantId, ConfigurationObjectType objectType, Guid objectId, bool includeDeletedObjects, AsyncCallback userCallback, object stateObject)
	{
		throw new NotImplementedException();
	}

	public PolicyConfigurationBase EndGetObject(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public void PublishStatus(PublishStatusRequest request)
	{
		ArgumentValidator.ThrowIfNull("request", request);
		webserviceProxy.PublishStatus(request);
	}

	public IAsyncResult BeginPublishStatus(PublishStatusRequest request, AsyncCallback userCallback, object stateObject)
	{
		throw new NotImplementedException();
	}

	public void EndPublishStatus(IAsyncResult asyncResult)
	{
		throw new NotImplementedException();
	}

	public void PublishMonitoringStatus(PublishMonitoringStatusRequest request)
	{
		throw new NotImplementedException();
	}

	public void Dispose()
	{
		if (channelFactoryToDispose != null)
		{
			channelFactoryToDispose.Close();
			channelFactoryToDispose = null;
		}
		GC.SuppressFinalize(this);
	}

	internal static void SetTestMockWebServiceFactory(Func<IPolicySyncWebservice> testFactory)
	{
		mockWebserviceFactory = testFactory;
	}
}
