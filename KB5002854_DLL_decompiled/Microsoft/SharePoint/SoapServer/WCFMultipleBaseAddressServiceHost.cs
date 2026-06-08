using System;
using System.Collections.Generic;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Configuration;
using System.Web.Configuration;

namespace Microsoft.SharePoint.SoapServer;

public class WCFMultipleBaseAddressServiceHost : ServiceHost
{
	private static List<Uri> s_baseAddresses;

	public WCFMultipleBaseAddressServiceHost(Type serviceType, params Uri[] baseAddresses)
		: base(serviceType, SaveBaseAddresses(baseAddresses))
	{
	}

	private static Uri[] SaveBaseAddresses(Uri[] baseAddresses)
	{
		s_baseAddresses = new List<Uri>();
		foreach (Uri uri in baseAddresses)
		{
			if (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
			{
				s_baseAddresses.Add(uri);
			}
		}
		if (s_baseAddresses.Count == 0)
		{
			throw new ServiceActivationException();
		}
		return new Uri[0];
	}

	protected override void ApplyConfiguration()
	{
		ServicesSection servicesSection = (ServicesSection)WebConfigurationManager.GetSection("system.serviceModel/services");
		foreach (ServiceElement service in servicesSection.Services)
		{
			if (!(service.Name == base.Description.ConfigurationName))
			{
				continue;
			}
			foreach (ServiceEndpointElement endpoint in service.Endpoints)
			{
				foreach (Uri s_baseAddress in s_baseAddresses)
				{
					Binding binding = BindingFromBindingNameBindingConfiguration(endpoint.Binding, endpoint.BindingConfiguration);
					BindingElementCollection bindingElementCollection = binding.CreateBindingElements();
					HttpsTransportBindingElement httpsTransportBindingElement = bindingElementCollection.Find<HttpsTransportBindingElement>();
					if ((httpsTransportBindingElement == null || !(s_baseAddress.Scheme == Uri.UriSchemeHttp)) && (httpsTransportBindingElement != null || !(s_baseAddress.Scheme == Uri.UriSchemeHttps)))
					{
						string address = s_baseAddress.AbsoluteUri + "/" + endpoint.Address;
						AddServiceEndpoint(Type.GetType(endpoint.Contract), binding, address);
					}
				}
			}
		}
	}

	private static Binding BindingFromBindingNameBindingConfiguration(string binding, string bindingConfiguration)
	{
		string text;
		if ((text = binding) != null && text == "basicHttpBinding")
		{
			return new BasicHttpBinding(bindingConfiguration);
		}
		throw new ServiceActivationException();
	}
}
