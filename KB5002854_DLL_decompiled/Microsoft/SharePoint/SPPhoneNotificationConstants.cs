namespace Microsoft.SharePoint;

internal static class SPPhoneNotificationConstants
{
	internal static class FieldNames
	{
		internal const string DeviceIdField = "DeviceAppInstanceId";

		internal const string ServiceTokenField = "ServiceToken";

		internal const string UserField = "Author";

		internal const string CreatedOnField = "Created";

		internal const string CustomArgsField = "CustomArgs";

		internal const string SubscriberTypeField = "SubscriberType";

		internal const string ModifiedField = "Modified";
	}

	internal const string PhonePNSubscribersListFolder = "_private/PhonePNSubscriptions";

	internal const string PhonePNSubscribersListFolderv0 = "PhonePNSubscriptions";

	internal const int PhonePNSubscribersListTemplateType = 2000;

	internal const string PhonePNSubscribersListTitle = "Push Notification Subscription Store";

	internal const int PhonePNSubscriberQueryLimit = 2000;

	internal const string QueryTextFieldFilter = "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' />\r\n                                    <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>";

	internal const string QueryTextFieldIsNullFilter = "<Where>\r\n                                <IsNull>\r\n                                    <FieldRef Name='{0}' />\r\n                                </IsNull>\r\n                            </Where>";

	internal const string QueryLookupFieldFilter = "<Where>\r\n                                <Eq>\r\n                                    <FieldRef Name='{0}' LookupId='TRUE' />\r\n                                    <Value Type='Integer'>{1}</Value>\r\n                                </Eq>\r\n                            </Where>";

	internal const int PerUserSubscriptionQuota = 10;

	internal static readonly string SubscriberReadFilter = "<Where>\r\n                              <And>\r\n                                <Eq>\r\n                                  <FieldRef Name='Author' LookupId='TRUE' />\r\n                                  <Value Type='Integer'>{0}</Value>\r\n                                </Eq>\r\n                                <Eq>\r\n                                  <FieldRef Name='DeviceAppInstanceId' />\r\n                                  <Value Type='Text'>{1}</Value>\r\n                                </Eq>\r\n                              </And>\r\n                          </Where>";
}
