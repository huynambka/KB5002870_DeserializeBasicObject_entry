using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200385C RID: 14428
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class BusinessNotificationCallbackType
	{
		// Token: 0x1700A851 RID: 43089
		// (get) Token: 0x0602147E RID: 136318 RVA: 0x00B8AFE0 File Offset: 0x00B891E0
		// (set) Token: 0x0602147F RID: 136319 RVA: 0x00B8AFE8 File Offset: 0x00B891E8
		internal string Name { get; private set; }

		// Token: 0x1700A852 RID: 43090
		// (get) Token: 0x06021480 RID: 136320 RVA: 0x00B8AFF1 File Offset: 0x00B891F1
		// (set) Token: 0x06021481 RID: 136321 RVA: 0x00B8AFF9 File Offset: 0x00B891F9
		internal string NotificationProcessor { get; private set; }

		// Token: 0x1700A853 RID: 43091
		// (get) Token: 0x06021482 RID: 136322 RVA: 0x00B8B002 File Offset: 0x00B89202
		// (set) Token: 0x06021483 RID: 136323 RVA: 0x00B8B00A File Offset: 0x00B8920A
		internal SubscriptionStoreLocation UrlType { get; private set; }

		// Token: 0x06021484 RID: 136324 RVA: 0x00B8B014 File Offset: 0x00B89214
		internal static BusinessNotificationCallbackType Deserialize(XmlElement callbackTypeElement)
		{
			BusinessNotificationCallbackType businessNotificationCallbackType = new BusinessNotificationCallbackType
			{
				Name = callbackTypeElement.GetAttribute(BusinessSubscriptionContants.Name)
			};
			if (string.IsNullOrEmpty(businessNotificationCallbackType.Name))
			{
				throw new XmlSchemaValidationException(string.Format(CultureInfo.InvariantCulture, "'{0}' attribute is not set correctly", new object[] { BusinessSubscriptionContants.Name }));
			}
			foreach (object obj in callbackTypeElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name.Equals(BusinessSubscriptionContants.NotificationProcessor))
				{
					businessNotificationCallbackType.NotificationProcessor = xmlNode.InnerText;
				}
				else if (xmlNode.Name.Equals(BusinessSubscriptionContants.SubscriptionStore))
				{
					businessNotificationCallbackType.UrlType = (SubscriptionStoreLocation)Enum.Parse(typeof(SubscriptionStoreLocation), xmlNode.InnerText);
				}
			}
			if (string.IsNullOrEmpty(businessNotificationCallbackType.NotificationProcessor))
			{
				throw new XmlSchemaValidationException(string.Format(CultureInfo.InvariantCulture, "'{0}' attribute is not set correctly", new object[] { BusinessSubscriptionContants.NotificationProcessor }));
			}
			return businessNotificationCallbackType;
		}
	}
}
