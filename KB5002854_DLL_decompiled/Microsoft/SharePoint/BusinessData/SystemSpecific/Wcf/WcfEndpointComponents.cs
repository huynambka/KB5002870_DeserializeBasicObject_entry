using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class WcfEndpointComponents
{
	private Type clientBaseType;

	private Binding binding;

	private EndpointAddress endpointAddress;

	public Type ClientBaseType
	{
		get
		{
			return clientBaseType;
		}
		set
		{
			clientBaseType = value;
		}
	}

	public Binding Binding
	{
		get
		{
			return binding;
		}
		set
		{
			binding = value;
		}
	}

	public EndpointAddress EndpointAddress
	{
		get
		{
			return endpointAddress;
		}
		set
		{
			endpointAddress = value;
		}
	}

	public WcfEndpointComponents(Type baseType, Binding endpointBinding, EndpointAddress address)
	{
		clientBaseType = baseType;
		binding = endpointBinding;
		endpointAddress = address;
	}
}
