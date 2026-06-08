using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Services;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class QueueServiceProxy : IQueueService, IDisposable
{
	private static Lazy<ChannelFactory<IQueueService>> s_channelFactory = new Lazy<ChannelFactory<IQueueService>>(() => ServiceWCFUtility.CreateChannelFactoryForServiceCalls<IQueueService>("Queue", new NetTcpBinding
	{
		MaxReceivedMessageSize = 1073741824L
	}, new IEndpointBehavior[0]));

	private static EndpointIdentity s_endpointIdentity = ServiceWCFUtility.CreateEndpointIdentityForService(((SPWindowsService)PsiService.Local.QueueService).ProcessIdentity);

	private IQueueService _client;

	public static void WarmUp()
	{
		_ = s_channelFactory.Value;
	}

	public static QueueServiceProxy GetInstance(Guid serviceAppId, Guid? serverId)
	{
		return new QueueServiceProxy(ServiceWCFUtility.GetClientChannelForService("Queue", s_channelFactory.Value, s_endpointIdentity, ProjectQueueService.Local.Settings.NetTcpPort, serverId));
	}

	private QueueServiceProxy(IQueueService client)
	{
		_client = client;
	}

	public void NotifyJobAvailable(Guid siteId, int jobCount)
	{
		_client.NotifyJobAvailable(siteId, jobCount);
	}

	public void NotifySiteMove(Guid siteId)
	{
		_client.NotifySiteMove(siteId);
	}

	public void CancelJob(Guid siteId, Guid jobId)
	{
		_client.CancelJob(siteId, jobId);
	}

	public Guid[] GetServicedSiteIds()
	{
		return _client.GetServicedSiteIds();
	}

	public QueueInFlightJobData[] GetInFlightJobData()
	{
		return _client.GetInFlightJobData();
	}

	public QueueServiceInternalStateData[] GetServiceInternalStateData()
	{
		return _client.GetServiceInternalStateData();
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
