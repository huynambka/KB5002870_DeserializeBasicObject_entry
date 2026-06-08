using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Security.Permissions;
using System.ServiceModel;
using System.ServiceModel.Channels;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DebuggerStepThrough]
[GeneratedCode("System.ServiceModel", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class RemoteEventServiceClient : ClientBase<IRemoteEventService>, IRemoteEventService
{
	public RemoteEventServiceClient()
	{
	}

	public RemoteEventServiceClient(string endpointConfigurationName)
		: base(endpointConfigurationName)
	{
	}

	public RemoteEventServiceClient(string endpointConfigurationName, string remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RemoteEventServiceClient(string endpointConfigurationName, EndpointAddress remoteAddress)
		: base(endpointConfigurationName, remoteAddress)
	{
	}

	public RemoteEventServiceClient(Binding binding, EndpointAddress remoteAddress)
		: base(binding, remoteAddress)
	{
	}

	public SPRemoteEventResult ProcessEvent(SPRemoteEventProperties properties)
	{
		return base.Channel.ProcessEvent(properties);
	}

	public void ProcessOneWayEvent(SPRemoteEventProperties properties)
	{
		base.Channel.ProcessOneWayEvent(properties);
	}
}
