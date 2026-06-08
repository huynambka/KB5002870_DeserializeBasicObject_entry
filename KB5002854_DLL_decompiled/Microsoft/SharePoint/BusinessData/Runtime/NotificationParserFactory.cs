using System;
using System.Collections.Specialized;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.SystemSpecific.OData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Runtime;

internal static class NotificationParserFactory
{
	internal static NotificationParser GetNotificationParser(IEntity entity, ILobSystemInstance lobSystemInstance, NameValueCollection headers, byte[] message)
	{
		if (entity == null)
		{
			ULS.SendTraceTag(2410019u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "NotificationParserFactory.GetNotificationParser - entity is null.");
			throw new ArgumentNullException("entity");
		}
		if (lobSystemInstance == null)
		{
			ULS.SendTraceTag(2410048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "NotificationParserFactory.GetNotificationParser - lobSystemInstance is null.");
			throw new ArgumentNullException("lobSystemInstance");
		}
		INamedPropertyDictionary properties = ((IMetadataObject)lobSystemInstance).GetProperties();
		object obj = null;
		NotificationParser val = null;
		if (((IReadOnlyDictionary<string, object>)(object)properties).TryGetValue("NotificationParserType", ref obj))
		{
			string value = (string)obj;
			NotificationParserType notificationParserType = (NotificationParserType)Enum.Parse(typeof(NotificationParserType), value);
			if (notificationParserType == NotificationParserType.Custom)
			{
				string notificationParserName = (string)((IReadOnlyDictionary<string, object>)(object)properties)["CustomNotificationParser"];
				val = GetNotificationParserByTypeName(notificationParserName);
			}
			else
			{
				val = GetBuiltInNotificationParser(notificationParserType);
			}
		}
		if (val == null)
		{
			val = (NotificationParser)(object)new IdentityNotificationParser();
		}
		ULS.SendTraceTag(1381217u, ULSCat.msoulscat_WSS_DevEvents, ULSTraceLevel.Verbose, "Using NotificationParser=" + ((object)val).GetType().FullName);
		val.Initialize(headers, message, entity, lobSystemInstance);
		return val;
	}

	private static NotificationParser GetBuiltInNotificationParser(NotificationParserType parserType)
	{
		NotificationParser result = null;
		switch (parserType)
		{
		case NotificationParserType.IdentityNotificationParser:
			result = (NotificationParser)(object)new IdentityNotificationParser();
			break;
		case NotificationParserType.ODataEntryContentNotificationParser:
			result = (NotificationParser)(object)new ODataEntryContentNotificationParser();
			break;
		}
		return result;
	}

	private static NotificationParser GetNotificationParserByTypeName(string notificationParserName)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		Type type = Type.GetType(notificationParserName, throwOnError: true);
		return (NotificationParser)Activator.CreateInstance(type);
	}
}
