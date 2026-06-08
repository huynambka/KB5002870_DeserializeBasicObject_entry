using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32.SafeHandles;

namespace Microsoft.SharePoint.Win32;

[SuppressUnmanagedCodeSecurity]
internal sealed class SPNtDsApi32
{
	internal enum DS_NAME_FLAGS
	{
		DS_NAME_NO_FLAGS,
		DS_NAME_FLAG_SYNTACTICAL_ONLY,
		DS_NAME_FLAG_EVAL_AT_DC
	}

	internal enum DS_NAME_ERROR
	{
		DS_NAME_NO_ERROR,
		DS_NAME_ERROR_RESOLVING,
		DS_NAME_ERROR_NOT_FOUND,
		DS_NAME_ERROR_NOT_UNIQUE,
		DS_NAME_ERROR_NO_MAPPING,
		DS_NAME_ERROR_DOMAIN_ONLY,
		DS_NAME_ERROR_NO_SYNTACTICAL_MAPPING
	}

	internal enum DS_NAME_FORMAT : uint
	{
		DS_UNKNOWN_NAME = 0u,
		DS_FQDN_1779_NAME = 1u,
		DS_NT4_ACCOUNT_NAME = 2u,
		DS_DISPLAY_NAME = 3u,
		DS_UNIQUE_ID_NAME = 6u,
		DS_CANONICAL_NAME = 7u,
		DS_USER_PRINCIPAL_NAME = 8u,
		DS_CANONICAL_NAME_EX = 9u,
		DS_SERVICE_PRINCIPAL_NAME = 10u,
		DS_SID_OR_SID_HISTORY_NAME = 11u
	}

	[SuppressUnmanagedCodeSecurity]
	private static class UnsafeNativeMethods
	{
		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		internal static extern int DsCrackNames(SafeDirectoryServiceHandle directoryServiceHandle, DS_NAME_FLAGS flags, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired, int cNames, [MarshalAs(UnmanagedType.LPArray, ArraySubType = UnmanagedType.LPWStr)] string[] names, out IntPtr result);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		internal static extern void DsFreeNameResult(IntPtr result);
	}

	internal struct DS_NAME_RESULT
	{
		public int items;

		public IntPtr pointerToItem;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	internal struct DS_NAME_RESULT_ITEM
	{
		public DS_NAME_ERROR Status;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string Domain;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string Name;
	}

	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeDirectoryServiceHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		private SafeDirectoryServiceHandle()
			: base(ownsHandle: true)
		{
		}

		public static SafeDirectoryServiceHandle Bind()
		{
			return Bind(null, null);
		}

		public static SafeDirectoryServiceHandle Bind(string domainControllerName, string dnsDomainName)
		{
			SafeDirectoryServiceHandle directoryServiceHandle;
			int num = DsBind(domainControllerName, dnsDomainName, out directoryServiceHandle);
			if (num != 0)
			{
				directoryServiceHandle.SetHandleAsInvalid();
				throw new Win32Exception(num);
			}
			return directoryServiceHandle;
		}

		protected override bool ReleaseHandle()
		{
			return 0 == DsUnBind(handle);
		}

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		private static extern int DsBind(string domainControllerName, string dnsDomainName, out SafeDirectoryServiceHandle directoryServiceHandle);

		[DllImport("ntdsapi.dll", CharSet = CharSet.Unicode)]
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		private static extern int DsUnBind(IntPtr directoryServiceHandle);
	}

	private SPNtDsApi32()
	{
	}

	internal static string TranslateUserName(string name, DS_NAME_FORMAT formatOffered, DS_NAME_FORMAT formatDesired)
	{
		if (string.IsNullOrEmpty(name))
		{
			return name;
		}
		string text = null;
		IntPtr result = IntPtr.Zero;
		try
		{
			using SafeDirectoryServiceHandle directoryServiceHandle = SafeDirectoryServiceHandle.Bind();
			int num = UnsafeNativeMethods.DsCrackNames(directoryServiceHandle, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[1] { name }, out result);
			if (num != 0)
			{
				throw new Win32Exception(num);
			}
			DS_NAME_RESULT dS_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(result, typeof(DS_NAME_RESULT));
			IntPtr pointerToItem;
			DS_NAME_RESULT_ITEM dS_NAME_RESULT_ITEM;
			if (dS_NAME_RESULT.items == 1)
			{
				pointerToItem = dS_NAME_RESULT.pointerToItem;
				dS_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(pointerToItem, typeof(DS_NAME_RESULT_ITEM));
				if (DS_NAME_ERROR.DS_NAME_ERROR_DOMAIN_ONLY == dS_NAME_RESULT_ITEM.Status)
				{
					SPNetApi32.DomainControllerInfo domainControllerInfo = SPNetApi32.GetDomainControllerInfo(dS_NAME_RESULT_ITEM.Domain);
					if (!string.IsNullOrEmpty(domainControllerInfo.DomainControllerName) && !string.IsNullOrEmpty(domainControllerInfo.DomainName))
					{
						using SafeDirectoryServiceHandle directoryServiceHandle2 = SafeDirectoryServiceHandle.Bind(domainControllerInfo.DomainControllerName, domainControllerInfo.DomainName);
						num = UnsafeNativeMethods.DsCrackNames(directoryServiceHandle2, DS_NAME_FLAGS.DS_NAME_NO_FLAGS, formatOffered, formatDesired, 1, new string[1] { name }, out result);
					}
				}
				if (num != 0)
				{
					throw new Win32Exception(num);
				}
			}
			if (IntPtr.Zero == result)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An unexpected error occurred while translating user name '{0}' to a Windows account name.", new object[1] { name }));
			}
			dS_NAME_RESULT = (DS_NAME_RESULT)Marshal.PtrToStructure(result, typeof(DS_NAME_RESULT));
			if (dS_NAME_RESULT.items != 1)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Name '{0}' could not translated to a Windows account name.", new object[1] { name }));
			}
			pointerToItem = dS_NAME_RESULT.pointerToItem;
			dS_NAME_RESULT_ITEM = (DS_NAME_RESULT_ITEM)Marshal.PtrToStructure(pointerToItem, typeof(DS_NAME_RESULT_ITEM));
			if (dS_NAME_RESULT_ITEM.Status != DS_NAME_ERROR.DS_NAME_NO_ERROR)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "An error occurred while translating user name '{0}' to a Windows account name. ({1})", new object[2] { name, dS_NAME_RESULT_ITEM.Status }));
			}
			return dS_NAME_RESULT_ITEM.Name;
		}
		finally
		{
			if (result != IntPtr.Zero)
			{
				UnsafeNativeMethods.DsFreeNameResult(result);
				result = IntPtr.Zero;
			}
		}
	}
}
