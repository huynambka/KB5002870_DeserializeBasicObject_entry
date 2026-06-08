using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;
using Microsoft.Office.Server.Search.DelveApi.DataModel;
using Microsoft.Office.Server.Search.DelveApi.REST;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals;

internal sealed class SignalConverter
{
	private readonly string clientType;

	public SignalConverter(string clientType)
	{
		this.clientType = clientType;
	}

	public Signal ConvertToSignalStoreSignal(RequestSignal requestSignal)
	{
		return requestSignal.Type switch
		{
			RequestSignalType.Clicked => ConvertToClickedSignal(requestSignal), 
			RequestSignalType.Elevated => ConvertToElevatedSignal(requestSignal), 
			RequestSignalType.FeedConsumed => ConvertToFeedConsumedSignal(requestSignal), 
			RequestSignalType.ProfileViewed => ConvertToViralNotificationSignal(requestSignal), 
			RequestSignalType.Shown => ConvertToShownSignal(requestSignal), 
			RequestSignalType.Tag => ConvertToTagSignal(requestSignal), 
			RequestSignalType.Untag => ConvertToTagSignal(requestSignal), 
			RequestSignalType.Follow => ConvertToFollowSignal(requestSignal), 
			RequestSignalType.UnFollow => ConvertToFollowSignal(requestSignal), 
			_ => throw new MiddleTierBadRequestException(DelveApiErrorCode.SignalStorePostFailedInvalidParameter, "Unknown signal type {0}.", requestSignal.Type), 
		};
	}

	internal Signal ConvertToElevatedSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("Elevate");
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.PropertyBag.Add("Context", requestSignal.Context);
		signal.SignalItem = new SignalItem(requestSignal.UserEmail);
		signal.SignalActor = new SignalActor(null);
		signal.Source = clientType;
		return signal;
	}

	internal Signal ConvertToShownSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("Shown");
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.PropertyBag.Add("clientType", clientType);
		signal.SignalAction.PropertyBag.Add("sourcePage", requestSignal.SourcePage);
		if (!string.IsNullOrEmpty(requestSignal.TagName))
		{
			signal.SignalAction.PropertyBag.Add("tagName", requestSignal.TagName);
		}
		signal.SignalAction.PropertyBag.Add("queryText", requestSignal.QueryText);
		signal.SignalItem = new SignalItem(requestSignal.ImpressionId);
		foreach (KeyValuePair<string, string> item in requestSignal.Items)
		{
			signal.SignalItem.PropertyBag.Add(item.Key, item.Value);
		}
		signal.SignalActor = new SignalActor(null);
		signal.Source = clientType;
		return signal;
	}

	internal Signal ConvertToTagSignal(RequestSignal requestSignal)
	{
		bool flag = string.IsNullOrEmpty(requestSignal.DocumentUrl);
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("Tag")
		{
			UserTime = utcNow
		};
		signal.SignalActor = new SignalActor(requestSignal.ActorId);
		signal.SignalItem = new SignalItem(flag ? requestSignal.UserEmail : requestSignal.DocumentUrl);
		signal.Source = clientType;
		Signal signal2 = signal;
		signal2.SignalAction.PropertyBag.Add("TagAction", (requestSignal.Type == RequestSignalType.Tag) ? "Add" : "Remove");
		signal2.SignalAction.PropertyBag.Add("TagName", requestSignal.TagName);
		if (requestSignal.Type == RequestSignalType.Tag)
		{
			if (requestSignal.AddTagToActor)
			{
				signal2.SignalAction.PropertyBag.Add("AddTagToActor", "True");
			}
			if (requestSignal.FollowTag)
			{
				signal2.SignalAction.PropertyBag.Add("FollowTag", "True");
			}
		}
		if (flag)
		{
			signal2.SignalItem.PropertyBag.Add("ItemType", "User");
		}
		return signal2;
	}

	internal Signal ConvertToFollowSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("Follow")
		{
			UserTime = utcNow
		};
		signal.SignalActor = new SignalActor(requestSignal.ActorId);
		signal.SignalItem = new SignalItem(requestSignal.TagName ?? requestSignal.DocumentUrl);
		signal.Source = clientType;
		Signal signal2 = signal;
		signal2.SignalAction.PropertyBag.Add("ActionVerb", (requestSignal.Type == RequestSignalType.Follow) ? "Follow" : "UnFollow");
		return signal2;
	}

	internal Signal ConvertToClickedSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("Clicked");
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.PropertyBag.Add("clientType", clientType);
		signal.SignalAction.PropertyBag.Add("sourcePage", requestSignal.SourcePage);
		signal.SignalAction.PropertyBag.Add("clickRank", requestSignal.DocumentPosition);
		signal.SignalAction.PropertyBag.Add("itemId", requestSignal.DocumentId);
		signal.SignalAction.PropertyBag.Add("clickType", requestSignal.ClickType);
		signal.SignalItem = new SignalItem(requestSignal.DocumentUrl);
		signal.SignalItem.PropertyBag.Add("piPageImpression", requestSignal.ImpressionId);
		if (requestSignal.Items != null)
		{
			foreach (KeyValuePair<string, string> item in requestSignal.Items)
			{
				signal.SignalItem.PropertyBag[item.Key] = item.Value;
			}
		}
		signal.SignalActor = new SignalActor(null);
		signal.Source = clientType;
		return signal;
	}

	internal Signal ConvertToFeedConsumedSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("ForFeedConsumed");
		signal.SignalAction.UserTime = utcNow;
		signal.SignalAction.PropertyBag.Add("LastPositionSeen", 0.ToString(CultureInfo.InvariantCulture));
		signal.SignalItem = new SignalItem("null");
		signal.SignalActor = new SignalActor(null);
		signal.Source = clientType;
		return signal;
	}

	internal Signal ConvertToViralNotificationSignal(RequestSignal requestSignal)
	{
		DateTime utcNow = DateTime.UtcNow;
		Signal signal = new Signal();
		signal.SignalAction = new SignalAction("ViralNotification");
		signal.SignalAction.UserTime = utcNow;
		signal.SignalItem = new SignalItem(requestSignal.UserEmail);
		signal.SignalActor = new SignalActor(null);
		signal.Source = clientType;
		return signal;
	}
}
