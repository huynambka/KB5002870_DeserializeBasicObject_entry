using System;
using System.ServiceModel;

namespace Microsoft.Office.Server.Search.Query.Ims.LoadBalancer;

internal sealed class ImsClientSettings
{
	public delegate ChannelFactory<IImsService> ChannelFactoryCreator(string endpointConfigurationName);

	public enum Mode
	{
		Regular,
		Echoing,
		Forwarding
	}

	internal int ProbeInterval { get; set; }

	internal Guid Id { get; set; }

	internal string ApplicationName { get; set; }

	internal QueryPerformanceCounterManager QueryPerformanceCounterManager { get; set; }

	internal bool UseStaticLoadBalancer { get; set; }

	public int DefaultQueryTimeout { get; set; }

	public double ProbeTimeout { get; set; }

	public ChannelFactoryCreator CreateChannelFactory { get; set; }

	public Mode QueryMode { get; set; }
}
