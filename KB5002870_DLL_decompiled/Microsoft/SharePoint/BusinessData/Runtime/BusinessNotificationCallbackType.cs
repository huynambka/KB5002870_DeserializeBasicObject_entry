using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class BusinessNotificationCallbackType
{
	internal string Name { get; private set; }

	internal string NotificationProcessor { get; private set; }

	internal SubscriptionStoreLocation UrlType { get; private set; }

	internal static BusinessNotificationCallbackType Deserialize(XmlElement callbackTypeElement)
	{
		BusinessNotificationCallbackType businessNotificationCallbackType = new BusinessNotificationCallbackType();
		businessNotificationCallbackType.Name = callbackTypeElement.GetAttribute(BusinessSubscriptionContants.Name);
		BusinessNotificationCallbackType businessNotificationCallbackType2 = businessNotificationCallbackType;
		if (string.IsNullOrEmpty(businessNotificationCallbackType2.Name))
		{
			throw new XmlSchemaValidationException(string.Format(CultureInfo.InvariantCulture, "'{0}' attribute is not set correctly", new object[1] { BusinessSubscriptionContants.Name }));
		}
		foreach (XmlNode childNode in callbackTypeElement.ChildNodes)
		{
			if (childNode.Name.Equals(BusinessSubscriptionContants.NotificationProcessor))
			{
				businessNotificationCallbackType2.NotificationProcessor = childNode.InnerText;
			}
			else if (childNode.Name.Equals(BusinessSubscriptionContants.SubscriptionStore))
			{
				businessNotificationCallbackType2.UrlType = (SubscriptionStoreLocation)Enum.Parse(typeof(SubscriptionStoreLocation), childNode.InnerText);
			}
		}
		if (string.IsNullOrEmpty(businessNotificationCallbackType2.NotificationProcessor))
		{
			throw new XmlSchemaValidationException(string.Format(CultureInfo.InvariantCulture, "'{0}' attribute is not set correctly", new object[1] { BusinessSubscriptionContants.NotificationProcessor }));
		}
		return businessNotificationCallbackType2;
	}
}
