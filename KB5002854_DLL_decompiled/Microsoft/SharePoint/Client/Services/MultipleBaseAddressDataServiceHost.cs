using System;
using System.Data.Services;
using System.Diagnostics;
using System.ServiceModel;

namespace Microsoft.SharePoint.Client.Services;

public class MultipleBaseAddressDataServiceHost : DataServiceHost
{
	private Uri[] m_baseAddresses;

	public MultipleBaseAddressDataServiceHost(Type serviceType, params Uri[] baseAddresses)
		: base(serviceType, ServiceUtility.GetBaseAddressesWithUniqueScheme(baseAddresses))
	{
		m_baseAddresses = baseAddresses;
	}

	protected override void OnOpening()
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		try
		{
			if (ServiceHostingEnvironment.MultipleSiteBindingsEnabled)
			{
				clientServiceHost.SendTraceTag(3978207u, TraceLevel.Warning, "ServiceHostingEnvironment.MultipleSiteBindingsEnabled is true, do not manually create endpoints.");
			}
			else
			{
				clientServiceHost.SendTraceTag(3978208u, TraceLevel.Warning, "ServiceHostingEnvironment.MultipleSiteBindingsEnabled is false, creating endpoints according to hosting environment settings.");
				CreateEndpoints();
			}
			base.OnOpening();
			clientServiceHost.OnServiceHostOpeningInternal(this);
		}
		catch (Exception ex)
		{
			clientServiceHost.SendTraceTag(1406302u, TraceLevel.Error, "Error when opening data service: " + ex.ToString());
			throw;
		}
	}

	protected override void OnOpen(TimeSpan timeout)
	{
		ClientServiceHost clientServiceHost = ClientServiceHost.CreateServiceHost();
		try
		{
			base.OnOpen(timeout);
		}
		catch (Exception ex)
		{
			clientServiceHost.SendTraceTag(1869089u, TraceLevel.Error, "Error when open web service: " + ex.ToString());
			throw;
		}
	}

	private void CreateEndpoints()
	{
		Type contractType = ServiceUtility.GetContractType(base.ImplementedContracts);
		EndpointCreator endpointCreator = new WebHttpBindingEndpointCreator(this, contractType, m_baseAddresses);
		endpointCreator.AddEndpoints();
	}
}
