using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002443 RID: 9283
	[Serializable]
	internal class SPWebhookNotificationPayload
	{
		// Token: 0x06016D7A RID: 93562 RVA: 0x008B83C6 File Offset: 0x008B65C6
		public void AddEvent(SPWebhookNotificationEvent eventToAdd)
		{
			this.eventList.Add(eventToAdd);
		}

		// Token: 0x17006D91 RID: 28049
		// (get) Token: 0x06016D7B RID: 93563 RVA: 0x008B83D4 File Offset: 0x008B65D4
		public IReadOnlyList<SPWebhookNotificationEvent> value
		{
			get
			{
				return this.eventList.AsReadOnly();
			}
		}

		// Token: 0x06016D7C RID: 93564 RVA: 0x008B83E4 File Offset: 0x008B65E4
		public string SerializeWebhookNotificationPayload(JavaScriptSerializer serializer)
		{
			string text = null;
			try
			{
				text = serializer.Serialize(this);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(18163147U, ULSCat.msoulscat_WSS_General, ex, "Caught exception serializing webhook notification payload.  Ignoring exception.", new object[0]);
			}
			return text;
		}

		// Token: 0x0400E968 RID: 59752
		private List<SPWebhookNotificationEvent> eventList = new List<SPWebhookNotificationEvent>();
	}
}
