using System;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x02003852 RID: 14418
	internal enum BdcNotificationErrorCode
	{
		// Token: 0x0401AF80 RID: 110464
		InvalidOperation,
		// Token: 0x0401AF81 RID: 110465
		NotificationContextTooLong,
		// Token: 0x0401AF82 RID: 110466
		CallbackUriTooLong,
		// Token: 0x0401AF83 RID: 110467
		InvalidCallbackType,
		// Token: 0x0401AF84 RID: 110468
		DynamicEntityNotSupported,
		// Token: 0x0401AF85 RID: 110469
		SubscriptionIdNotReturned,
		// Token: 0x0401AF86 RID: 110470
		SubscriptionIdNotFound,
		// Token: 0x0401AF87 RID: 110471
		SubscriptionIdTampered,
		// Token: 0x0401AF88 RID: 110472
		CallbackTypesXmlNotLoaded,
		// Token: 0x0401AF89 RID: 110473
		ExternalSubscriptionFeatureNotActivated,
		// Token: 0x0401AF8A RID: 110474
		ExternalSubscriptionListNotFound,
		// Token: 0x0401AF8B RID: 110475
		NotificationProcessorNotFound
	}
}
