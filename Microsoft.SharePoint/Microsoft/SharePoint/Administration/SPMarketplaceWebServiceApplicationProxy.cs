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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200062F RID: 1583
	[Guid("833e2e90-17f0-4edb-a0ca-e27c31105300")]
	internal sealed class SPMarketplaceWebServiceApplicationProxy : SPServiceApplicationProxy
	{
		// Token: 0x06003EE3 RID: 16099 RVA: 0x001FF8DC File Offset: 0x001FDADC
		public SPMarketplaceWebServiceApplicationProxy()
		{
		}

		// Token: 0x06003EE4 RID: 16100 RVA: 0x001FF8EF File Offset: 0x001FDAEF
		internal SPMarketplaceWebServiceApplicationProxy(string name, SPMarketplaceWebServiceProxy serviceProxy, Uri serviceEndpointUri)
			: base(name, serviceProxy)
		{
			if (null == serviceEndpointUri)
			{
				throw new ArgumentNullException("serviceEndpointUri");
			}
			this.m_ServiceEndpointUri = serviceEndpointUri;
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x001FF91F File Offset: 0x001FDB1F
		public override string TypeName
		{
			get
			{
				return SPResource.GetString(CultureInfo.CurrentCulture, "MarketplaceWebServiceApplicationProxyTypeName", new object[0]);
			}
		}

		// Token: 0x1700115A RID: 4442
		// (get) Token: 0x06003EE6 RID: 16102 RVA: 0x001FF936 File Offset: 0x001FDB36
		public Uri ServiceEndpointUri
		{
			get
			{
				return this.m_ServiceEndpointUri;
			}
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x001FF940 File Offset: 0x001FDB40
		internal void ExecuteOnChannel(string operationName, Action<ISPMarketplaceApplicationIdentityDataService> action)
		{
			ISPMarketplaceApplicationIdentityDataService ispmarketplaceApplicationIdentityDataService = this.CreateWebServiceChannel();
			IClientChannel clientChannel = ispmarketplaceApplicationIdentityDataService as IClientChannel;
			try
			{
				using (new SPMonitoredScope("ExecuteMarketplaceWebServiceOperation: " + operationName))
				{
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
					{
						using (new OperationContextScope(clientChannel))
						{
							action(ispmarketplaceApplicationIdentityDataService);
							if (clientChannel != null)
							{
								clientChannel.Close();
							}
							goto IL_0066;
						}
					}
					action(ispmarketplaceApplicationIdentityDataService);
					if (clientChannel != null)
					{
						clientChannel.Close();
					}
					IL_0066:;
				}
			}
			catch (Exception ex)
			{
				if (!(ex is ThreadAbortException))
				{
					ULS.SendTraceTag(1865247U, ULSCat.msoulscat_WSS_MarketplaceWebService, ULSTraceLevel.High, "Error when ExecuteMarketplaceWebServiceOperation {0}, Exception = {1}", new object[]
					{
						operationName,
						ex.ToString()
					});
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

		// Token: 0x06003EE8 RID: 16104 RVA: 0x001FFA44 File Offset: 0x001FDC44
		private ISPMarketplaceApplicationIdentityDataService CreateWebServiceChannel()
		{
			if (this.m_ChannelFactory == null)
			{
				lock (this.m_ChannelFactoryLock)
				{
					if (this.m_ChannelFactory == null)
					{
						this.m_ChannelFactory = new WebChannelFactory<ISPMarketplaceApplicationIdentityDataService>(this.m_ServiceEndpointUri);
					}
				}
			}
			return this.m_ChannelFactory.CreateChannel();
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x001FFAAC File Offset: 0x001FDCAC
		internal static SPMarketplaceWebServiceApplicationProxy GetServiceApplicationProxy(SPServiceContext serviceContext)
		{
			if (null == serviceContext)
			{
				throw new ArgumentNullException("serviceContext");
			}
			return serviceContext.GetDefaultProxy(typeof(SPMarketplaceWebServiceApplicationProxy)) as SPMarketplaceWebServiceApplicationProxy;
		}

		// Token: 0x0400270E RID: 9998
		[Persisted]
		private Uri m_ServiceEndpointUri;

		// Token: 0x0400270F RID: 9999
		private WebChannelFactory<ISPMarketplaceApplicationIdentityDataService> m_ChannelFactory;

		// Token: 0x04002710 RID: 10000
		private object m_ChannelFactoryLock = new object();
	}
}
