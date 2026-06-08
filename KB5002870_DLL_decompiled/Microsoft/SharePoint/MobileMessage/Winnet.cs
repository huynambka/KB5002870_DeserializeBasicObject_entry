using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.MobileMessage;

internal class Winnet
{
	public const uint INTERNET_OPTION_ENABLE_PASSPORT_AUTH = 90u;

	public const uint INTERNET_SERVICE_HTTP = 3u;

	public const uint INTERNET_FLAG_RELOAD = 2147483648u;

	public const uint INTERNET_FLAG_PRAGMA_NOCACHE = 256u;

	public const uint INTERNET_FLAG_KEEP_CONNECTION = 4194304u;

	public const uint INTERNET_FLAG_NO_AUTO_REDIRECT = 2097152u;

	public const uint INTERNET_FLAG_NO_COOKIES = 524288u;

	public const uint INTERNET_FLAG_NO_UI = 512u;

	public const uint INTERNET_FLAG_SECURE = 8388608u;

	public const uint HTTP_QUERY_FLAG_NUMBER = 536870912u;

	public const uint HTTP_QUERY_STATUS_CODE = 19u;

	public const uint HTTP_STATUS_DENIED = 401u;

	public const uint HTTP_STATUS_PROXY_AUTH_REQ = 407u;

	public const uint HTTP_STATUS_FORBIDDEN = 403u;

	public const uint ERROR_INTERNET_LOGIN_FAILURE = 12015u;

	public const uint ERROR_INTERNET_NAME_NOT_RESOLVED = 12007u;

	public const uint HTTP_STATUS_REDIRECT = 302u;

	public const uint HTTP_STATUS_OK = 200u;

	public const uint HTTP_QUERY_CUSTOM = 65535u;

	public const uint HTTP_QUERY_LOCATION = 33u;

	public const uint ERROR_INSUFFICIENT_BUFFER = 122u;

	public const uint ERROOR_HTTP_READER_NOT_READER = 12150u;

	public const uint HTTP_QUERY_SET_COOKIE = 43u;

	public static int HRESULT_FROM_WIN32(int win32Error)
	{
		return (win32Error <= 0) ? win32Error : ((win32Error & 0xFFFF) | 0x70000 | int.MinValue);
	}

	public static IntPtr InternetOpen(string UserAgentName)
	{
		IntPtr intPtr = NativeMethods.InternetOpen(UserAgentName, 0uL, null, null, 0uL);
		if (intPtr == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return intPtr;
	}

	public static bool InternetSetOption(IntPtr hInet)
	{
		IntPtr zero = IntPtr.Zero;
		bool flag = NativeMethods.InternetSetOption(hInet, 90u, zero, 0u);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return flag;
	}

	public static IntPtr InternetConnect(IntPtr hInternet, string ServerName, ushort nServerPort, string Username, string Password)
	{
		IntPtr intPtr = NativeMethods.InternetConnect(hInternet, ServerName, nServerPort, Username, Password, 3u, 0u, IntPtr.Zero);
		if (intPtr == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return intPtr;
	}

	public static bool InitializeAutoProxyDll(uint dwReserved)
	{
		return NativeMethods.InternetInitializeAutoProxyDll(dwReserved);
	}

	public static void InternetCloseHandle(IntPtr hInt)
	{
		if (hInt != IntPtr.Zero)
		{
			if (!NativeMethods.InternetCloseHandle(hInt))
			{
				int lastWin32Error = Marshal.GetLastWin32Error();
				hInt = IntPtr.Zero;
				lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
				Marshal.ThrowExceptionForHR(lastWin32Error);
			}
			hInt = IntPtr.Zero;
		}
	}

	public static IntPtr HttpOpenRequest(IntPtr hConnect, string Verb, string ObjectName, string[] AcceptTypes, uint dwFlags, IntPtr dwContext)
	{
		IntPtr intPtr = NativeMethods.HttpOpenRequest(hConnect, Verb, ObjectName, null, null, AcceptTypes, dwFlags, dwContext);
		if (intPtr == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return intPtr;
	}

	public static bool HttpSendRequest(IntPtr hRequest, string Headers, uint HeadersLength, string Optional, uint OptionalLength)
	{
		bool flag = false;
		Encoding aSCII = Encoding.ASCII;
		byte[] bytes = aSCII.GetBytes(Optional);
		flag = NativeMethods.HttpSendRequest(hRequest, Headers, HeadersLength, bytes, OptionalLength);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return flag;
	}

	public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, ref uint Buffer, ref uint BufferLength, ref uint dwIndex)
	{
		byte[] array = new byte[4];
		bool flag = NativeMethods.HttpQueryInfo(hRequest, InfoLevel, array, ref BufferLength, ref dwIndex);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		Buffer = BitConverter.ToUInt32(array, 0);
		return flag;
	}

	public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, ref string Buffer, ref uint BufferLength, ref uint dwIndex)
	{
		byte[] buffer = null;
		if (Buffer != null)
		{
			buffer = Encoding.Unicode.GetBytes(Buffer);
		}
		return NativeMethods.HttpQueryInfo(hRequest, InfoLevel, buffer, ref BufferLength, ref dwIndex);
	}

	public static bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, byte[] Buffer, ref uint BufferLength, ref uint dwIndex)
	{
		bool flag = NativeMethods.HttpQueryInfo(hRequest, InfoLevel, Buffer, ref BufferLength, ref dwIndex);
		if (!flag)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			lastWin32Error = HRESULT_FROM_WIN32(lastWin32Error);
			Marshal.ThrowExceptionForHR(lastWin32Error);
		}
		return flag;
	}
}
