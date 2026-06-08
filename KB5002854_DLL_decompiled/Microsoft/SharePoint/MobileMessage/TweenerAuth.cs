using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage;

internal class TweenerAuth : PassportAuth
{
	private PassportCache m_Cache;

	internal TweenerAuth()
	{
		m_Cache = null;
	}

	internal TweenerAuth(bool cacheToken)
	{
		if (cacheToken)
		{
			m_Cache = new PassportCache();
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
	internal override void GetServiceToken(string userId, string password, string serviceTarget, out string serviceToken, out string redirectedUrl)
	{
		IntPtr intPtr = IntPtr.Zero;
		IntPtr intPtr2 = IntPtr.Zero;
		IntPtr intPtr3 = IntPtr.Zero;
		serviceToken = string.Empty;
		redirectedUrl = string.Empty;
		try
		{
			intPtr = Winnet.InternetOpen("Oms Passport");
			Winnet.InternetSetOption(intPtr);
			uint dwData = uint.MaxValue;
			string Value = serviceTarget;
			string targetDNS = null;
			string targetScheme = null;
			string targetPath = null;
			ushort portNo = 80;
			string text = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>";
			string text2 = MakeRequestHeaders();
			for (int i = 0; i < 5; i++)
			{
				CrackUrl(Value, out targetScheme, out targetDNS, out targetPath, out portNo);
				intPtr2 = Winnet.InternetConnect(intPtr, targetDNS, portNo, userId, password);
				uint num = 2154300160u;
				if (targetScheme.Equals("https"))
				{
					num |= 0x800000;
				}
				string[] acceptTypes = new string[2] { "*/*", null };
				intPtr3 = Winnet.HttpOpenRequest(intPtr2, "POST", targetPath, acceptTypes, num, IntPtr.Zero);
				for (int j = 0; j < 2; j++)
				{
					if (Winnet.HttpSendRequest(intPtr3, text2, (uint)text2.Length, text, (uint)text.Length))
					{
						GetStatusCode(intPtr3, 19u, out dwData);
						if (dwData == 401 || dwData == 407 || dwData == 403)
						{
							Marshal.ThrowExceptionForHR(Winnet.HRESULT_FROM_WIN32(12015));
						}
						break;
					}
					uint lastWin32Error = (uint)Marshal.GetLastWin32Error();
					if (i > 0 || (lastWin32Error != 12015 && lastWin32Error != 12007))
					{
						lastWin32Error = (uint)Winnet.HRESULT_FROM_WIN32((int)lastWin32Error);
						Marshal.ThrowExceptionForHR((int)lastWin32Error);
						break;
					}
					Winnet.InitializeAutoProxyDll(0u);
				}
				if (dwData != 302)
				{
					break;
				}
				Value = null;
				uint dwIndex = 0u;
				GetHeaderInfo(intPtr3, 33u, out Value, ref dwIndex, null);
			}
			if (dwData == 200 && intPtr != IntPtr.Zero && intPtr2 != IntPtr.Zero && intPtr3 != IntPtr.Zero)
			{
				GetAuthentiationInfo(intPtr3, "Authentication-Info", out serviceToken);
			}
		}
		finally
		{
			Winnet.InternetCloseHandle(intPtr3);
			Winnet.InternetCloseHandle(intPtr2);
			Winnet.InternetCloseHandle(intPtr);
		}
	}

	internal bool GetServiceToken(bool fromCache, string userId, SecureString password, string serviceTarget, out string rawCookies, out string redirectedUrl)
	{
		AccountInfo accountInfo = new AccountInfo(serviceTarget, userId, password);
		if (fromCache && m_Cache != null && m_Cache.TryGet(accountInfo, out rawCookies, out redirectedUrl))
		{
			return true;
		}
		GetServiceToken(accountInfo.UserId, SPSecureString.ToString(accountInfo.Password), accountInfo.ServiceUrl, out rawCookies, out redirectedUrl);
		if (m_Cache != null)
		{
			m_Cache.Put(accountInfo, rawCookies, redirectedUrl);
		}
		return false;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
	private void GetAuthentiationInfo(IntPtr hRequest, string authenticationInfo, out string serviceToken)
	{
		serviceToken = null;
		string Value = null;
		uint num = 0u;
		string[] array = null;
		string text = null;
		uint dwIndex = 0u;
		GetHeaderInfo(hRequest, 65535u, out Value, ref dwIndex, authenticationInfo);
		string text2 = Value;
		string text3 = "tname=";
		int num2 = 0;
		int startIndex = 0;
		while (num2 != -1)
		{
			num2 = text2.IndexOf(text3, startIndex, StringComparison.OrdinalIgnoreCase);
			startIndex = num2 + text3.Length;
			num++;
		}
		num--;
		if (num == 0)
		{
			int errorCode = Winnet.HRESULT_FROM_WIN32(12150);
			Marshal.ThrowExceptionForHR(errorCode);
		}
		array = new string[num];
		int startIndex2 = 0;
		int num3 = int.MaxValue;
		for (int i = 0; i < num; i++)
		{
			startIndex2 = text2.IndexOf(text3, startIndex2, StringComparison.OrdinalIgnoreCase);
			if (startIndex2 == -1)
			{
				break;
			}
			startIndex2 += text3.Length;
			num3 = text2.IndexOf(',', startIndex2);
			text = ((num3 == -1) ? text2.Substring(startIndex2) : text2.Substring(startIndex2, num3 - startIndex2));
			startIndex2 = num3 + 1;
			text = text.Trim();
			string Value2 = null;
			GetCookies(hRequest, text, out Value2);
			array[num - i - 1] = string.Format(CultureInfo.InvariantCulture, "Cookie: {0}\r\n", new object[1] { Value2 });
		}
		serviceToken = string.Concat(array);
		serviceToken += serviceToken;
	}

	private void CrackUrl(string redirectedTarget, out string targetScheme, out string targetDNS, out string targetPath, out ushort portNo)
	{
		Uri uri = new Uri(redirectedTarget);
		targetScheme = uri.Scheme;
		targetDNS = uri.DnsSafeHost;
		targetPath = uri.PathAndQuery;
		portNo = (ushort)uri.Port;
	}

	private string MakeRequestHeaders()
	{
		return string.Format(CultureInfo.InvariantCulture, "Content-Type: text/xml; charset=utf-8\r\nSOAPAction: \"http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms\"\r\nContent-Length: {0}\r\n", new object[1] { "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>".Length });
	}

	private void GetStatusCode(IntPtr hInet, uint dwQuery, out uint dwData)
	{
		dwData = uint.MaxValue;
		uint BufferLength = 4u;
		uint dwIndex = 0u;
		Winnet.HttpQueryInfo(hInet, dwQuery | 0x20000000, ref dwData, ref BufferLength, ref dwIndex);
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
	private void GetHeaderInfo(IntPtr hInet, uint dwQuery, out string Value, ref uint dwIndex, string CustomName)
	{
		byte[] array = null;
		uint BufferLength = 0u;
		uint dwIndex2 = 0u;
		uint num = 0u;
		if (dwIndex != 0)
		{
			dwIndex2 = dwIndex;
		}
		if (!Winnet.HttpQueryInfo(hInet, dwQuery, ref CustomName, ref BufferLength, ref dwIndex2))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if ((long)lastWin32Error != 122)
			{
				lastWin32Error = Winnet.HRESULT_FROM_WIN32(lastWin32Error);
				Marshal.ThrowExceptionForHR(lastWin32Error);
			}
		}
		if (CustomName != null)
		{
			num = (uint)CustomName.Length;
			if (num * 2 > BufferLength)
			{
				BufferLength = num * 2;
			}
		}
		array = new byte[BufferLength - 2];
		if (CustomName != null)
		{
			Encoding.Unicode.GetBytes(CustomName, 0, CustomName.Length, array, 0);
			Winnet.HttpQueryInfo(hInet, 65535u, array, ref BufferLength, ref dwIndex2);
		}
		else
		{
			Winnet.HttpQueryInfo(hInet, dwQuery, array, ref BufferLength, ref dwIndex2);
		}
		char[] chars = Encoding.Unicode.GetChars(array);
		Value = new string(chars);
		dwIndex = dwIndex2;
	}

	private void GetCookies(IntPtr hInet, string tikName, out string Value)
	{
		Value = null;
		if (string.IsNullOrEmpty(tikName))
		{
			throw new ArgumentNullException("tikName");
		}
		uint dwIndex = 0u;
		string Value2;
		do
		{
			Value2 = null;
			GetHeaderInfo(hInet, 43u, out Value2, ref dwIndex, null);
		}
		while (!Value2.StartsWith(tikName, StringComparison.OrdinalIgnoreCase));
		Value = Value2;
	}
}
