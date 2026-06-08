using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using Microsoft.Ceres.Common.Utils.Net;
using Microsoft.Ceres.Common.WcfUtils;
using Microsoft.Ceres.CoreServices.Remoting;
using Microsoft.Ceres.CoreServices.Services.Logging;
using Microsoft.Ceres.CoreServices.Transport;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

internal abstract class RemoteQueryBase<T>
{
	protected delegate U RemoteOperation<U>(T channel);

	protected delegate void RemoteOperation(T channel);

	private T proxy;

	private ChannelFactory<T> factory;

	private readonly string endpoint;

	private readonly IWcfTransportConfigurator transportConfigurator;

	private readonly string templateName;

	private EndpointAddress address;

	protected RemoteQueryBase(string endpoint, IWcfTransportConfigurator transportConfigurator, string templateName)
	{
		this.endpoint = endpoint;
		this.transportConfigurator = transportConfigurator;
		this.templateName = templateName;
	}

	public void Initialize()
	{
		Uri uri = new Uri(endpoint);
		factory = transportConfigurator.CreateChannelFactory<T>(templateName);
		foreach (OperationDescription operation in factory.Endpoint.Contract.Operations)
		{
			DataContractSerializerOperationBehavior dataContractSerializerOperationBehavior = operation.Behaviors.Find<DataContractSerializerOperationBehavior>();
			if (dataContractSerializerOperationBehavior == null)
			{
				dataContractSerializerOperationBehavior = new DataContractSerializerOperationBehavior(operation);
				operation.Behaviors.Add(dataContractSerializerOperationBehavior);
			}
			dataContractSerializerOperationBehavior.DataContractResolver = new InputDataResolver();
		}
		ClientConnectionSettings val = ClientUtils.CreateConnectionSettingsSameUser(uri, IsSecureConnection(templateName));
		address = new EndpointAddress(uri, ClientFactory.CreateEndpointIdentity(val));
		ULS.SendTraceTag(16823514u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)50, "Binding behavior for endpoint {0}: openTimeout={1}, closeTimeout={2}, sendTimeout={3}", new object[4]
		{
			endpoint,
			factory.Endpoint.Binding.OpenTimeout,
			factory.Endpoint.Binding.CloseTimeout,
			factory.Endpoint.Binding.SendTimeout
		});
		proxy = transportConfigurator.CreateChannel<T>(factory, templateName, address, (ClientIdentity)0);
	}

	private bool IsSecureConnection(string serviceHostName)
	{
		bool result = false;
		IServiceHostConfiguration val = transportConfigurator.GetServiceHostConfigurations()[serviceHostName];
		if (val.Endpoint.Length > 0 && val.Endpoint[0].BindingSecurity != SecurityMode.None)
		{
			result = true;
		}
		return result;
	}

	private void VerifyChannel()
	{
		IChannel channel = (IChannel)(object)proxy;
		if (channel.State == CommunicationState.Faulted || channel.State == CommunicationState.Closed)
		{
			WcfRemoting.SafeAbort((ICommunicationObject)channel, endpoint, (ILogWriter)null);
			proxy = transportConfigurator.CreateChannel<T>(factory, templateName, address, (ClientIdentity)0);
			((IChannel)(object)proxy).Open();
		}
	}

	protected U DoRemoteOperation<U>(string operationName, RemoteOperation<U> operation)
	{
		VerifyChannel();
		try
		{
			return operation(proxy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8746208u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Caught exception while sending " + operationName + " request to " + endpoint + ", " + Logs.ExceptionInfo(ex));
			throw;
		}
	}

	protected void DoRemoteOperation(string operationName, RemoteOperation operation)
	{
		VerifyChannel();
		try
		{
			operation(proxy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8746209u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, "Caught exception while sending " + operationName + " request to " + endpoint + ", " + Logs.ExceptionInfo(ex));
			throw;
		}
	}
}
