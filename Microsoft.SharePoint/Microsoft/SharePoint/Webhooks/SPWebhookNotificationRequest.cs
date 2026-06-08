using System;
using System.Globalization;
using System.Net;

namespace Microsoft.SharePoint.Webhooks
{
	// Token: 0x02002444 RID: 9284
	internal class SPWebhookNotificationRequest
	{
		// Token: 0x06016D7D RID: 93565 RVA: 0x008B842C File Offset: 0x008B662C
		public SPWebhookNotificationRequest(Guid workItemId, string payloadString, SPWebhookWorkItemProperties workItemProperties)
		{
			this.State = SPWebhookNotificationRequestState.Queued;
			this.WorkItemId = workItemId;
			this.PayloadString = payloadString;
			this.WorkItemProperties = workItemProperties;
		}

		// Token: 0x17006D92 RID: 28050
		// (get) Token: 0x06016D7E RID: 93566 RVA: 0x008B8450 File Offset: 0x008B6650
		// (set) Token: 0x06016D7F RID: 93567 RVA: 0x008B8458 File Offset: 0x008B6658
		public Guid WorkItemId { get; private set; }

		// Token: 0x17006D93 RID: 28051
		// (get) Token: 0x06016D80 RID: 93568 RVA: 0x008B8461 File Offset: 0x008B6661
		// (set) Token: 0x06016D81 RID: 93569 RVA: 0x008B8469 File Offset: 0x008B6669
		public SPWebhookNotificationRequestState State { get; private set; }

		// Token: 0x17006D94 RID: 28052
		// (get) Token: 0x06016D82 RID: 93570 RVA: 0x008B8472 File Offset: 0x008B6672
		// (set) Token: 0x06016D83 RID: 93571 RVA: 0x008B847A File Offset: 0x008B667A
		public SPWebhookWorkItemProperties WorkItemProperties { get; private set; }

		// Token: 0x17006D95 RID: 28053
		// (get) Token: 0x06016D84 RID: 93572 RVA: 0x008B8483 File Offset: 0x008B6683
		// (set) Token: 0x06016D85 RID: 93573 RVA: 0x008B848B File Offset: 0x008B668B
		public string PayloadString { get; private set; }

		// Token: 0x17006D96 RID: 28054
		// (get) Token: 0x06016D86 RID: 93574 RVA: 0x008B8494 File Offset: 0x008B6694
		// (set) Token: 0x06016D87 RID: 93575 RVA: 0x008B849C File Offset: 0x008B669C
		public SPWebhookNotificationStatus FinalStatus { get; private set; }

		// Token: 0x17006D97 RID: 28055
		// (get) Token: 0x06016D88 RID: 93576 RVA: 0x008B84A5 File Offset: 0x008B66A5
		// (set) Token: 0x06016D89 RID: 93577 RVA: 0x008B84AD File Offset: 0x008B66AD
		public IAsyncResult AsyncResult { get; private set; }

		// Token: 0x17006D98 RID: 28056
		// (get) Token: 0x06016D8A RID: 93578 RVA: 0x008B84B6 File Offset: 0x008B66B6
		// (set) Token: 0x06016D8B RID: 93579 RVA: 0x008B84BE File Offset: 0x008B66BE
		public HttpWebRequest WebRequest { get; private set; }

		// Token: 0x17006D99 RID: 28057
		// (get) Token: 0x06016D8C RID: 93580 RVA: 0x008B84C7 File Offset: 0x008B66C7
		// (set) Token: 0x06016D8D RID: 93581 RVA: 0x008B84CF File Offset: 0x008B66CF
		public DateTime Timeout { get; private set; }

		// Token: 0x06016D8E RID: 93582 RVA: 0x008B84D8 File Offset: 0x008B66D8
		public void AdvanceToBeginGetRequestStream(HttpWebRequest webRequest, IAsyncResult asyncResult)
		{
			if (this.State != SPWebhookNotificationRequestState.Queued)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Current state ({0}) is not Queued.", new object[] { this.State }));
			}
			this.State = SPWebhookNotificationRequestState.BeginGetRequestStream;
			this.AsyncResult = asyncResult;
			this.WebRequest = webRequest;
			this.Timeout = DateTime.Now.AddMilliseconds(5000.0);
		}

		// Token: 0x06016D8F RID: 93583 RVA: 0x008B854C File Offset: 0x008B674C
		public void AdvanceToBeginGetResponse(IAsyncResult asyncResult)
		{
			if (this.State != SPWebhookNotificationRequestState.BeginGetRequestStream)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Current state ({0}) is not BeginGetRequestStream.", new object[] { this.State }));
			}
			this.State = SPWebhookNotificationRequestState.BeginGetResponse;
			this.AsyncResult = asyncResult;
			this.Timeout = DateTime.Now.AddMilliseconds(5000.0);
		}

		// Token: 0x06016D90 RID: 93584 RVA: 0x008B85B7 File Offset: 0x008B67B7
		public void AdvanceToCompleted(SPWebhookNotificationStatus finalStatus)
		{
			this.State = SPWebhookNotificationRequestState.Complete;
			this.FinalStatus = finalStatus;
			this.AsyncResult = null;
			this.WebRequest = null;
		}
	}
}
