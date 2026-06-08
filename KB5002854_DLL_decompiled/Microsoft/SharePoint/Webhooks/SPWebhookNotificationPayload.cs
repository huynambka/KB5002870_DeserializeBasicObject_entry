using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Webhooks;

[Serializable]
internal class SPWebhookNotificationPayload
{
	private List<SPWebhookNotificationEvent> eventList = new List<SPWebhookNotificationEvent>();

	public IReadOnlyList<SPWebhookNotificationEvent> value => eventList.AsReadOnly();

	public void AddEvent(SPWebhookNotificationEvent eventToAdd)
	{
		eventList.Add(eventToAdd);
	}

	public string SerializeWebhookNotificationPayload(JavaScriptSerializer serializer)
	{
		string result = null;
		try
		{
			result = serializer.Serialize(this);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18163147u, ULSCat.msoulscat_WSS_General, ex, "Caught exception serializing webhook notification payload.  Ignoring exception.");
		}
		return result;
	}
}
