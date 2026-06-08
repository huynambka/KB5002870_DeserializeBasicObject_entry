using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

internal static class NativeMethods
{
	[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, EntryPoint = "LookupAccountNameW", SetLastError = true)]
	internal static extern bool LookupAccountName(string systemName, string accountName, [MarshalAs(UnmanagedType.LPArray)] byte[] pSid, ref int cbSid, StringBuilder domainName, ref int cbDomainName, out int use);

	[DllImport("advapi32", CharSet = CharSet.Unicode, EntryPoint = "ConvertSidToStringSidW", SetLastError = true)]
	internal static extern bool ConvertSidToStringSid([MarshalAs(UnmanagedType.LPArray)] byte[] pSID, out IntPtr ptrSid);

	[DllImport("kernel32.dll")]
	internal static extern IntPtr LocalFree(IntPtr hMem);
}
