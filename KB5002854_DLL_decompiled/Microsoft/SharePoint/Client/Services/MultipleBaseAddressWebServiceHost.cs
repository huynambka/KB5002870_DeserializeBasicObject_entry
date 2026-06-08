using System;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Web;

namespace Microsoft.SharePoint.Client.Services;

public class MultipleBaseAddressWebServiceHost : WebServiceHost
{
	private Uri[] m_baseAddresses;

	public MultipleBaseAddressWebServiceHost(Type serviceType, params Uri[] baseAddresses)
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
				clientServiceHost.SendTraceTag(3978205u, TraceLevel.Warning, "ServiceHostingEnvironment.MultipleSiteBindingsEnabled is true, do not manually create endpoints.");
			}
			else
			{
				clientServiceHost.SendTraceTag(3978206u, TraceLevel.Warning, "ServiceHostingEnvironment.MultipleSiteBindingsEnabled is false, creating endpoints according to hosting environment settings.");
				CreateEndpoints();
			}
			base.OnOpening();
			clientServiceHost.OnServiceHostOpeningInternal(this);
		}
		catch (Exception ex)
		{
			clientServiceHost.SendTraceTag(1406301u, TraceLevel.Error, "Error when opening web service: " + ex.ToString());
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
			clientServiceHost.SendTraceTag(1869088u, TraceLevel.Error, "Error when open web service: " + ex.ToString());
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
