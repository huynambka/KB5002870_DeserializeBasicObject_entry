using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal.WebControls;

internal static class IViewUtility
{
	internal static void LogException(Exception e, string methodName)
	{
		if (e != null)
		{
			ULSEvent.eventSpsIView_Runtime_Error.Send(methodName, e.GetType().FullName, e.ToString());
		}
	}

	internal static string Format(string format, params object[] args)
	{
		return string.Format(CultureInfo.InvariantCulture, format, args);
	}

	internal static string ConstructMessage(string message)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		string value = Format("<{0} {1}=\"{2}\">", HtmlConstants.Div, HtmlConstants.Align, HtmlConstants.Center);
		stringBuilder.Append(value);
		stringBuilder.Append(HtmlConstants.BRTag);
		stringBuilder.Append(HtmlConstants.BTagStart);
		stringBuilder.Append(message);
		stringBuilder.Append(HtmlConstants.BTagEnd);
		stringBuilder.Append(HtmlConstants.BRTag);
		string value2 = Format("</{0}>", HtmlConstants.Div);
		stringBuilder.Append(value2);
		return stringBuilder.ToString();
	}

	internal static string GetStringFromSecureString(SecureString secureStr)
	{
		IntPtr ptr = (IntPtr)0;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureStr);
			return Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
		}
	}

	internal static string GetMappedUrl(string url)
	{
		url = ServerApplication.GetCanonicalUrl(url);
		return ServerApplication.GetMappedUrl(url, (SPUrlZone)2);
	}
}
