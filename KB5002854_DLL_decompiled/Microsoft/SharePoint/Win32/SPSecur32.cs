using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.SharePoint.Win32;

internal static class SPSecur32
{
	internal enum EXTENDED_NAME_FORMAT
	{
		NameUnknown = 0,
		NameFullyQualifiedDN = 1,
		NameSamCompatible = 2,
		NameDisplay = 3,
		NameUniqueId = 6,
		NameCanonical = 7,
		NameUserPrincipal = 8,
		NameCanonicalEx = 9,
		NameServicePrincipal = 10,
		NameDnsDomain = 12
	}

	private const string DllImportName = "secur32.dll";

	[DllImport("secur32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	public static extern byte GetUserNameEx(EXTENDED_NAME_FORMAT nameFormat, StringBuilder lpNameBuffer, ref ulong nSize);

	public static string GetUserNameEx(EXTENDED_NAME_FORMAT nameFormat)
	{
		ulong nSize = 256uL;
		StringBuilder stringBuilder = new StringBuilder((int)nSize);
		if (GetUserNameEx(nameFormat, stringBuilder, ref nSize) == 0)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			if (lastWin32Error != 234)
			{
				throw new Win32Exception(lastWin32Error);
			}
			stringBuilder = new StringBuilder((int)nSize);
			if (GetUserNameEx(nameFormat, stringBuilder, ref nSize) == 0)
			{
				lastWin32Error = Marshal.GetLastWin32Error();
				throw new Win32Exception(lastWin32Error);
			}
		}
		return stringBuilder.ToString();
	}
}
