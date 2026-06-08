using System;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.SecureStoreService.PowerShellCmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class Utility
{
	internal static ManagementObject GetManagementObject(string machineName, string wmiNamespace, string wmiRelativePath)
	{
		ManagementPath managementPath = new ManagementPath();
		managementPath.Server = machineName;
		managementPath.NamespacePath = wmiNamespace;
		managementPath.RelativePath = wmiRelativePath;
		return new ManagementObject(managementPath);
	}

	internal static string GetSidForAccountName(string accountName, string systemName)
	{
		int cbSid = 0;
		byte[] pSid = null;
		StringBuilder domainName = null;
		string text = null;
		int cbDomainName = 0;
		int use = 0;
		NativeMethods.LookupAccountName(systemName, accountName, pSid, ref cbSid, domainName, ref cbDomainName, out use);
		if (cbSid == 0 || cbDomainName == 0)
		{
			Exception exceptionForHR = Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error());
			throw exceptionForHR;
		}
		domainName = new StringBuilder(cbDomainName);
		pSid = new byte[cbSid];
		if (!NativeMethods.LookupAccountName(systemName, accountName, pSid, ref cbSid, domainName, ref cbDomainName, out use))
		{
			Exception exceptionForHR2 = Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error());
			throw exceptionForHR2;
		}
		if (!NativeMethods.ConvertSidToStringSid(pSid, out var ptrSid))
		{
			Exception exceptionForHR3 = Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error());
			throw exceptionForHR3;
		}
		text = Marshal.PtrToStringAuto(ptrSid);
		NativeMethods.LocalFree(ptrSid);
		return text;
	}
}
