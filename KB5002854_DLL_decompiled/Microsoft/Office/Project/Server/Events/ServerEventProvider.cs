using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Services;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Events;

internal class ServerEventProvider : IServerEventRemote, IDisposable
{
	private static Lazy<ChannelFactory<IEventService>> s_channelFactory = new Lazy<ChannelFactory<IEventService>>(() => ServiceWCFUtility.CreateChannelFactoryForServiceCalls<IEventService>("Event", EventServiceBinding.CreateClientBinding(), new IEndpointBehavior[0]));

	private static EndpointIdentity s_endpointIdentity = ServiceWCFUtility.CreateEndpointIdentityForService(((SPWindowsService)PsiService.Local.EventService).ProcessIdentity);

	private IEventService _client;

	public static void WarmUp()
	{
		_ = s_channelFactory.Value;
	}

	public static ServerEventProvider GetInstance(Guid serviceAppId, Guid? serverId = null)
	{
		return new ServerEventProvider(ServiceWCFUtility.GetClientChannelForService("Event", s_channelFactory.Value, s_endpointIdentity, ProjectEventService.Local.Settings.NetTcpPort, serverId));
	}

	private ServerEventProvider(IEventService client)
	{
		_client = client;
	}

	IPreEventArgs IServerEventRemote.FirePreDelegate(PSContextInfo contextInfo, string name, IPreEventArgs args)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPMonitoredScope val = new SPMonitoredScope("Events : FirePreDelegate : " + args.GetType().Name, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (!(args is SerializableEventArgs e))
			{
				throw new ArgumentException("The event arguments must implement IPreEventArgs and be derived from SerializableEventArgs.", "args");
			}
			byte[] serialized = _client.FirePreDelegate(contextInfo, name, e.BinarySerialize());
			return SerializableEventArgs.BinaryDeserialize(serialized) as IPreEventArgs;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	void IServerEventRemote.FirePostDelegate(PSContextInfo contextInfo, string name, IPostEventArgs args)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		SPMonitoredScope val = new SPMonitoredScope("Events : FirePostDelegate : " + args.GetType().Name, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			if (!(args is PostEventArgs e))
			{
				throw new ArgumentException("The event arguments must be derived from PostEventArgs.", "args");
			}
			_client.FirePostDelegate(contextInfo, name, e.BinarySerialize());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void Dispose()
	{
		IClientChannel clientChannel = (IClientChannel)_client;
		if (clientChannel != null)
		{
			clientChannel.Close();
			clientChannel.Dispose();
		}
	}
}
