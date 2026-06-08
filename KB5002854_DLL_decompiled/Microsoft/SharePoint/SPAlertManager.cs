using System;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPAlertManager
{
	private static SPVolatileCache<string, IAlertNotifyHandler> s_handlers = new SPVolatileCache<string, IAlertNotifyHandler>("Alert Handlers");

	public static bool HandleNotification(Guid alertId, Guid siteId, Guid webId, Guid listId, int listItemId, int userId, int alertType, int alertFrequency, DateTime deliveryTime, int eventTypeBitmask, ref object eventData, string alertTemplateName, string siteUrl, string webUrl, string alertProperties, string handlerAssemblyName, string handlerClassName, string handlerProperties, string recipientEmail, string subject, string body, int lcid, ref object headers)
	{
		try
		{
			SPAlert sPAlert = new SPAlert(null, null, -1);
			sPAlert.ID = alertId;
			sPAlert.AlertTypeAndScopeBits = alertType;
			sPAlert.AlertFrequency = (SPAlertFrequency)alertFrequency;
			sPAlert.AlertTemplateName = alertTemplateName;
			sPAlert.UserId = userId;
			sPAlert.EventTypeBitmask = eventTypeBitmask;
			sPAlert.RawProperties = alertProperties;
			if (sPAlert.AlertFrequency != SPAlertFrequency.Immediate)
			{
				sPAlert.AlertTime = deliveryTime;
			}
			if (sPAlert.AlertType == SPAlertType.Item)
			{
				sPAlert.ItemID = listItemId;
			}
			if (sPAlert.AlertType == SPAlertType.Custom)
			{
				sPAlert.MatchId = listId;
			}
			else if (sPAlert.AlertType == SPAlertType.List || sPAlert.AlertType == SPAlertType.Item)
			{
				sPAlert.ListID = listId;
			}
			SPAlertHandlerParams ahp = default(SPAlertHandlerParams);
			ahp.a = sPAlert;
			ahp.siteId = siteId;
			ahp.webId = webId;
			ahp.siteUrl = siteUrl;
			ahp.webUrl = webUrl;
			ahp.eventData = EventDataArrayFromSafeArray(eventData);
			ahp.handlerProperties = handlerProperties;
			ahp.body = body;
			ahp.lcid = lcid;
			ahp.headers = SPUtility.StringDictionaryFromArray((object[,])headers);
			ahp.headers["from"] = ahp.headers["reply-to"];
			ahp.headers["To"] = recipientEmail;
			ahp.headers["Subject"] = subject;
			string key = handlerAssemblyName + "." + handlerClassName;
			if (!s_handlers.TryGetValue(key, out var retval))
			{
				Assembly assembly = SPAssemblyLoader.Load(handlerAssemblyName);
				Type type = assembly.GetType(handlerClassName, throwOnError: true, ignoreCase: false);
				object obj = Activator.CreateInstance(type);
				retval = (IAlertNotifyHandler)obj;
				s_handlers[key] = retval;
			}
			return retval.OnNotification(ahp);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(913586284u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "FileNotFoundException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex.Message);
		}
		catch (ArgumentException ex2)
		{
			ULS.SendTraceTag(1664509301u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "ArugmentException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex2.Message);
		}
		catch (FileLoadException ex3)
		{
			ULS.SendTraceTag(1664509302u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "FileLoadException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex3.Message);
		}
		catch (BadImageFormatException ex4)
		{
			ULS.SendTraceTag(1664509303u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "BadImageFormatException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex4.Message);
		}
		catch (InvalidCastException ex5)
		{
			ULS.SendTraceTag(1664509304u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "InvalidCastException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex5.Message);
		}
		catch (NullReferenceException ex6)
		{
			ULS.SendTraceTag(1664509305u, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "NullReferenceException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", alertId.ToString(), handlerAssemblyName, handlerClassName, ex6.Message);
		}
		return false;
	}

	private static SPAlertEventData[] EventDataArrayFromSafeArray(object o)
	{
		SPAlertEventData[] array = null;
		if (o != null && o.GetType().IsArray && 2 == ((Array)o).Rank)
		{
			object[,] array2 = (object[,])o;
			int upperBound = array2.GetUpperBound(1);
			array = new SPAlertEventData[upperBound + 1];
			for (int i = 0; i <= upperBound; i++)
			{
				array[i].eventXml = (string)array2[0, i];
				array[i].eventType = (int)array2[1, i];
				array[i].eventTime = (DateTime)array2[2, i];
				array[i].itemId = (int)array2[3, i];
				array[i].itemFullUrl = (string)array2[4, i];
				array[i].modifiedBy = (string)array2[5, i];
			}
		}
		return array;
	}
}
