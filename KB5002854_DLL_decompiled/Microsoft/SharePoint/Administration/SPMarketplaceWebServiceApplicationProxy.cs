using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

[Guid("833e2e90-17f0-4edb-a0ca-e27c31105300")]
internal sealed class SPMarketplaceWebServiceApplicationProxy : SPServiceApplicationProxy
{
	[Persisted]
	private Uri m_ServiceEndpointUri;

	private WebChannelFactory<ISPMarketplaceApplicationIdentityDataService> m_ChannelFactory;

	private object m_ChannelFactoryLock = new object();

	public override string TypeName => SPResource.GetString(CultureInfo.CurrentCulture, "MarketplaceWebServiceApplicationProxyTypeName");

	public Uri ServiceEndpointUri => m_ServiceEndpointUri;

	public SPMarketplaceWebServiceApplicationProxy()
	{
	}

	internal SPMarketplaceWebServiceApplicationProxy(string name, SPMarketplaceWebServiceProxy serviceProxy, Uri serviceEndpointUri)
		: base(name, serviceProxy)
	{
		if (null == serviceEndpointUri)
		{
			throw new ArgumentNullException("serviceEndpointUri");
		}
		m_ServiceEndpointUri = serviceEndpointUri;
	}

	internal void ExecuteOnChannel(string operationName, Action<ISPMarketplaceApplicationIdentityDataService> action)
	{
		ISPMarketplaceApplicationIdentityDataService iSPMarketplaceApplicationIdentityDataService = CreateWebServiceChannel();
		IClientChannel clientChannel = iSPMarketplaceApplicationIdentityDataService as IClientChannel;
		try
		{
			using (new SPMonitoredScope("ExecuteMarketplaceWebServiceOperation: " + operationName))
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					using (new OperationContextScope(clientChannel))
					{
						action(iSPMarketplaceApplicationIdentityDataService);
						clientChannel?.Close();
						return;
					}
				}
				action(iSPMarketplaceApplicationIdentityDataService);
				clientChannel?.Close();
			}
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				ULS.SendTraceTag(1865247u, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "Error when ExecuteMarketplaceWebServiceOperation {0}, Exception = {1}", operationName, ex.ToString());
			}
			throw;
		}
		finally
		{
			if (clientChannel != null && clientChannel.State != CommunicationState.Closed)
			{
				clientChannel.Abort();
			}
		}
	}

	private ISPMarketplaceApplicationIdentityDataService CreateWebServiceChannel()
	{
		if (m_ChannelFactory == null)
		{
			lock (m_ChannelFactoryLock)
			{
				if (m_ChannelFactory == null)
				{
					m_ChannelFactory = new WebChannelFactory<ISPMarketplaceApplicationIdentityDataService>(m_ServiceEndpointUri);
				}
			}
		}
		return m_ChannelFactory.CreateChannel();
	}

	internal static SPMarketplaceWebServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
	{
		if (null == serviceContext)
		{
			throw new ArgumentNullException("serviceContext");
		}
		return serviceContext.GetDefaultProxy(typeof(SPMarketplaceWebServiceApplicationProxy)) as SPMarketplaceWebServiceApplicationProxy;
	}
}
