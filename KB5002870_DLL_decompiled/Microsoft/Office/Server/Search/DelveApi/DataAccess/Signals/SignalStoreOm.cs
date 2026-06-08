using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Analytics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Signals;

internal class SignalStoreOm : ISignalStore
{
	private readonly SearchServiceApplicationProxy ssaProxy;

	private readonly IDelveApiContext apiContext;

	public SignalStoreOm(IDelveApiContext apiContext)
	{
		this.apiContext = apiContext;
		ssaProxy = GetSearchServiceApplicationProxy();
	}

	public Task<bool> PostSignalsAsync(Signal[] signals)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		List<AnalyticsSignal> list = new List<AnalyticsSignal>();
		string userId = GetUserId();
		Guid tenantId = GetTenantId();
		foreach (Signal signal in signals)
		{
			AnalyticsSignal val = new AnalyticsSignal();
			AnalyticsActor val2 = new AnalyticsActor();
			val2.Id = ((signal.SignalActor != null) ? (signal.SignalActor.Id ?? userId) : userId);
			val2.TenantId = tenantId;
			val.Actor = val2;
			if (signal.SignalItem != null)
			{
				AnalyticsItem val3 = new AnalyticsItem();
				val3.Id = signal.SignalItem.Id ?? "0";
				AnalyticsItem val4 = val3;
				if (signal.SignalItem.PropertyBag != null)
				{
					val4.Properties = (Dictionary<string, string>)signal.SignalItem.PropertyBag;
				}
				val.Item = val4;
			}
			if (signal.SignalAction != null)
			{
				AnalyticsAction val5 = new AnalyticsAction();
				val5.ActionType = signal.SignalAction.ActionType;
				val5.UserTime = signal.SignalAction.UserTime;
				val5.ExpireTime = signal.SignalAction.Expires;
				AnalyticsAction val6 = val5;
				if (signal.SignalAction.PropertyBag != null)
				{
					val6.Properties = (Dictionary<string, string>)signal.SignalAction.PropertyBag;
				}
				val.Action = val6;
			}
			val.Source = signal.Source;
			list.Add(val);
		}
		ULS.SendTraceTag(7907276u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "Sending {0} signals", list.Count);
		ssaProxy.SendAnalyticsSignals(list);
		return Task.FromResult(result: true);
	}

	private Guid GetTenantId()
	{
		SPContext sPContext = ((DelveApiContext)apiContext).SPContext;
		if (sPContext == null)
		{
			ULS.SendTraceTag(8938124u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "SignalStoreOm.GetTenantId: spContext is null.");
			return Guid.Empty;
		}
		SPSiteSubscription siteSubscription = sPContext.SiteSubscription;
		if (siteSubscription == null)
		{
			return Guid.Empty;
		}
		return SPSiteSubscriptionIdentifier.op_Implicit(siteSubscription.Id);
	}

	private string GetUserId()
	{
		string currentThreadUserLogin = SignalApi.GetCurrentThreadUserLogin();
		if (currentThreadUserLogin == null)
		{
			ULS.SendTraceTag(8938125u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Verbose, "SignalStoreOm.GetUserId: userId is null.");
		}
		return currentThreadUserLogin;
	}

	private SearchServiceApplicationProxy GetSearchServiceApplicationProxy()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DelveApi-Dependency-SignalStoreOm-SearchServiceProxy", TaggingUtilities.ReserveTag(17904842u), TaggingUtilities.ReserveTag(17904843u), TaggingUtilities.ReserveTag(17904844u), (SPLogType)0);
		SPServiceContext current = SPServiceContext.Current;
		if (current == (SPServiceContext)null)
		{
			string message = "SPServiceContext is null";
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17904845u), message);
			throw new InvalidOperationException(message);
		}
		SearchServiceApplicationProxy result = SearchServiceApplicationProxy.GetProxy(current) as SearchServiceApplicationProxy;
		sPReliabilityMonitor.Success();
		return result;
	}
}
