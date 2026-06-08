namespace Microsoft.SharePoint.Webhooks;

internal enum SPWebhookNotificationStatus
{
	Success,
	ErrorUnknown,
	ErrorException,
	ErrorWebException,
	ErrorRedirect,
	ErrorClientError,
	ErrorServerError,
	ErrorTimeout,
	ErrorNotFound,
	ErrorExpectedClientError
}
