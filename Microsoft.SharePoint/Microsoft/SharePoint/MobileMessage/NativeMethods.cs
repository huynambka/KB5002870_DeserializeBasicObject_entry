using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001575 RID: 5493
	internal class NativeMethods
	{
		// Token: 0x0600E0AD RID: 57517
		[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr InternetOpen(string lpszAgent, ulong dwAccessType, string lpszProxyName, string lpszProxyBypass, ulong dwFlags);

		// Token: 0x0600E0AE RID: 57518
		[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool InternetSetOption(IntPtr hInternet, uint dwOption, IntPtr lpBuffer, uint dwBufferLength);

		// Token: 0x0600E0AF RID: 57519
		[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr InternetConnect(IntPtr hInternet, string ServerName, ushort nServerPort, string Username, string Password, uint dwService, uint dwFlags, IntPtr dwContext);

		// Token: 0x0600E0B0 RID: 57520
		[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool InternetInitializeAutoProxyDll(uint dwReserved);

		// Token: 0x0600E0B1 RID: 57521
		[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool InternetCloseHandle(IntPtr hInt);

		// Token: 0x0600E0B2 RID: 57522
		[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr HttpOpenRequest(IntPtr hConnect, string Verb, string ObjectName, string Version, string Referer, string[] AcceptTypes, uint dwFlags, IntPtr dwContext);

		// Token: 0x0600E0B3 RID: 57523
		[DllImport("Wininet.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool HttpSendRequest(IntPtr hRequest, string Headers, uint HeadersLength, byte[] Optional, uint OptionalLength);

		// Token: 0x0600E0B4 RID: 57524
		[DllImport("Wininet.dll", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern bool HttpQueryInfo(IntPtr hRequest, uint InfoLevel, byte[] Buffer, ref uint BufferLength, ref uint dwIndex);
	}
}
