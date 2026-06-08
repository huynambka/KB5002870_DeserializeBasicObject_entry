using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.Signals;
using Microsoft.Office.Server.Search.DelveApi.DataModel;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint;

internal class AnalyticsSignals
{
	private const int ExpireNumberOfDays = 90;

	private readonly ISignalStore signalStore;

	private readonly SignalConverter signalConverter;

	public AnalyticsSignals(IDelveApiContext apiContext)
	{
		IHttpClient httpClient = apiContext.DataAccessFactory.CreateSharePointHttpClient();
		signalStore = apiContext.DataAccessFactory.CreateSignalStore(httpClient);
		signalConverter = new SignalConverter(apiContext.ClientType);
	}

	public Task<bool> SendSignals(IEnumerable<RequestSignal> requestSignals)
	{
		return signalStore.PostSignalsAsync(requestSignals.Select(signalConverter.ConvertToSignalStoreSignal).ToArray());
	}

	public Task<bool> TagItem(string actorId, string docId, string tagTitle)
	{
		try
		{
			ULS.SendTraceTag(7386368u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.TagItem({0},{1},...) start.", actorId, docId);
			return PostTagSignal(actorId, docId, tagTitle, "Add");
		}
		finally
		{
			ULS.SendTraceTag(7386369u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.TagItem end.");
		}
	}

	public Task<bool> UnTagItem(string actorId, string docId, string tagTitle)
	{
		try
		{
			ULS.SendTraceTag(7386370u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.UnTagItem({0},{1},...) start.", actorId, docId);
			return PostTagSignal(actorId, docId, tagTitle, "Remove");
		}
		finally
		{
			ULS.SendTraceTag(7386371u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.UnTagItem end.");
		}
	}

	public Task<bool> LikeItem(string actorId, string docId)
	{
		try
		{
			ULS.SendTraceTag(7386372u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.LikeItem({0},{1}) start.", actorId, docId);
			return PostLikeSignal(actorId, docId, "1");
		}
		finally
		{
			ULS.SendTraceTag(7386373u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.LikeItem end.");
		}
	}

	public Task<bool> UnLikeItem(string actorId, string docId)
	{
		try
		{
			ULS.SendTraceTag(7386374u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.UnLikeItem({0},{1}) start.", actorId, docId);
			return PostLikeSignal(actorId, docId, "0");
		}
		finally
		{
			ULS.SendTraceTag(7386375u, ULSCat.msoulscat_SEARCH_DelveMiddleTier, ULSTraceLevel.Medium, "AnalyticsSignals.UnLikeItem end.");
		}
	}

	private Task<bool> PostLikeSignal(string actorId, string docId, string likeType)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalActor = new SignalActor(actorId);
		signal.SignalAction = new SignalAction("Like");
		signal.SignalAction.PropertyBag.Add("LikeType", likeType);
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.Expires = utcNow.AddDays(90.0);
		signal.SignalItem = new SignalItem(docId);
		return signalStore.PostSignalsAsync(new Signal[1] { signal });
	}

	private Task<bool> PostTagSignal(string actorId, string docId, string tagName, string tagAction)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalActor = new SignalActor(actorId);
		signal.SignalAction = new SignalAction("Tag");
		signal.SignalAction.PropertyBag.Add("TagAction", tagAction);
		signal.SignalAction.PropertyBag.Add("TagName", tagName);
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.Expires = utcNow.AddDays(90.0);
		signal.SignalItem = new SignalItem(docId);
		return signalStore.PostSignalsAsync(new Signal[1] { signal });
	}
}
