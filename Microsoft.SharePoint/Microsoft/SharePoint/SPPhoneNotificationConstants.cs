using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DC2 RID: 7618
	internal static class SPPhoneNotificationConstants
	{
		// Token: 0x0400C59A RID: 50586
		internal const string PhonePNSubscribersListFolder = "_private/PhonePNSubscriptions";

		// Token: 0x0400C59B RID: 50587
		internal const string PhonePNSubscribersListFolderv0 = "PhonePNSubscriptions";

		// Token: 0x0400C59C RID: 50588
		internal const int PhonePNSubscribersListTemplateType = 2000;

		// Token: 0x0400C59D RID: 50589
		internal const string PhonePNSubscribersListTitle = "Push Notification Subscription Store";

		// Token: 0x0400C59E RID: 50590
		internal const int PhonePNSubscriberQueryLimit = 2000;

		// Token: 0x0400C59F RID: 50591
		internal const string QueryTextFieldFilter = "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' />\r\n                                    <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>";

		// Token: 0x0400C5A0 RID: 50592
		internal const string QueryTextFieldIsNullFilter = "<Where>\r\n                                <IsNull>\r\n                                    <FieldRef Name='{0}' />\r\n                                </IsNull>\r\n                            </Where>";

		// Token: 0x0400C5A1 RID: 50593
		internal const string QueryLookupFieldFilter = "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' LookupId='TRUE' />\r\n                                    <Value Type='Integer'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>";

		// Token: 0x0400C5A2 RID: 50594
		internal const int PerUserSubscriptionQuota = 10;

		// Token: 0x0400C5A3 RID: 50595
		internal static readonly string SubscriberReadFilter = "<Where>\r\n                              <And>\r\n                                <Eq>\r\n                                  <FieldRef Name='Author' LookupId='TRUE' />\r\n                                  <Value Type='Integer'>{0}</Value>\r\n                                </Eq>\r\n                                <Eq>\r\n                                  <FieldRef Name='DeviceAppInstanceId' />\r\n                                  <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                              </And>\r\n                          </Where>";

		// Token: 0x02001DC3 RID: 7619
		internal static class FieldNames
		{
			// Token: 0x0400C5A4 RID: 50596
			internal const string DeviceIdField = "DeviceAppInstanceId";

			// Token: 0x0400C5A5 RID: 50597
			internal const string ServiceTokenField = "ServiceToken";

			// Token: 0x0400C5A6 RID: 50598
			internal const string UserField = "Author";

			// Token: 0x0400C5A7 RID: 50599
			internal const string CreatedOnField = "Created";

			// Token: 0x0400C5A8 RID: 50600
			internal const string CustomArgsField = "CustomArgs";

			// Token: 0x0400C5A9 RID: 50601
			internal const string SubscriberTypeField = "SubscriberType";

			// Token: 0x0400C5AA RID: 50602
			internal const string ModifiedField = "Modified";
		}
	}
}
