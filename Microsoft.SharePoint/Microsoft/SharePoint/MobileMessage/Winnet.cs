using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001574 RID: 5492
	internal class Winnet
	{
		// Token: 0x0600E0A1 RID: 57505 RVA: 0x0058B318 File Offset: 0x00589518
		public static int HRESULT_FROM_WIN32(int win32Error)
		{
			return (win32Error <= 0) ? win32Error : ((win32Error & 65535) | 458752 | int.MinValue);
		}

		// Token: 0x0600E0A2 RID: 57506 RVA: 0x0058B344 File Offset: 0x00589544
		public static IntPtr InternetOpen(string UserAgentName)
		{
			IntPtr intPtr = NativeMethods.InternetOpen(UserAgentName, 0UL, null, null, 0UL);
			if (intPtr == IntPtr.Zero)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return intPtr;
		}

		// Token: 0x0600E0A3 RID: 57507 RVA: 0x0058B380 File Offset: 0x00589580
		public static bool InternetSetOption(IntPtr hInet)
		{
			IntPtr zero = IntPtr.Zero;
			bool flag = NativeMethods.InternetSetOption(hInet, 90U, zero, 0U);
			if (!flag)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return flag;
		}

		// Token: 0x0600E0A4 RID: 57508 RVA: 0x0058B3B8 File Offset: 0x005895B8
		public static IntPtr InternetConnect(IntPtr hInternet, string ServerName, ushort nServerPort, string Username, string Password)
		{
			IntPtr intPtr = NativeMethods.InternetConnect(hInternet, ServerName, nServerPort, Username, Password, 3U, 0U, IntPtr.Zero);
			if (intPtr == IntPtr.Zero)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return intPtr;
		}

		// Token: 0x0600E0A5 RID: 57509 RVA: 0x0058B3F9 File Offset: 0x005895F9
		public static bool InitializeAutoProxyDll(uint dwReserved)
		{
			return NativeMethods.InternetInitializeAutoProxyDll(dwReserved);
		}

		// Token: 0x0600E0A6 RID: 57510 RVA: 0x0058B404 File Offset: 0x00589604
		public static void InternetCloseHandle(IntPtr hInt)
		{
			if (hInt != IntPtr.Zero)
			{
				if (!NativeMethods.InternetCloseHandle(hInt))
				{
					int num = Marshal.GetLastWin32Error();
					hInt = IntPtr.Zero;
					num = Winnet.HRESULT_FROM_WIN32(num);
					Marshal.ThrowExceptionForHR(num);
				}
				hInt = IntPtr.Zero;
			}
		}

		// Token: 0x0600E0A7 RID: 57511 RVA: 0x0058B448 File Offset: 0x00589648
		public static IntPtr HttpOpenRequest(IntPtr hConnect, string Verb, string ObjectName, string[] AcceptTypes, uint dwFlags, IntPtr dwContext)
		{
			IntPtr intPtr = NativeMethods.HttpOpenRequest(hConnect, Verb, ObjectName, null, null, AcceptTypes, dwFlags, dwContext);
			if (intPtr == IntPtr.Zero)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return intPtr;
		}

		// Token: 0x0600E0A8 RID: 57512 RVA: 0x0058B488 File Offset: 0x00589688
		public static bool HttpSendRequest(IntPtr hRequest, string Headers, uint HeadersLength, string Optional, uint OptionalLength)
		{
			Encoding ascii = Encoding.ASCII;
			byte[] bytes = ascii.GetBytes(Optional);
			bool flag = NativeMethods.HttpSendRequest(hRequest, Headers, HeadersLength, bytes, OptionalLength);
			if (!flag)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return flag;
		}

		// Token: 0x0600E0A9 RID: 57513 RVA: 0x0058B4C8 File Offset: 0x005896C8
		public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, ref uint Buffer, ref uint BufferLength, ref uint dwIndex)
		{
			byte[] array = new byte[4];
			bool flag = NativeMethods.HttpQueryInfo(hRequest, InfoLevel, array, ref BufferLength, ref dwIndex);
			if (!flag)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			Buffer = BitConverter.ToUInt32(array, 0);
			return flag;
		}

		// Token: 0x0600E0AA RID: 57514 RVA: 0x0058B508 File Offset: 0x00589708
		public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, ref string Buffer, ref uint BufferLength, ref uint dwIndex)
		{
			byte[] array = null;
			if (Buffer != null)
			{
				array = Encoding.Unicode.GetBytes(Buffer);
			}
			return NativeMethods.HttpQueryInfo(hRequest, InfoLevel, array, ref BufferLength, ref dwIndex);
		}

		// Token: 0x0600E0AB RID: 57515 RVA: 0x0058B534 File Offset: 0x00589734
		public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, byte[] Buffer, ref uint BufferLength, ref uint dwIndex)
		{
			bool flag = NativeMethods.HttpQueryInfo(hRequest, InfoLevel, Buffer, ref BufferLength, ref dwIndex);
			if (!flag)
			{
				int num = Marshal.GetLastWin32Error();
				num = Winnet.HRESULT_FROM_WIN32(num);
				Marshal.ThrowExceptionForHR(num);
			}
			return flag;
		}

		// Token: 0x04008D45 RID: 36165
		public const uint INTERNET_OPTION_ENABLE_PASSPORT_AUTH = 90U;

		// Token: 0x04008D46 RID: 36166
		public const uint INTERNET_SERVICE_HTTP = 3U;

		// Token: 0x04008D47 RID: 36167
		public const uint INTERNET_FLAG_RELOAD = 2147483648U;

		// Token: 0x04008D48 RID: 36168
		public const uint INTERNET_FLAG_PRAGMA_NOCACHE = 256U;

		// Token: 0x04008D49 RID: 36169
		public const uint INTERNET_FLAG_KEEP_CONNECTION = 4194304U;

		// Token: 0x04008D4A RID: 36170
		public const uint INTERNET_FLAG_NO_AUTO_REDIRECT = 2097152U;

		// Token: 0x04008D4B RID: 36171
		public const uint INTERNET_FLAG_NO_COOKIES = 524288U;

		// Token: 0x04008D4C RID: 36172
		public const uint INTERNET_FLAG_NO_UI = 512U;

		// Token: 0x04008D4D RID: 36173
		public const uint INTERNET_FLAG_SECURE = 8388608U;

		// Token: 0x04008D4E RID: 36174
		public const uint HTTP_QUERY_FLAG_NUMBER = 536870912U;

		// Token: 0x04008D4F RID: 36175
		public const uint HTTP_QUERY_STATUS_CODE = 19U;

		// Token: 0x04008D50 RID: 36176
		public const uint HTTP_STATUS_DENIED = 401U;

		// Token: 0x04008D51 RID: 36177
		public const uint HTTP_STATUS_PROXY_AUTH_REQ = 407U;

		// Token: 0x04008D52 RID: 36178
		public const uint HTTP_STATUS_FORBIDDEN = 403U;

		// Token: 0x04008D53 RID: 36179
		public const uint ERROR_INTERNET_LOGIN_FAILURE = 12015U;

		// Token: 0x04008D54 RID: 36180
		public const uint ERROR_INTERNET_NAME_NOT_RESOLVED = 12007U;

		// Token: 0x04008D55 RID: 36181
		public const uint HTTP_STATUS_REDIRECT = 302U;

		// Token: 0x04008D56 RID: 36182
		public const uint HTTP_STATUS_OK = 200U;

		// Token: 0x04008D57 RID: 36183
		public const uint HTTP_QUERY_CUSTOM = 65535U;

		// Token: 0x04008D58 RID: 36184
		public const uint HTTP_QUERY_LOCATION = 33U;

		// Token: 0x04008D59 RID: 36185
		public const uint ERROR_INSUFFICIENT_BUFFER = 122U;

		// Token: 0x04008D5A RID: 36186
		public const uint ERROOR_HTTP_READER_NOT_READER = 12150U;

		// Token: 0x04008D5B RID: 36187
		public const uint HTTP_QUERY_SET_COOKIE = 43U;
	}
}
