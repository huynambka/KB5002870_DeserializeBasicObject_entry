using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Net.Mime;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Email;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class EmailDeliverySystem
{
	internal static void SendEmail(IPlatformContext context, string[] toLine, string subject, string htmlBody, Notifications.NotificationCategory notificationCategory)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		if (toLine == null || toLine.Length == 0 || string.IsNullOrEmpty(toLine[0]))
		{
			context.SendTraceTag(7413772u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Unexpected, "No recipient in the to Line.");
			return;
		}
		try
		{
			string outboundMailReplyToAddress = context.Site.WebApplication.OutboundMailReplyToAddress;
			context.SendTraceTag(17068065u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "ReplyTo address is set to : {0}.", outboundMailReplyToAddress);
			StringDictionary stringDictionary = new StringDictionary();
			stringDictionary.Add("X-Auto-Response-Suppress", "All");
			if (notificationCategory != Notifications.NotificationCategory.Unknown)
			{
				stringDictionary.Add("X-ProjectNotification", notificationCategory.ToString());
			}
			List<AttachedEmailResourceDefinition> list = new List<AttachedEmailResourceDefinition>();
			List<EmbeddedEmailResourceDefinition> list2 = new List<EmbeddedEmailResourceDefinition>();
			string text = "ProjectEmailLogo.png";
			string text2 = "cid:" + text;
			string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath("template\\layouts\\inc\\pwa\\images\\", SPUtility.ContextCompatibilityLevel);
			string path = Path.Combine(versionedGenericSetupPath, text);
			bool flag;
			using (Stream stream = File.OpenRead(path))
			{
				ContentType contentType = new ContentType("image/png; name=" + text);
				EmbeddedEmailResourceDefinition item = new EmbeddedEmailResourceDefinition(stream, text2, contentType, TransferEncoding.Base64);
				list2.Add(item);
				context.SendTraceTag(17068066u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Successfully added attachments and Images to the Html formatted email.");
				context.SendTraceTag(17068067u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Medium, "Sending out Email To User:{0}.", PIIUtility.FormatForPIIScrub(toLine));
				flag = SPUtility.SendEmail(context.Site.RootWeb, outboundMailReplyToAddress, toLine, (string[])null, (string[])null, subject, stringDictionary, htmlBody, (IEnumerable<AttachedEmailResourceDefinition>)list, (IEnumerable<EmbeddedEmailResourceDefinition>)list2);
			}
			if (!flag)
			{
				context.SendTraceTag(7413773u, ULSCat.msoulscat_PS_ProjectNotifications, ULSTraceLevel.Unexpected, "SPUtility.SendEmail failed.  EmailSubject:'{0}'", subject);
			}
		}
		catch (Exception inner)
		{
			throw new NotificationException("Fail to deliver the email using SPUtility.SendEmail.", PSErrorID.NotificationEMailDeliveryFailed, inner);
		}
	}
}
