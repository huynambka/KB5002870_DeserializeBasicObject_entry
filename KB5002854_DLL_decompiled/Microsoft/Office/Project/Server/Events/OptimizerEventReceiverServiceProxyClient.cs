using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Events;

public class OptimizerEventReceiverServiceProxyClient : ClientBase<IOptimizerEventReceiverRemote>, IOptimizerEventReceiverRemote
{
	public OptimizerEventReceiverServiceProxyClient()
	{
	}

	public OptimizerEventReceiverServiceProxyClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public OptimizerEventReceiverServiceProxyClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public OptimizerEventReceiverServiceProxyClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public OptimizerEventReceiverServiceProxyClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public void OnOptimizerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e)
	{
		base.Channel.OnOptimizerSolutionCommittedRemote(contextInfo, eventHandlerUid, e);
	}

	public void OnPlannerSolutionCommittedRemote(PSContextInfo contextInfo, Guid eventHandlerUid, OptimizerSolutionCommittedArgs e)
	{
		base.Channel.OnPlannerSolutionCommittedRemote(contextInfo, eventHandlerUid, e);
	}
}
