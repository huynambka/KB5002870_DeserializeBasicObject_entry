using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class ExposureControl
{
	private sealed class Error : Exception
	{
	}

	private enum RegistryValue
	{
		False,
		True,
		Invalid
	}

	private const string RegistryKey = "SOFTWARE\\Microsoft\\Office\\16.0\\Common\\ExperimentEcs\\Overrides";

	private const string RegistryNameForMicrosoftOfficeExcelDataModelOutOfProcess = "oflb2bez5xbsyn1";

	private const string RegistryValueForDisabled = "false";

	private const uint RegistryValueMaxSizeInBytes = 14u;

	private const string ExcelProcessNameUpperCase = "EXCEL";

	internal static readonly UIntPtr HKEY_CURRENT_USER = (UIntPtr)2147483649u;

	internal static readonly uint[] RegistryViews = new uint[2] { 256u, 512u };

	private static bool calledGetIsOutOfProcessEnabled = false;

	private static bool calledGetIsForwardCompatibilityEnabled = false;

	private static bool calledGetIsExcelDesktop = false;

	private static bool isOutOfProcessEnabled = false;

	private static bool isForwardCompatibilityEnabled = false;

	private static bool isExcelDesktop = false;

	private ExposureControl()
	{
	}

	private static string GetStringRegistryValue(UIntPtr hiveRegistryKey, uint registryView, string registryKey, string registryName, uint maxRegistryValueSizeInBytes)
	{
		UIntPtr zero = UIntPtr.Zero;
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			if (NativeMethods.RegOpenKeyEx(hiveRegistryKey, registryKey, 0u, registryView | 1, ref zero) != 0)
			{
				throw new Error();
			}
			uint num = 0u;
			uint num2 = 0u;
			if (NativeMethods.RegGetValue(zero, (string)null, registryName, 65535u, ref num, intPtr, ref num2) != 0)
			{
				throw new Error();
			}
			if (num != 1)
			{
				throw new Error();
			}
			if (maxRegistryValueSizeInBytes < num2)
			{
				throw new Error();
			}
			intPtr = Marshal.AllocHGlobal((int)num2);
			if (intPtr == IntPtr.Zero)
			{
				throw new Error();
			}
			num = 0u;
			if (NativeMethods.RegGetValue(zero, (string)null, registryName, 65535u, ref num, intPtr, ref num2) != 0)
			{
				throw new Error();
			}
			if (num != 1)
			{
				throw new Error();
			}
			string result = Marshal.PtrToStringUni(intPtr);
			Marshal.FreeHGlobal(intPtr);
			intPtr = IntPtr.Zero;
			NativeMethods.RegCloseKey(zero);
			zero = UIntPtr.Zero;
			return result;
		}
		catch
		{
			if (zero != UIntPtr.Zero)
			{
				NativeMethods.RegCloseKey(zero);
				zero = UIntPtr.Zero;
			}
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
				intPtr = IntPtr.Zero;
			}
			return null;
		}
	}

	private static RegistryValue GetRegistryValue(string registryName)
	{
		uint[] registryViews = RegistryViews;
		foreach (uint registryView in registryViews)
		{
			try
			{
				string stringRegistryValue = GetStringRegistryValue(HKEY_CURRENT_USER, registryView, "SOFTWARE\\Microsoft\\Office\\16.0\\Common\\ExperimentEcs\\Overrides", registryName, 14u);
				if (stringRegistryValue == null)
				{
					continue;
				}
				if (stringRegistryValue == "false")
				{
					return RegistryValue.False;
				}
				return RegistryValue.True;
			}
			catch
			{
			}
		}
		return RegistryValue.Invalid;
	}

	private static bool GetIsEnabled(string registryName)
	{
		RegistryValue registryValue = GetRegistryValue(registryName);
		if (registryValue == RegistryValue.True)
		{
			return true;
		}
		return false;
	}

	private static bool GetIsOutOfProcessEnabled()
	{
		return GetIsEnabled("oflb2bez5xbsyn1");
	}

	private static bool GetIsForwardCompatibilityEnabled(DataModelingSandbox sandbox)
	{
		object returnValue = null;
		if (!sandbox.AddinInterface.InvokeMethod("IsForwardCompatibilityEnabled", null, out returnValue))
		{
			return false;
		}
		return (bool)returnValue;
	}

	private static bool GetIsExcelDesktop()
	{
		Process currentProcess = Process.GetCurrentProcess();
		string text = currentProcess.ProcessName.ToUpper(CultureInfo.InvariantCulture);
		return text == "EXCEL";
	}

	public static bool IsOutOfProcessEnabled()
	{
		if (!calledGetIsOutOfProcessEnabled)
		{
			isOutOfProcessEnabled = GetIsOutOfProcessEnabled();
			calledGetIsOutOfProcessEnabled = true;
		}
		return isOutOfProcessEnabled;
	}

	public static bool IsForwardCompatibilityEnabled(DataModelingSandbox sandbox)
	{
		if (!calledGetIsForwardCompatibilityEnabled)
		{
			isForwardCompatibilityEnabled = GetIsForwardCompatibilityEnabled(sandbox);
			calledGetIsForwardCompatibilityEnabled = true;
		}
		return isForwardCompatibilityEnabled;
	}

	public static bool IsExcelDesktop()
	{
		if (!calledGetIsExcelDesktop)
		{
			isExcelDesktop = GetIsExcelDesktop();
			calledGetIsExcelDesktop = true;
		}
		return isExcelDesktop;
	}
}
