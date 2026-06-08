using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class PushNotificationSubscriberPropertyNames
{
	public const string CustomArgs = "CustomArgs";

	public const string DeviceAppInstanceId = "DeviceAppInstanceId";

	public const string LastModifiedTimeStamp = "LastModifiedTimeStamp";

	public const string RegistrationTimeStamp = "RegistrationTimeStamp";

	public const string ServiceToken = "ServiceToken";

	public const string SubscriberType = "SubscriberType";
}
