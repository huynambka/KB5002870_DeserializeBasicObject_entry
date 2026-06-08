using System;
using System.Net;
using System.ServiceModel;
using Microsoft.Ceres.ContentEngine.Util.Exceptions;
using Microsoft.Office.Server.Search.ContentProcessingEnrichment;

namespace Microsoft.Office.Server.Search.ContentProcessing.Evaluators.ContentEnrichment;

internal class WebserviceClient : IDisposable
{
	private const int FlowInstanceConnectionLimit = 36;

	private const int FlowInstanceIdleTimeout = 100000;

	private readonly Uri endpointUri;

	private readonly IContentProcessingEnrichmentService client;

	private readonly ChannelFactory<IContentProcessingEnrichmentService> factory;

	internal WebserviceClient(string endpoint, int timeout, int maxMessageSize)
	{
		try
		{
			EndpointAddress endpointAddress = new EndpointAddress(endpoint);
			BasicHttpBinding binding = PrepareBinding(endpointAddress, timeout, maxMessageSize);
			factory = new ChannelFactory<IContentProcessingEnrichmentService>(binding, endpointAddress);
			client = factory.CreateChannel();
			endpointUri = endpointAddress.Uri;
			EnsureServicepointConnections();
		}
		catch (Exception ex)
		{
			Exception ex2 = CtsProcessingErrors.CreateError(3202, ex, new object[0]);
			throw ex2;
		}
	}

	internal ProcessedItem Call(Item payload)
	{
		EnsureServicepointConnections();
		return client.ProcessItem(payload);
	}

	private static BasicHttpBinding PrepareBinding(EndpointAddress address, int timeout, int maxReceivedSize)
	{
		BasicHttpBinding basicHttpBinding = new BasicHttpBinding(BasicHttpSecurityMode.None);
		if (address.Uri.Scheme == "https")
		{
			basicHttpBinding.Security.Mode = BasicHttpSecurityMode.Transport;
			basicHttpBinding.Security.Transport.ClientCredentialType = HttpClientCredentialType.None;
		}
		basicHttpBinding.OpenTimeout = TimeSpan.FromMilliseconds(timeout);
		basicHttpBinding.CloseTimeout = TimeSpan.FromMilliseconds(timeout);
		basicHttpBinding.SendTimeout = TimeSpan.FromMilliseconds(timeout);
		basicHttpBinding.ReceiveTimeout = TimeSpan.FromMilliseconds(timeout);
		basicHttpBinding.MaxReceivedMessageSize = maxReceivedSize;
		return basicHttpBinding;
	}

	private void EnsureServicepointConnections()
	{
		ServicePoint servicePoint = ServicePointManager.FindServicePoint(endpointUri);
		if (servicePoint != null && servicePoint.ConnectionLimit < 36)
		{
			servicePoint.ConnectionLimit = 36;
			servicePoint.MaxIdleTime = 100000;
		}
	}

	public void Dispose()
	{
		if (client != null)
		{
			((IClientChannel)client).Close();
		}
		if (factory != null)
		{
			factory.Close();
		}
	}
}
