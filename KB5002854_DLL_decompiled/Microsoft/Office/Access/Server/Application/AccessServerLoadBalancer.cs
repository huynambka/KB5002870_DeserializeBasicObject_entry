using System;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Application;

internal sealed class AccessServerLoadBalancer : LoadBalancer
{
	private static readonly UlsEvents s_events = new UlsEvents
	{
		InvalidSession = ULSEvent.eventAccSrv14AdsInvalidOrTimedOutSession_ss,
		WfeWebException = ULSEvent.eventAccSrv14WfeWebException_ssss,
		WfeSoapException = ULSEvent.eventAccSrv14WfeSoapException_ssss,
		WfeWebUnableToReachServer = ULSEvent.eventAccSrv14WfeUnableToReachAds_ssss,
		WfeInvalidSessionsId = ULSEvent.eventAccSrv14WfeInvalidSessionID_s,
		WfeServerNotAvailable = ULSEvent.eventAccSrv14WfeAdsNotAvailable_sss,
		WfeNoServerInList = ULSEvent.eventAccSrv14WfeNoAdsAvailable_s,
		WfeServerAddedToList = ULSEvent.eventAccSrv14WfeAdsAdded_ss,
		WfeServerRemovedFromList = ULSEvent.eventAccSrv14WfeAdsRemoved_ss
	};

	internal new static UlsEvents StaticProxyEvents => s_events;

	protected internal override UlsEvents ProxyEvents => StaticProxyEvents;

	protected internal override bool EcsSettingsAvailable => AccessServerSession.Host.Settings != null;

	protected override LoadBalancingScheme EcsLoadBalancingScheme => LoadBalancingScheme.RoundRobin;

	protected override EcsInstanceInformation[] FarmServerList => AccessServerSession.Host.EcsList;

	protected override IExcelServerProxyHost ProxyHost => AccessServerSession.Host;

	internal AccessServerLoadBalancer()
	{
	}

	protected internal override AccessModel DetermineAccessModel()
	{
		return AccessServerSession.Host.DetermineAccessModel();
	}

	protected internal override ServerSession CreateNewSession(ServerInfo serverInfo, SessionId ecsSessionId, bool failover, string previousServerId)
	{
		return new AccessServerSession(serverInfo, ecsSessionId, failover, previousServerId);
	}

	protected internal override BaseServerSessionException NewRetryErrorException()
	{
		return NewRetryErrorException(null);
	}

	protected internal override BaseServerSessionException NewRetryErrorException(Exception ex)
	{
		AccessServerMessage message = new AccessServerMessage(AccessServerMessageId.RetryError, BrandStrings.AccessServices);
		return new AccessServerSessionException(message, ex);
	}

	internal override ServerInfo GetNextServer()
	{
		return base.GetNextServer();
	}
}
