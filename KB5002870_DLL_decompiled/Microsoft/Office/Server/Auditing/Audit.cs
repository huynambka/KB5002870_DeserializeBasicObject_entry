using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Auditing;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class Audit
{
	private static int MaxUserName = 40;

	private static int MaxUserMachine = 128;

	private static int MaxUserIp = 20;

	private static int MaxUrl = 4000;

	private Audit()
	{
	}

	internal static void LogEvent(SqlSession sqlSession, Source source, uint resourceId, uint subResourceId, Operation operation, Result result)
	{
		LogEventCore(sqlSession, source, UInt32ToGuid(resourceId), UInt32ToGuid(subResourceId), operation, result);
	}

	internal static void LogEvent(SqlSession sqlSession, Source source, uint resourceId, Operation operation, Result result)
	{
		LogEventCore(sqlSession, source, UInt32ToGuid(resourceId), null, operation, result);
	}

	private static void LogEventCore(SqlSession sqlSession, Source source, Guid? resourceId, Guid? subResourceId, Operation operation, Result result)
	{
		try
		{
			string userMachine = null;
			string userIp = null;
			string userName = null;
			string requestUrl = null;
			GetContextInfo(out userName, out userMachine, out userIp, out requestUrl);
			userName = ((userName != null) ? TrimString(userName, MaxUserName) : string.Empty);
			userMachine = ((userMachine != null) ? TrimString(userMachine, MaxUserMachine) : string.Empty);
			userIp = ((userIp != null) ? TrimString(userIp, MaxUserIp) : string.Empty);
			requestUrl = ((requestUrl != null) ? TrimString(requestUrl, MaxUrl) : string.Empty);
			ULS.SendTraceTag(963458169u, ULSCat.msoulscat_audit_cs, ULSTraceLevel.Medium, "Audit Log Event: Source='{0}', ResourceId='{1}', SubResourceId='{2}', UserName='{3}', UserMachineName='{4}', UserIp='{5}', Operation='{6}', Result='{7}', RequestUrl='{8}'", source, resourceId.HasValue ? resourceId.Value.ToString() : string.Empty, subResourceId.HasValue ? subResourceId.Value.ToString() : string.Empty, userName, userMachine, userIp, operation, result, requestUrl);
		}
		catch (Exception ex)
		{
			string text = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString("Audit_ErrorFormat"), new object[3]
			{
				source.ToString(),
				operation.ToString(),
				result.ToString()
			});
			ULS.SendTraceTag(896757090u, ULSCat.msoulscat_audit_cs, ULSTraceLevel.High, text + " " + ex.Message);
			throw new AuditException(text, ex);
		}
	}

	private static void GetContextInfo(out string userName, out string userMachine, out string userIp, out string requestUrl)
	{
		userName = null;
		userMachine = null;
		userIp = null;
		requestUrl = null;
		HttpContext current = HttpContext.Current;
		NameValueCollection nameValueCollection = null;
		if (current != null)
		{
			nameValueCollection = current.Request.ServerVariables;
		}
		if (nameValueCollection != null)
		{
			userMachine = nameValueCollection["REMOTE_HOST"];
			userIp = nameValueCollection["REMOTE_ADDR"];
		}
		if (current != null)
		{
			SPContext current2 = SPContext.Current;
			if (current2 != null)
			{
				SPWeb web = current2.Web;
				if (web != null)
				{
					SPUser currentUser = web.CurrentUser;
					if (currentUser != null)
					{
						userName = ((SPPrincipal)currentUser).Name;
					}
				}
			}
			requestUrl = CommonUtility.CurrentUri.AbsoluteUri;
		}
		if (userName == null)
		{
			userName = WindowsIdentity.GetCurrent().Name;
		}
	}

	private static Guid? UInt32ToGuid(uint? i)
	{
		Guid? result = null;
		if (i.HasValue)
		{
			byte[] d = checked(new byte[8]
			{
				0,
				0,
				0,
				0,
				(byte)((i >> 24) & 0xFF).Value,
				(byte)((i >> 16) & 0xFF).Value,
				(byte)((i >> 8) & 0xFF).Value,
				(byte)(i & 0xFF).Value
			});
			result = new Guid(0, 0, 0, d);
		}
		return result;
	}

	private static string TrimString(string s, int length)
	{
		string text = s;
		if (text != null)
		{
			text = text.Substring(0, Math.Min(length, text.Length));
		}
		return text;
	}
}
