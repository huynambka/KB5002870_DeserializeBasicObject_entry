using System;
using System.Globalization;
using System.Net;

namespace Microsoft.SharePoint.Webhooks;

internal class SPWebhookNotificationRequest
{
	public Guid WorkItemId { get; private set; }

	public SPWebhookNotificationRequestState State { get; private set; }

	public SPWebhookWorkItemProperties WorkItemProperties { get; private set; }

	public string PayloadString { get; private set; }

	public SPWebhookNotificationStatus FinalStatus { get; private set; }

	public IAsyncResult AsyncResult { get; private set; }

	public HttpWebRequest WebRequest { get; private set; }

	public DateTime Timeout { get; private set; }

	public SPWebhookNotificationRequest(Guid workItemId, string payloadString, SPWebhookWorkItemProperties workItemProperties)
	{
		State = SPWebhookNotificationRequestState.Queued;
		WorkItemId = workItemId;
		PayloadString = payloadString;
		WorkItemProperties = workItemProperties;
	}

	public void AdvanceToBeginGetRequestStream(HttpWebRequest webRequest, IAsyncResult asyncResult)
	{
		if (State != SPWebhookNotificationRequestState.Queued)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Current state ({0}) is not Queued.", new object[1] { State }));
		}
		State = SPWebhookNotificationRequestState.BeginGetRequestStream;
		AsyncResult = asyncResult;
		WebRequest = webRequest;
		Timeout = DateTime.Now.AddMilliseconds(5000.0);
	}

	public void AdvanceToBeginGetResponse(IAsyncResult asyncResult)
	{
		if (State != SPWebhookNotificationRequestState.BeginGetRequestStream)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Current state ({0}) is not BeginGetRequestStream.", new object[1] { State }));
		}
		State = SPWebhookNotificationRequestState.BeginGetResponse;
		AsyncResult = asyncResult;
		Timeout = DateTime.Now.AddMilliseconds(5000.0);
	}

	public void AdvanceToCompleted(SPWebhookNotificationStatus finalStatus)
	{
		State = SPWebhookNotificationRequestState.Complete;
		FinalStatus = finalStatus;
		AsyncResult = null;
		WebRequest = null;
	}
}
