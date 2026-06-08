using System;
using System.Collections.ObjectModel;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.Xml;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
internal sealed class StreamServiceConfigurationAttribute : Attribute, IServiceBehavior
{
	public void AddBindingParameters(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase, Collection<ServiceEndpoint> endpoints, BindingParameterCollection bindingParameters)
	{
	}

	public void ApplyDispatchBehavior(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
	}

	public void Validate(ServiceDescription serviceDescription, ServiceHostBase serviceHostBase)
	{
		foreach (ServiceEndpoint endpoint in serviceDescription.Endpoints)
		{
			if (endpoint.Binding is BasicHttpBinding basicHttpBinding)
			{
				basicHttpBinding.AllowCookies = false;
				basicHttpBinding.TransferMode = TransferMode.StreamedResponse;
				basicHttpBinding.MessageEncoding = WSMessageEncoding.Mtom;
				basicHttpBinding.OpenTimeout = TimeSpan.FromMinutes(1.0);
				basicHttpBinding.CloseTimeout = TimeSpan.FromMinutes(60.0);
				basicHttpBinding.ReceiveTimeout = TimeSpan.FromMinutes(60.0);
				basicHttpBinding.SendTimeout = TimeSpan.FromMinutes(60.0);
				basicHttpBinding.MaxBufferSize = 1073741824;
				basicHttpBinding.MaxReceivedMessageSize = 1073741824L;
				basicHttpBinding.ReaderQuotas = new XmlDictionaryReaderQuotas();
				basicHttpBinding.ReaderQuotas.MaxArrayLength = 2097152;
				basicHttpBinding.ReaderQuotas.MaxStringContentLength = 2097152;
				basicHttpBinding.ReaderQuotas.MaxBytesPerRead = 2097152;
			}
		}
	}
}
