using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Utilities.Win32;

[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
internal sealed class SafeRegistryKey : MarshalByRefObject, IDisposable
{
	internal enum RegistryAccessRights
	{
		KEY_QUERY_VALUE = 1,
		KEY_SET_VALUE = 2,
		KEY_CREATE_SUB_KEY = 4,
		KEY_ENUMERATE_SUB_KEYS = 8,
		KEY_NOTIFY = 16,
		KEY_CREATE_LINK = 32,
		KEY_WOW64_32KEY = 512,
		KEY_WOW64_64KEY = 256,
		KEY_WOW64_RES = 768,
		KEY_READ = 131097,
		KEY_WRITE = 131078,
		KEY_EXECUTE = 131097,
		KEY_ALL_ACCESS = 983103
	}

	internal enum RegistryValueType
	{
		REG_NONE = 0,
		REG_SZ = 1,
		REG_EXPAND_SZ = 2,
		REG_BINARY = 3,
		REG_DWORD = 4,
		REG_DWORD_LITTLE_ENDIAN = 4,
		REG_DWORD_BIG_ENDIAN = 5,
		REG_LINK = 6,
		REG_MULTI_SZ = 7,
		REG_RESOURCE_LIST = 8,
		REG_FULL_RESOURCE_DESCRIPTOR = 9,
		REG_RESOURCE_REQUIREMENTS_LIST = 10,
		REG_QWORD = 11,
		REG_QWORD_LITTLE_ENDIAN = 11
	}

	[Flags]
	internal enum StandardAccessRights
	{
		DELETE = 0x10000,
		READ_CONTROL = 0x20000,
		WRITE_DAC = 0x40000,
		WRITE_OWNER = 0x80000,
		SYNCHRONIZE = 0x100000,
		STANDARD_RIGHTS_REQUIRED = 0xF0000,
		STANDARD_RIGHTS_READ = 0x20000,
		STANDARD_RIGHTS_WRITE = 0x20000,
		STANDARD_RIGHTS_EXECUTE = 0x20000,
		STANDARD_RIGHTS_ALL = 0x1F0000,
		SPECIFIC_RIGHTS_ALL = 0xFFFF,
		ACCESS_SYSTEM_SECURITY = 0x1000000,
		MAXIMUM_ALLOWED = 0x2000000,
		GENERIC_READ = int.MinValue,
		GENERIC_WRITE = 0x40000000,
		GENERIC_EXECUTE = 0x20000000,
		GENERIC_ALL = 0x10000000
	}

	internal enum Win32Error
	{
		ERROR_SUCCESS = 0,
		ERROR_FILE_NOT_FOUND = 2,
		ERROR_ACCESS_DENIED = 5,
		ERROR_INVALID_HANDLE = 6,
		ERROR_INVALID_PARAMETER = 87,
		ERROR_INSUFFICIENT_BUFFER = 122,
		ERROR_INVALID_NAME = 123,
		ERROR_NO_TOKEN = 1008,
		ERROR_SERVICE_ALREADY_RUNNING = 1056,
		ERROR_INVALID_SERVICE_ACCOUNT = 1057,
		ERROR_CIRCULAR_DEPENDENCY = 1059,
		ERROR_SERVICE_DOES_NOT_EXIST = 1060,
		ERROR_SERVICE_MARKED_FOR_DELETE = 1072,
		ERROR_DUPLICATE_SERVICE_NAME = 1078,
		ERROR_NO_SUCH_MEMBER = 1387,
		ERROR_MEMBER_IN_ALIAS = 1378,
		ERROR_INVALID_MEMBER = 1388,
		ERROR_NO_SUCH_ALIAS = 1376
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class SECURITY_ATTRIBUTES
	{
		internal int nLength;

		internal IntPtr lpSecurityDescriptor = IntPtr.Zero;

		internal int bInheritHandle;
	}

	private const int MaximumKeyNameLength = 255;

	internal static readonly ULSCatBase Category = ULSCat.msoulscat_OSRV_General;

	private static readonly IntPtr InvalidHandleValue = new IntPtr(-1);

	private IntPtr m_Key;

	private bool m_IsWritable;

	private bool m_IsReserved;

	private bool IsDisposed
	{
		get
		{
			bool result = InvalidHandleValue == m_Key || IntPtr.Zero == m_Key;
			GC.KeepAlive(this);
			return result;
		}
	}

	private SafeRegistryKey(IntPtr key, bool reserved, bool writable)
	{
		if (!IsValidRegistryHandle(key))
		{
			throw new IOException("The registry key being manipulated is closed or invalid.");
		}
		m_Key = key;
		m_IsWritable = writable;
		m_IsReserved = reserved;
		if (m_IsReserved)
		{
			GC.SuppressFinalize(this);
		}
	}

	~SafeRegistryKey()
	{
		((IDisposable)this).Dispose();
	}

	internal static SafeRegistryKey Open(SafeRegistryHive hive)
	{
		if (!Enum.IsDefined(typeof(SafeRegistryHive), hive))
		{
			throw new InvalidEnumArgumentException("hive", (int)hive, typeof(SafeRegistryHive));
		}
		return new SafeRegistryKey(new IntPtr((int)hive), reserved: true, writable: true);
	}

	internal void Close()
	{
		((IDisposable)this).Dispose();
	}

	void IDisposable.Dispose()
	{
		if (m_IsReserved)
		{
			return;
		}
		lock (this)
		{
			if (!IsDisposed)
			{
				Win32Error win32Error = RegCloseKey(m_Key);
				m_Key = InvalidHandleValue;
				GC.KeepAlive(this);
				if (win32Error != Win32Error.ERROR_SUCCESS)
				{
					ThrowWin32Exception(win32Error);
				}
			}
		}
	}

	internal SafeRegistryKey CreateSubKey(string name)
	{
		if (name == null || name.Length == 0)
		{
			throw new ArgumentNullException("name");
		}
		Validate(name, writeOperation: true);
		IntPtr phkResult;
		int lpdwDisposition;
		Win32Error win32Error = RegCreateKeyEx(m_Key, name, 0, null, 0, (RegistryAccessRights)131103, null, out phkResult, out lpdwDisposition);
		if (win32Error != Win32Error.ERROR_SUCCESS)
		{
			ThrowWin32Exception(win32Error);
		}
		SafeRegistryKey result;
		try
		{
			result = new SafeRegistryKey(phkResult, reserved: false, writable: true);
		}
		catch (Exception)
		{
			RegCloseKey(phkResult);
			throw;
		}
		GC.KeepAlive(this);
		return result;
	}

	internal void DeleteSubKey(string name)
	{
		DeleteSubKey(name, throwOnMissingSubKey: true);
	}

	internal void DeleteSubKey(string name, bool throwOnMissingSubKey)
	{
		if (name == null || name.Length == 0)
		{
			throw new ArgumentNullException("name");
		}
		Validate(name, writeOperation: true);
		Win32Error win32Error = RegDeleteKey(m_Key, name);
		GC.KeepAlive(this);
		if (Win32Error.ERROR_FILE_NOT_FOUND == win32Error)
		{
			if (throwOnMissingSubKey)
			{
				throw new RegistryKeyNotFoundException(new Win32Exception((int)win32Error));
			}
		}
		else if (win32Error != Win32Error.ERROR_SUCCESS)
		{
			ThrowWin32Exception(win32Error);
		}
	}

	internal SafeRegistryKey OpenSubKey(string name)
	{
		return OpenSubKey(name, writable: false);
	}

	internal SafeRegistryKey OpenSubKey(string name, bool writable)
	{
		if (name == null || name.Length == 0)
		{
			throw new ArgumentNullException("name");
		}
		Validate(name, writeOperation: false);
		SafeRegistryKey result = null;
		RegistryAccessRights registryAccessRights = RegistryAccessRights.KEY_READ;
		if (writable)
		{
			registryAccessRights |= RegistryAccessRights.KEY_WRITE;
		}
		IntPtr phkResult;
		Win32Error win32Error = RegOpenKeyEx(m_Key, name, 0, registryAccessRights, out phkResult);
		if (win32Error == Win32Error.ERROR_SUCCESS)
		{
			try
			{
				result = new SafeRegistryKey(phkResult, reserved: false, writable);
			}
			catch (Exception)
			{
				RegCloseKey(phkResult);
				throw;
			}
		}
		else if (Win32Error.ERROR_FILE_NOT_FOUND != win32Error)
		{
			ThrowWin32Exception(win32Error);
		}
		GC.KeepAlive(this);
		return result;
	}

	internal void SetValue(string name, int value)
	{
		Validate(name, writeOperation: true);
		Win32Error win32Error = RegSetValueEx(m_Key, name, 0, RegistryValueType.REG_DWORD, ref value, Marshal.SizeOf((object)value));
		GC.KeepAlive(this);
		if (win32Error != Win32Error.ERROR_SUCCESS)
		{
			ThrowWin32Exception(win32Error);
		}
	}

	internal void SetValue(string name, string value)
	{
		Validate(name, writeOperation: true);
		Win32Error win32Error = RegSetValueEx(m_Key, name, 0, RegistryValueType.REG_SZ, value, checked(value.Length * 2));
		GC.KeepAlive(this);
		if (win32Error != Win32Error.ERROR_SUCCESS)
		{
			ThrowWin32Exception(win32Error);
		}
	}

	internal void DeleteValue(string name)
	{
		DeleteValue(name, throwOnMissingValue: true);
	}

	internal void DeleteValue(string name, bool throwOnMissingValue)
	{
		Validate(name, writeOperation: true);
		Win32Error win32Error = RegDeleteValue(m_Key, name);
		GC.KeepAlive(this);
		if (Win32Error.ERROR_FILE_NOT_FOUND == win32Error)
		{
			if (throwOnMissingValue)
			{
				throw new RegistryValueNotFoundException(new Win32Exception((int)win32Error));
			}
		}
		else if (win32Error != Win32Error.ERROR_SUCCESS)
		{
			ThrowWin32Exception(win32Error);
		}
	}

	internal object GetValue(string name)
	{
		return GetValue(name, null);
	}

	internal object GetValue(string name, object defaultValue)
	{
		Validate(name, writeOperation: false);
		object result = defaultValue;
		RegistryValueType lpType = RegistryValueType.REG_NONE;
		int lpcbData = 0;
		Win32Error win32Error = RegQueryValueEx(m_Key, name, IntPtr.Zero, ref lpType, (byte[])null, ref lpcbData);
		if (win32Error == Win32Error.ERROR_SUCCESS)
		{
			switch (lpType)
			{
			case RegistryValueType.REG_DWORD:
			{
				int lpData = 0;
				win32Error = RegQueryValueEx(m_Key, name, IntPtr.Zero, ref lpType, ref lpData, ref lpcbData);
				if (win32Error != Win32Error.ERROR_SUCCESS)
				{
					ThrowWin32Exception(win32Error);
				}
				result = lpData;
				break;
			}
			case RegistryValueType.REG_SZ:
			{
				StringBuilder stringBuilder = new StringBuilder(lpcbData / 2);
				win32Error = RegQueryValueEx(m_Key, name, IntPtr.Zero, ref lpType, stringBuilder, ref lpcbData);
				if (win32Error != Win32Error.ERROR_SUCCESS)
				{
					ThrowWin32Exception(win32Error);
				}
				result = stringBuilder.ToString();
				break;
			}
			default:
				throw new NotSupportedException("Unsupported registry value type");
			}
		}
		else if (Win32Error.ERROR_FILE_NOT_FOUND != win32Error)
		{
			ThrowWin32Exception(win32Error);
		}
		GC.KeepAlive(this);
		return result;
	}

	private void Validate(string name, bool writeOperation)
	{
		if (IsDisposed)
		{
			throw new IOException("The registry key being manipulated is closed or invalid.");
		}
		if (name != null && name.Length > 255)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, "The length of the specifed key is longer than the maximum allowed ({0} characters).", new object[1] { 255 }));
		}
		if (writeOperation && !m_IsWritable)
		{
			throw new UnauthorizedAccessException("The registry key being set is readonly, and cannot be written to.");
		}
	}

	private static bool IsValidRegistryHandle(IntPtr handle)
	{
		if (InvalidHandleValue != handle)
		{
			return IntPtr.Zero != handle;
		}
		return false;
	}

	private static void ThrowWin32Exception(Win32Error error)
	{
		switch (error)
		{
		case Win32Error.ERROR_ACCESS_DENIED:
			throw new UnauthorizedAccessException("An attempt was made to perform an unauthorized registry operation.");
		default:
			throw new Win32Exception((int)error);
		case Win32Error.ERROR_SUCCESS:
			break;
		}
	}

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegCreateKeyEx(IntPtr hKey, string lpSubKey, int Reserved, string lpClass, int dwOptions, RegistryAccessRights samDesired, SECURITY_ATTRIBUTES lpSecurityAttributes, out IntPtr phkResult, out int lpdwDisposition);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegDeleteKey(IntPtr hKey, string lpSubKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegOpenKeyEx(IntPtr hKey, string lpSubKey, int ulOptions, RegistryAccessRights samDesired, out IntPtr phkResult);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegCloseKey(IntPtr hKey);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegSetValueEx(IntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, ref int lpData, int cbData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegSetValueEx(IntPtr hKey, string lpValueName, int Reserved, RegistryValueType dwType, string lpData, int cbData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegQueryValueEx(IntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, [Out] byte[] lpData, ref int lpcbData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegQueryValueEx(IntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, ref int lpData, ref int lpcbData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegQueryValueEx(IntPtr hKey, string lpValueName, IntPtr lpReserved, ref RegistryValueType lpType, StringBuilder lpData, ref int lpcbData);

	[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
	private static extern Win32Error RegDeleteValue(IntPtr hKey, string lpValueName);
}
