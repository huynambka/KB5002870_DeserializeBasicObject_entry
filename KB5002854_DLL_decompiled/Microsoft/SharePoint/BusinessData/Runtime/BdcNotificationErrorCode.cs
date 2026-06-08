namespace Microsoft.SharePoint.BusinessData.Runtime;

internal enum BdcNotificationErrorCode
{
	InvalidOperation,
	NotificationContextTooLong,
	CallbackUriTooLong,
	InvalidCallbackType,
	DynamicEntityNotSupported,
	SubscriptionIdNotReturned,
	SubscriptionIdNotFound,
	SubscriptionIdTampered,
	CallbackTypesXmlNotLoaded,
	ExternalSubscriptionFeatureNotActivated,
	ExternalSubscriptionListNotFound,
	NotificationProcessorNotFound
}
