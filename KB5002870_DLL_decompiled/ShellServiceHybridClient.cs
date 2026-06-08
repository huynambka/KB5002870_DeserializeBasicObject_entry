using System.CodeDom.Compiler;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Online.BOX.Shell.Hybrid;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
internal class ShellServiceHybridClient : ClientBase<IShellServiceHybrid>, IShellServiceHybrid
{
	public ShellServiceHybridClient()
	{
	}

	public ShellServiceHybridClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public ShellServiceHybridClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ShellServiceHybridClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public ShellServiceHybridClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public ShellInfoHybrid GetShellInfoHybrid(ShellInfoRequestHybrid shellInfoRequest)
	{
		return base.Channel.GetShellInfoHybrid(shellInfoRequest);
	}

	public GetServiceAvailabilityResponseHybrid GetServiceAvailabilityHybrid()
	{
		return base.Channel.GetServiceAvailabilityHybrid();
	}

	public void DoNothingHybrid(NavBarDataHybrid ignored0)
	{
		base.Channel.DoNothingHybrid(ignored0);
	}
}
