using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.MobileMessage;

internal class NativeMethods
{
	[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr InternetOpen(string lpszAgent, ulong dwAccessType, string lpszProxyName, string lpszProxyBypass, ulong dwFlags);

	[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool InternetSetOption(IntPtr hInternet, uint dwOption, IntPtr lpBuffer, uint dwBufferLength);

	[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr InternetConnect(IntPtr hInternet, string ServerName, ushort nServerPort, string Username, string Password, uint dwService, uint dwFlags, IntPtr dwContext);

	[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool InternetInitializeAutoProxyDll(uint dwReserved);

	[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool InternetCloseHandle(IntPtr hInt);

	[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern IntPtr HttpOpenRequest(IntPtr hConnect, string Verb, string ObjectName, string Version, string Referer, string[] AcceptTypes, uint dwFlags, IntPtr dwContext);

	[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool HttpSendRequest(IntPtr hRequest, string Headers, uint HeadersLength, byte[] Optional, uint OptionalLength);

	[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
	internal static extern bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, byte[] Buffer, ref uint BufferLength, ref uint dwIndex);
}
