namespace Microsoft.SharePoint.Webhooks;

internal enum SPWebhookNotificationRequestState
{
	Queued,
	BeginGetRequestStream,
	BeginGetResponse,
	Complete
}
