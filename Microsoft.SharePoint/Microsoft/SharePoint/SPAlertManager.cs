using System;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016A4 RID: 5796
	internal class SPAlertManager
	{
		// Token: 0x0600EB88 RID: 60296 RVA: 0x005C3ADC File Offset: 0x005C1CDC
		public static bool HandleNotification(Guid alertId, Guid siteId, Guid webId, Guid listId, int listItemId, int userId, int alertType, int alertFrequency, DateTime deliveryTime, int eventTypeBitmask, ref object eventData, string alertTemplateName, string siteUrl, string webUrl, string alertProperties, string handlerAssemblyName, string handlerClassName, string handlerProperties, string recipientEmail, string subject, string body, int lcid, ref object headers)
		{
			try
			{
				SPAlert spalert = new SPAlert(null, null, -1);
				spalert.ID = alertId;
				spalert.AlertTypeAndScopeBits = alertType;
				spalert.AlertFrequency = (SPAlertFrequency)alertFrequency;
				spalert.AlertTemplateName = alertTemplateName;
				spalert.UserId = userId;
				spalert.EventTypeBitmask = eventTypeBitmask;
				spalert.RawProperties = alertProperties;
				if (spalert.AlertFrequency != SPAlertFrequency.Immediate)
				{
					spalert.AlertTime = deliveryTime;
				}
				if (spalert.AlertType == SPAlertType.Item)
				{
					spalert.ItemID = listItemId;
				}
				if (spalert.AlertType == SPAlertType.Custom)
				{
					spalert.MatchId = listId;
				}
				else if (spalert.AlertType == SPAlertType.List || spalert.AlertType == SPAlertType.Item)
				{
					spalert.ListID = listId;
				}
				SPAlertHandlerParams spalertHandlerParams = default(SPAlertHandlerParams);
				spalertHandlerParams.a = spalert;
				spalertHandlerParams.siteId = siteId;
				spalertHandlerParams.webId = webId;
				spalertHandlerParams.siteUrl = siteUrl;
				spalertHandlerParams.webUrl = webUrl;
				spalertHandlerParams.eventData = SPAlertManager.EventDataArrayFromSafeArray(eventData);
				spalertHandlerParams.handlerProperties = handlerProperties;
				spalertHandlerParams.body = body;
				spalertHandlerParams.lcid = lcid;
				spalertHandlerParams.headers = SPUtility.StringDictionaryFromArray((object[,])headers);
				spalertHandlerParams.headers["from"] = spalertHandlerParams.headers["reply-to"];
				spalertHandlerParams.headers["To"] = recipientEmail;
				spalertHandlerParams.headers["Subject"] = subject;
				string text = handlerAssemblyName + "." + handlerClassName;
				IAlertNotifyHandler alertNotifyHandler;
				if (!SPAlertManager.s_handlers.TryGetValue(text, out alertNotifyHandler))
				{
					Assembly assembly = SPAssemblyLoader.Load(handlerAssemblyName);
					Type type = assembly.GetType(handlerClassName, true, false);
					object obj = Activator.CreateInstance(type);
					alertNotifyHandler = (IAlertNotifyHandler)obj;
					SPAlertManager.s_handlers[text] = alertNotifyHandler;
				}
				return alertNotifyHandler.OnNotification(spalertHandlerParams);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(913586284U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "FileNotFoundException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex.Message
				});
			}
			catch (ArgumentException ex2)
			{
				ULS.SendTraceTag(1664509301U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "ArugmentException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex2.Message
				});
			}
			catch (FileLoadException ex3)
			{
				ULS.SendTraceTag(1664509302U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "FileLoadException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex3.Message
				});
			}
			catch (BadImageFormatException ex4)
			{
				ULS.SendTraceTag(1664509303U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "BadImageFormatException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex4.Message
				});
			}
			catch (InvalidCastException ex5)
			{
				ULS.SendTraceTag(1664509304U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "InvalidCastException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex5.Message
				});
			}
			catch (NullReferenceException ex6)
			{
				ULS.SendTraceTag(1664509305U, ULSCat.msoulscat_WSS_Alerts, ULSTraceLevel.Unexpected, "NullReferenceException while calling alert handler for subscription {0}. Alert handler assembly: {1}. Alert handler class: {2}. Exception message: {3}", new object[]
				{
					alertId.ToString(),
					handlerAssemblyName,
					handlerClassName,
					ex6.Message
				});
			}
			return false;
		}

		// Token: 0x0600EB89 RID: 60297 RVA: 0x005C3EF8 File Offset: 0x005C20F8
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

		// Token: 0x04009412 RID: 37906
		private static SPVolatileCache<string, IAlertNotifyHandler> s_handlers = new SPVolatileCache<string, IAlertNotifyHandler>("Alert Handlers");
	}
}
