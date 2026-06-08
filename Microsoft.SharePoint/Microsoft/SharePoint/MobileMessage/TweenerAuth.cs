using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200157A RID: 5498
	internal class TweenerAuth : PassportAuth
	{
		// Token: 0x0600E0CD RID: 57549 RVA: 0x0058B78A File Offset: 0x0058998A
		internal TweenerAuth()
		{
			this.m_Cache = null;
		}

		// Token: 0x0600E0CE RID: 57550 RVA: 0x0058B799 File Offset: 0x00589999
		internal TweenerAuth(bool cacheToken)
		{
			if (cacheToken)
			{
				this.m_Cache = new PassportCache();
			}
		}

		// Token: 0x0600E0CF RID: 57551 RVA: 0x0058B7B0 File Offset: 0x005899B0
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
				uint maxValue = uint.MaxValue;
				string text = serviceTarget;
				string text2 = null;
				string text3 = null;
				string text4 = null;
				ushort num = 80;
				string text5 = "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>";
				string text6 = this.MakeRequestHeaders();
				for (int i = 0; i < 5; i++)
				{
					this.CrackUrl(text, out text3, out text2, out text4, out num);
					intPtr2 = Winnet.InternetConnect(intPtr, text2, num, userId, password);
					uint num2 = 2154300160U;
					if (text3.Equals("https"))
					{
						num2 |= 8388608U;
					}
					string[] array = new string[2];
					array[0] = "*/*";
					string[] array2 = array;
					intPtr3 = Winnet.HttpOpenRequest(intPtr2, "POST", text4, array2, num2, IntPtr.Zero);
					int j = 0;
					while (j < 2)
					{
						bool flag = Winnet.HttpSendRequest(intPtr3, text6, (uint)text6.Length, text5, (uint)text5.Length);
						if (flag)
						{
							this.GetStatusCode(intPtr3, 19U, out maxValue);
							if (maxValue == 401U || maxValue == 407U || maxValue == 403U)
							{
								Marshal.ThrowExceptionForHR(Winnet.HRESULT_FROM_WIN32(12015));
								break;
							}
							break;
						}
						else
						{
							uint num3 = (uint)Marshal.GetLastWin32Error();
							if (i > 0 || (num3 != 12015U && num3 != 12007U))
							{
								num3 = (uint)Winnet.HRESULT_FROM_WIN32((int)num3);
								Marshal.ThrowExceptionForHR((int)num3);
								break;
							}
							Winnet.InitializeAutoProxyDll(0U);
							j++;
						}
					}
					if (maxValue != 302U)
					{
						break;
					}
					text = null;
					uint num4 = 0U;
					this.GetHeaderInfo(intPtr3, 33U, out text, ref num4, null);
				}
				if (maxValue == 200U && intPtr != IntPtr.Zero && intPtr2 != IntPtr.Zero && intPtr3 != IntPtr.Zero)
				{
					this.GetAuthentiationInfo(intPtr3, "Authentication-Info", out serviceToken);
				}
			}
			finally
			{
				Winnet.InternetCloseHandle(intPtr3);
				Winnet.InternetCloseHandle(intPtr2);
				Winnet.InternetCloseHandle(intPtr);
			}
		}

		// Token: 0x0600E0D0 RID: 57552 RVA: 0x0058B9BC File Offset: 0x00589BBC
		internal bool GetServiceToken(bool fromCache, string userId, SecureString password, string serviceTarget, out string rawCookies, out string redirectedUrl)
		{
			AccountInfo accountInfo = new AccountInfo(serviceTarget, userId, password);
			if (fromCache && this.m_Cache != null && this.m_Cache.TryGet(accountInfo, out rawCookies, out redirectedUrl))
			{
				return true;
			}
			this.GetServiceToken(accountInfo.UserId, SPSecureString.ToString(accountInfo.Password), accountInfo.ServiceUrl, out rawCookies, out redirectedUrl);
			if (this.m_Cache != null)
			{
				this.m_Cache.Put(accountInfo, rawCookies, redirectedUrl);
			}
			return false;
		}

		// Token: 0x0600E0D1 RID: 57553 RVA: 0x0058BA30 File Offset: 0x00589C30
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
		private void GetAuthentiationInfo(IntPtr hRequest, string authenticationInfo, out string serviceToken)
		{
			serviceToken = null;
			string text = null;
			uint num = 0U;
			uint num2 = 0U;
			this.GetHeaderInfo(hRequest, 65535U, out text, ref num2, authenticationInfo);
			string text2 = text;
			string text3 = "tname=";
			int num3 = 0;
			int num4 = 0;
			while (num3 != -1)
			{
				num3 = text2.IndexOf(text3, num4, StringComparison.OrdinalIgnoreCase);
				num4 = num3 + text3.Length;
				num += 1U;
			}
			num -= 1U;
			if (num == 0U)
			{
				int num5 = Winnet.HRESULT_FROM_WIN32(12150);
				Marshal.ThrowExceptionForHR(num5);
			}
			string[] array = new string[num];
			int num6 = 0;
			int num7 = 0;
			while ((long)num7 < (long)((ulong)num))
			{
				num6 = text2.IndexOf(text3, num6, StringComparison.OrdinalIgnoreCase);
				if (num6 == -1)
				{
					break;
				}
				num6 += text3.Length;
				int num8 = text2.IndexOf(',', num6);
				string text4 = ((num8 == -1) ? text2.Substring(num6) : text2.Substring(num6, num8 - num6));
				num6 = num8 + 1;
				text4 = text4.Trim();
				string text5 = null;
				this.GetCookies(hRequest, text4, out text5);
				checked
				{
					array[(int)((IntPtr)(unchecked((ulong)num - (ulong)((long)num7) - 1UL)))] = string.Format(CultureInfo.InvariantCulture, "Cookie: {0}\r\n", new object[] { text5 });
				}
				num7++;
			}
			serviceToken = string.Concat(array);
			serviceToken += serviceToken;
		}

		// Token: 0x0600E0D2 RID: 57554 RVA: 0x0058BB7C File Offset: 0x00589D7C
		private void CrackUrl(string redirectedTarget, out string targetScheme, out string targetDNS, out string targetPath, out ushort portNo)
		{
			Uri uri = new Uri(redirectedTarget);
			targetScheme = uri.Scheme;
			targetDNS = uri.DnsSafeHost;
			targetPath = uri.PathAndQuery;
			portNo = (ushort)uri.Port;
		}

		// Token: 0x0600E0D3 RID: 57555 RVA: 0x0058BBB4 File Offset: 0x00589DB4
		private string MakeRequestHeaders()
		{
			return string.Format(CultureInfo.InvariantCulture, "Content-Type: text/xml; charset=utf-8\r\nSOAPAction: \"http://schemas.microsoft.com/office/Outlook/2006/OMS/DeliverXms\"\r\nContent-Length: {0}\r\n", new object[] { "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap:Envelope xmlns:soap=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\"><soap:Body><DeliverXms xmlns=\"http://schemas.microsoft.com/office/Outlook/2006/OMS\"><xmsData/></DeliverXms></soap:Body></soap:Envelope>".Length });
		}

		// Token: 0x0600E0D4 RID: 57556 RVA: 0x0058BBEC File Offset: 0x00589DEC
		private void GetStatusCode(IntPtr hInet, uint dwQuery, out uint dwData)
		{
			dwData = uint.MaxValue;
			uint num = 4U;
			uint num2 = 0U;
			Winnet.HttpQueryInfo(hInet, dwQuery | 536870912U, ref dwData, ref num, ref num2);
		}

		// Token: 0x0600E0D5 RID: 57557 RVA: 0x0058BC14 File Offset: 0x00589E14
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = false)]
		private void GetHeaderInfo(IntPtr hInet, uint dwQuery, out string Value, ref uint dwIndex, string CustomName)
		{
			uint num = 0U;
			uint num2 = 0U;
			if (dwIndex != 0U)
			{
				num2 = dwIndex;
			}
			if (!Winnet.HttpQueryInfo(hInet, dwQuery, ref CustomName, ref num, ref num2))
			{
				int num3 = Marshal.GetLastWin32Error();
				if ((long)num3 != 122L)
				{
					num3 = Winnet.HRESULT_FROM_WIN32(num3);
					Marshal.ThrowExceptionForHR(num3);
				}
			}
			if (CustomName != null)
			{
				uint length = (uint)CustomName.Length;
				if (length * 2U > num)
				{
					num = length * 2U;
				}
			}
			byte[] array = new byte[num - 2U];
			if (CustomName != null)
			{
				Encoding.Unicode.GetBytes(CustomName, 0, CustomName.Length, array, 0);
				Winnet.HttpQueryInfo(hInet, 65535U, array, ref num, ref num2);
			}
			else
			{
				Winnet.HttpQueryInfo(hInet, dwQuery, array, ref num, ref num2);
			}
			char[] chars = Encoding.Unicode.GetChars(array);
			Value = new string(chars);
			dwIndex = num2;
		}

		// Token: 0x0600E0D6 RID: 57558 RVA: 0x0058BCDC File Offset: 0x00589EDC
		private void GetCookies(IntPtr hInet, string tikName, out string Value)
		{
			Value = null;
			if (string.IsNullOrEmpty(tikName))
			{
				throw new ArgumentNullException("tikName");
			}
			uint num = 0U;
			string text;
			do
			{
				text = null;
				this.GetHeaderInfo(hInet, 43U, out text, ref num, null);
			}
			while (!text.StartsWith(tikName, StringComparison.OrdinalIgnoreCase));
			Value = text;
		}

		// Token: 0x04008D69 RID: 36201
		private PassportCache m_Cache;
	}
}
