using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.Win32;

namespace Microsoft.Office.Server.Search.Query;

public class LoadTQueryBaseClass : IDisposable
{
	internal static string s_overrideInstallPath = null;

	internal static string s_strInstallDir = "InstallDirectory";

	internal static RegistryKey s_RegkeySearchSetup;

	internal static string s_strRegKeySearchSetup = "Software\\Microsoft\\Office Server\\16.0\\Search\\Setup";

	private unsafe HINSTANCE__* m_hModule;

	internal unsafe LoadTQueryBaseClass()
	{
		//IL_0072: Expected I, but got I8
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		SecurityContext securityContext = null;
		try
		{
			string text = null;
			securityContext = SecurityContext.RevertToSelf();
			if (s_RegkeySearchSetup == null)
			{
				s_RegkeySearchSetup = Registry.LocalMachine.OpenSubKey(s_strRegKeySearchSetup);
			}
			string text2 = ((!(s_overrideInstallPath == null)) ? s_overrideInstallPath : Path.Combine((string)s_RegkeySearchSetup.GetValue(s_strInstallDir), "bin\\tquery.dll"));
			fixed (char* ptr = &global::_003CModule_003E.PtrToStringChars(text2))
			{
				if ((m_hModule = global::_003CModule_003E.Mso_002ESafeLoadLibrary(ptr, null, 0u)) == null)
				{
					uint lastError = global::_003CModule_003E.GetLastError();
					int num = (((int)lastError > 0) ? ((int)(lastError & 0xFFFF) | -2147024896) : ((int)lastError));
					int num2 = num;
					throw new SPException(string.Format(CultureInfo.InvariantCulture, "Could not load tquery.dll. Hr: 0x{0:X}, InstallPath: {1}", num, text2));
				}
			}
		}
		finally
		{
			((IDisposable)securityContext)?.Dispose();
		}
	}

	public static void SetOverrideInstallPath(string overrideInstallPath)
	{
		s_overrideInstallPath = overrideInstallPath;
	}

	private unsafe void _007ELoadTQueryBaseClass()
	{
		HINSTANCE__* hModule = m_hModule;
		if (hModule != null)
		{
			global::_003CModule_003E.FreeLibrary(hModule);
		}
	}

	internal unsafe HINSTANCE__* HModule()
	{
		return m_hModule;
	}

	protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_0)
	{
		if (A_0)
		{
			_007ELoadTQueryBaseClass();
		}
		else
		{
			base.Finalize();
		}
	}

	public virtual sealed void Dispose()
	{
		Dispose(A_0: true);
		GC.SuppressFinalize(this);
	}
}
