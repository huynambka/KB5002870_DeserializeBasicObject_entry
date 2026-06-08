using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;

namespace Microsoft.BusinessData.SystemSpecific.Wcf;

public abstract class BdcClientBase<TChannel> : ClientBase<TChannel>, IBdcClientBase where TChannel : class
{
	private IBdcClientBaseExtender clientBaseExtender;

	public IBdcClientBaseExtender ClientBaseExtender
	{
		get
		{
			return clientBaseExtender;
		}
		set
		{
			clientBaseExtender = value;
		}
	}

	protected BdcClientBase()
	{
	}

	protected BdcClientBase(InstanceContext callbackInstance)
		: base(callbackInstance)
	{
	}

	protected BdcClientBase(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	protected BdcClientBase(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	protected BdcClientBase(InstanceContext callbackInstance, string endpointConfigurationName)
		: base(callbackInstance, endpointConfigurationName)
	{
	}

	protected BdcClientBase(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	protected BdcClientBase(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	protected BdcClientBase(InstanceContext callbackInstance, Binding binding, EndpointAddress remoteAddress)
		: base(callbackInstance, binding, remoteAddress)
	{
	}

	protected BdcClientBase(InstanceContext callbackInstance, string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(callbackInstance, endpointConfigurationName, remoteAddress)
	{
	}

	protected BdcClientBase(InstanceContext callbackInstance, string endpointConfigurationName, string remoteAddress)
		: base(callbackInstance, endpointConfigurationName, remoteAddress)
	{
	}

	public void ReplaceClientCredentials(ClientCredentials clientCredentials)
	{
		if (clientCredentials == null)
		{
			throw new ArgumentNullException("clientCredentials");
		}
		base.ChannelFactory.Endpoint.Behaviors.Remove<ClientCredentials>();
		base.ChannelFactory.Endpoint.Behaviors.Add(clientCredentials);
		base.ChannelFactory.Credentials.SupportInteractive = false;
	}

	protected override TChannel CreateChannel()
	{
		lock (base.ChannelFactory)
		{
			if (ClientBaseExtender != null)
			{
				try
				{
					TChannel val = ClientBaseExtender.CreateChannel(base.ChannelFactory);
					if (val != null)
					{
						return val;
					}
				}
				catch (NotImplementedException)
				{
				}
			}
		}
		return base.CreateChannel();
	}
}
