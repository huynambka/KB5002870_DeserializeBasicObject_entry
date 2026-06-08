using System;
using System.Collections.Specialized;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x0200385E RID: 14430
	internal static class NotificationParserFactory
	{
		// Token: 0x06021486 RID: 136326 RVA: 0x00B8B148 File Offset: 0x00B89348
		internal static NotificationParser GetNotificationParser(IEntity entity, ILobSystemInstance lobSystemInstance, NameValueCollection headers, byte[] message)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(2410019U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "NotificationParserFactory.GetNotificationParser - entity is null.");
				throw new ArgumentNullException("entity");
			}
			if (lobSystemInstance == null)
			{
				ULS.SendTraceTag(2410048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "NotificationParserFactory.GetNotificationParser - lobSystemInstance is null.");
				throw new ArgumentNullException("lobSystemInstance");
			}
			INamedPropertyDictionary properties = lobSystemInstance.GetProperties();
			object obj = null;
			NotificationParser notificationParser = null;
			if (properties.TryGetValue("NotificationParserType", out obj))
			{
				string text = (string)obj;
				NotificationParserType notificationParserType = (NotificationParserType)Enum.Parse(typeof(NotificationParserType), text);
				if (notificationParserType == NotificationParserType.Custom)
				{
					string text2 = (string)properties["CustomNotificationParser"];
					notificationParser = NotificationParserFactory.GetNotificationParserByTypeName(text2);
				}
				else
				{
					notificationParser = NotificationParserFactory.GetBuiltInNotificationParser(notificationParserType);
				}
			}
			if (notificationParser == null)
			{
				notificationParser = new IdentityNotificationParser();
			}
			ULS.SendTraceTag(1381217U, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Using NotificationParser=" + notificationParser.GetType().FullName);
			notificationParser.Initialize(headers, message, entity, lobSystemInstance);
			return notificationParser;
		}

		// Token: 0x06021487 RID: 136327 RVA: 0x00B8B238 File Offset: 0x00B89438
		private static NotificationParser GetBuiltInNotificationParser(NotificationParserType parserType)
		{
			NotificationParser notificationParser = null;
			switch (parserType)
			{
			case NotificationParserType.IdentityNotificationParser:
				notificationParser = new IdentityNotificationParser();
				break;
			case NotificationParserType.ODataEntryContentNotificationParser:
				notificationParser = new ODataEntryContentNotificationParser();
				break;
			}
			return notificationParser;
		}

		// Token: 0x06021488 RID: 136328 RVA: 0x00B8B268 File Offset: 0x00B89468
		private static NotificationParser GetNotificationParserByTypeName(string notificationParserName)
		{
			Type type = Type.GetType(notificationParserName, true);
			return (NotificationParser)Activator.CreateInstance(type);
		}
	}
}
