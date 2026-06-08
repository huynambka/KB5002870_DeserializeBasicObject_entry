using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Microsoft.AnalysisServices.Common;

internal static class SQMAPI
{
	[Flags]
	internal enum UploadFlags : uint
	{
		UPLOAD_SINGLE_FILE = 1u,
		UPLOAD_ALL_FILES = 2u,
		IGNORE_WINDOWS_OPTIN = 4u
	}

	[Flags]
	internal enum SaveFlags : uint
	{
		OVERWRITE_ANY_FILE = 1u,
		OVERWRITE_OLDEST_FILE = 2u
	}

	[Flags]
	internal enum SessionFlags : uint
	{
		SESSION_CREATE_NEW = 1u
	}

	[Flags]
	internal enum Flags : uint
	{
		FLAG_DEBUG = 1u,
		FLAG_NEVER_THROTTLE = 2u
	}

	internal struct ProcessorPowerInformation
	{
		internal int Number;

		internal int MaxMhz;

		internal int CurrentMhz;

		internal int MhzLimit;

		internal int MaxIdleState;

		internal int CurrentIdleState;
	}

	private const int PowerInformationLevel_ProcessorInformation = 11;

	private const int StatusSuccess = 0;

	private static Dictionary<DataPoint.SessionName, SQM> sqmInstances = new Dictionary<DataPoint.SessionName, SQM>();

	internal static IntPtr sqmAPIDll = IntPtr.Zero;

	private static int sqmDllReferenceCount = 0;

	internal static NativeMethods.GetSessionHandler GetSession;

	internal static NativeMethods.StartSessionHandler StartSession;

	internal static NativeMethods.EndSessionHanlder EndSession;

	internal static NativeMethods.SetHandler SetHandler;

	internal static NativeMethods.IncrementHandler Increment;

	internal static NativeMethods.SetEnabledHandler SetEnabled;

	internal static NativeMethods.SetAppVersionHandler SetAppVersion;

	internal static NativeMethods.SetMachineIdHandler SetMachineId;

	internal static NativeMethods.SetUserIdHandler SetUserId;

	internal static NativeMethods.GetUserIdHandler GetUserId;

	internal static NativeMethods.ReadSharedMachineIdHandler ReadSharedMachineId;

	internal static NativeMethods.ReadSharedUserIdHandler ReadSharedUserId;

	internal static NativeMethods.WriteSharedMachineIdHandler WriteSharedMachineId;

	internal static NativeMethods.WriteSharedUserIdHandler WriteSharedUserId;

	internal static NativeMethods.CreateNewIdHandler CreateNewId;

	internal static NativeMethods.GetEnabledHandler GetEnabled;

	internal static NativeMethods.SetBoolHandler SetBool;

	internal static NativeMethods.StartUploadHandler StartUpload;

	internal static NativeMethods.WaitForUploadCompleteHandler WaitForUploadComplete;

	internal static SQM GetSQMInstance(DataPoint.SessionName sessionName, bool createSessionIfNeeded)
	{
		return GetSQMInstance(sessionName, createSessionIfNeeded, showNotifyIcon: true);
	}

	internal static SQM GetSQMInstance(DataPoint.SessionName sessionName, bool createSessionIfNeeded, bool showNotifyIcon)
	{
		SQM sQM = GetSQMInstance(sessionName);
		if (sQM == null && createSessionIfNeeded)
		{
			try
			{
				sQM = new SQM(sessionName, showNotifyIcon);
				sqmInstances.Add(sessionName, sQM);
				if (sQM != null)
				{
					SetSQMSessionPoints(sQM);
				}
			}
			catch (Exception)
			{
				return null;
			}
		}
		return sQM;
	}

	internal static SQM GetSQMInstance(DataPoint.SessionName sessionName)
	{
		if (sqmAPIDll == IntPtr.Zero)
		{
			return null;
		}
		if (sqmInstances.TryGetValue(sessionName, out var value))
		{
			return value;
		}
		return null;
	}

	internal static void RemoveInstance(DataPoint.SessionName sessionName)
	{
		if (sqmInstances.ContainsKey(sessionName))
		{
			sqmInstances.Remove(sessionName);
		}
	}

	internal static void SetSQMSessionPoints(SQM sqmAPI)
	{
		string callingAssemblyProductVersion = GetCallingAssemblyProductVersion();
		Version version = new Version(callingAssemblyProductVersion);
		SetAppVersion(sqmAPI.SessionHandle, (uint)((version.Major << 16) + version.Minor), (uint)((version.Build << 16) + version.Revision));
		bool flag = false;
		object[] customAttributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(DebuggableAttribute), inherit: false);
		if (customAttributes != null && customAttributes.Length == 1 && customAttributes[0] is DebuggableAttribute debuggableAttribute)
		{
			flag = debuggableAttribute.IsJITOptimizerDisabled && debuggableAttribute.IsJITTrackingEnabled;
		}
		SetBool(sqmAPI.SessionHandle, 5u, flag ? 1u : 0u);
		SetBool(sqmAPI.SessionHandle, 256u, sqmAPI.IsMicrosoftInternalSession());
		SetHandler(sqmAPI.SessionHandle, 41u, (uint)GetSQMHashCode(Process.GetCurrentProcess().MainModule.ModuleName.ToUpperInvariant()));
		SetHandler(sqmAPI.SessionHandle, 42u, (uint)CultureInfo.InstalledUICulture.LCID);
		SetHandler(sqmAPI.SessionHandle, 43u, (uint)CultureInfo.CurrentCulture.LCID);
		SetHandler(sqmAPI.SessionHandle, 44u, (uint)Assembly.GetExecutingAssembly().GetName().CultureInfo.LCID);
		version = Environment.OSVersion.Version;
		SetHandler(sqmAPI.SessionHandle, 1u, (uint)version.Major);
		SetHandler(sqmAPI.SessionHandle, 2u, (uint)version.Minor);
		SetHandler(sqmAPI.SessionHandle, 3u, (uint)version.Build);
		SetHandler(sqmAPI.SessionHandle, 4u, (uint)version.Revision);
		SetHandler(sqmAPI.SessionHandle, 6u, (uint)Environment.ProcessorCount);
		SetHandler(sqmAPI.SessionHandle, 8u, GetTotalPhysicalMemory());
		SetHandler(sqmAPI.SessionHandle, 7u, (uint)GetProcessorSpeedMhz());
		SetHandler(sqmAPI.SessionHandle, 9u, (uint)Screen.PrimaryScreen.Bounds.Width);
		SetHandler(sqmAPI.SessionHandle, 10u, (uint)Screen.PrimaryScreen.Bounds.Height);
	}

	private static string GetCallingAssemblyProductVersion()
	{
		string result = "1.0.0.0";
		Assembly callingAssembly = Assembly.GetCallingAssembly();
		if (callingAssembly != null)
		{
			object[] customAttributes = callingAssembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), inherit: false);
			if (customAttributes.Length > 0)
			{
				result = ((AssemblyInformationalVersionAttribute)customAttributes[0]).InformationalVersion;
			}
			else
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(callingAssembly.Location);
				result = versionInfo.ProductVersion;
			}
		}
		return result;
	}

	private static IntPtr GetSqmProcAddress(IntPtr sqmDll, string sqmMethodName)
	{
		IntPtr procAddress = NativeMethods.GetProcAddress(sqmDll, sqmMethodName);
		if (procAddress == IntPtr.Zero)
		{
			throw new ASCommonSQMException(string.Format(CultureInfo.CurrentCulture, "Sqm method '{0}' not found.", sqmMethodName));
		}
		return procAddress;
	}

	private static int GetSQMHashCode(string hashName)
	{
		int num = 352654597;
		int num2 = num;
		int num3 = hashName.Length;
		for (int i = 0; i < hashName.Length; i += 4)
		{
			int num4 = hashName[i];
			if (i + 1 < hashName.Length)
			{
				num4 = (int)((uint)hashName[i + 1] << 16) | num4;
			}
			num = ((num << 5) + num + (num >> 27)) ^ num4;
			if (num3 <= 2)
			{
				break;
			}
			int num5 = hashName[i + 2];
			if (i + 3 < hashName.Length)
			{
				num5 = (int)((uint)hashName[i + 3] << 16) | num5;
			}
			num2 = ((num2 << 5) + num2 + (num2 >> 27)) ^ num5;
			num3 -= 4;
		}
		return num + num2 * 1566083941;
	}

	internal static uint GetTotalPhysicalMemory()
	{
		NativeMethods.MemoryStatusEx buffer = default(NativeMethods.MemoryStatusEx);
		buffer.dwLength = (uint)Marshal.SizeOf(buffer);
		NativeMethods.GlobalMemoryStatusEx(ref buffer);
		return (uint)(buffer.ullTotalPhys / 1024);
	}

	[DllImport("powrprof.dll", CharSet = CharSet.Auto)]
	internal static extern int CallNtPowerInformation(int powerInformationLevel, IntPtr inputBuffer, int nInputBufferSize, [In][Out] ProcessorPowerInformation[] processorPowerInformations, int nOutputBufferSize);

	internal static int GetProcessorSpeedMhz()
	{
		int processorCount = Environment.ProcessorCount;
		ProcessorPowerInformation[] array = new ProcessorPowerInformation[processorCount];
		if (CallNtPowerInformation(11, IntPtr.Zero, 0, array, processorCount * Marshal.SizeOf(typeof(ProcessorPowerInformation))) != 0)
		{
			return 0;
		}
		return array[0].MaxMhz;
	}

	internal static SQM InitializeSQMSession(DataPoint.SessionName sessionName)
	{
		return InitializeSQMSession(sessionName, showNotifyIcon: true);
	}

	internal static SQM InitializeSQMSession(DataPoint.SessionName sessionName, bool showNotifyIcon)
	{
		SQM sQM = null;
		try
		{
			return GetSQMInstance(sessionName, createSessionIfNeeded: true, showNotifyIcon);
		}
		catch (Exception)
		{
			return null;
		}
	}

	internal static void CloseSQMSession(DataPoint.SessionName sessionName)
	{
		try
		{
			GetSQMInstance(sessionName)?.CloseSession();
		}
		catch (Exception)
		{
		}
	}

	internal static void IncrementSqmDataPoint(DataPoint.SessionName sessionName, uint dataPoint, uint value)
	{
		try
		{
			SQM sQMInstance = GetSQMInstance(sessionName);
			if (sQMInstance != null && !(sqmAPIDll == IntPtr.Zero))
			{
				Increment(sQMInstance.SessionHandle, dataPoint, value);
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void SetSqmDataPoint(DataPoint.SessionName sessionName, uint dataPoint, uint value)
	{
		try
		{
			SQM sQMInstance = GetSQMInstance(sessionName);
			if (sQMInstance != null && !(sqmAPIDll == IntPtr.Zero))
			{
				SetHandler(sQMInstance.SessionHandle, dataPoint, value);
				Marshal.GetLastWin32Error();
			}
		}
		catch (Exception)
		{
		}
	}

	internal static void SetUserPreference(DataPoint.SessionName sessionName, bool enabled)
	{
		try
		{
			GetSQMInstance(sessionName)?.SetUserPreference(enabled);
		}
		catch (Exception)
		{
		}
	}

	internal static bool LoadSqmLibrary(string installPath)
	{
		lock (typeof(SQMAPI))
		{
			sqmDllReferenceCount++;
			if (sqmAPIDll != IntPtr.Zero)
			{
				return true;
			}
			string text = Path.Combine(installPath, "sqmapi.dll");
			if (!File.Exists(text))
			{
				return false;
			}
			bool flag = false;
			try
			{
				sqmAPIDll = NativeMethods.LoadLibrary(text);
				Marshal.GetLastWin32Error();
				if (sqmAPIDll == IntPtr.Zero)
				{
					throw new ASCommonSQMException("Failed to load SQM library\n");
				}
				SetAppVersion = (NativeMethods.SetAppVersionHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSetAppVersion"), typeof(NativeMethods.SetAppVersionHandler));
				if (SetAppVersion == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSetAppVersion\n");
				}
				SetHandler = (NativeMethods.SetHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSet"), typeof(NativeMethods.SetHandler));
				if (SetHandler == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSet\n");
				}
				GetSession = (NativeMethods.GetSessionHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmGetSession"), typeof(NativeMethods.GetSessionHandler));
				if (GetSession == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmGetSession\n");
				}
				StartSession = (NativeMethods.StartSessionHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmStartSession"), typeof(NativeMethods.StartSessionHandler));
				if (StartSession == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmStartSession\n");
				}
				EndSession = (NativeMethods.EndSessionHanlder)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmEndSession"), typeof(NativeMethods.EndSessionHanlder));
				if (EndSession == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmEndSession\n");
				}
				ReadSharedMachineId = (NativeMethods.ReadSharedMachineIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmReadSharedMachineId"), typeof(NativeMethods.ReadSharedMachineIdHandler));
				if (ReadSharedMachineId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmReadSharedMachineId\n");
				}
				CreateNewId = (NativeMethods.CreateNewIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmCreateNewId"), typeof(NativeMethods.CreateNewIdHandler));
				if (CreateNewId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmCreateNewId\n");
				}
				WriteSharedMachineId = (NativeMethods.WriteSharedMachineIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmWriteSharedMachineId"), typeof(NativeMethods.WriteSharedMachineIdHandler));
				if (WriteSharedMachineId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmWriteSharedMachineId\n");
				}
				SetMachineId = (NativeMethods.SetMachineIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSetMachineId"), typeof(NativeMethods.SetMachineIdHandler));
				if (SetMachineId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSetMachineId\n");
				}
				WriteSharedUserId = (NativeMethods.WriteSharedUserIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmWriteSharedUserId"), typeof(NativeMethods.WriteSharedUserIdHandler));
				if (WriteSharedUserId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmWriteSharedUserId\n");
				}
				ReadSharedUserId = (NativeMethods.ReadSharedUserIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmReadSharedUserId"), typeof(NativeMethods.ReadSharedUserIdHandler));
				if (ReadSharedUserId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmReadSharedUserId\n");
				}
				GetUserId = (NativeMethods.GetUserIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmGetUserId"), typeof(NativeMethods.GetUserIdHandler));
				if (GetUserId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmGetUserId\n");
				}
				SetUserId = (NativeMethods.SetUserIdHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSetUserId"), typeof(NativeMethods.SetUserIdHandler));
				if (SetUserId == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSetUserId\n");
				}
				SetEnabled = (NativeMethods.SetEnabledHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSetEnabled"), typeof(NativeMethods.SetEnabledHandler));
				if (SetEnabled == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSetEnabled\n");
				}
				Increment = (NativeMethods.IncrementHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmIncrement"), typeof(NativeMethods.IncrementHandler));
				if (Increment == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmIncrement\n");
				}
				SetBool = (NativeMethods.SetBoolHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmSetBool"), typeof(NativeMethods.SetBoolHandler));
				if (SetBool == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmSetBool\n");
				}
				GetEnabled = (NativeMethods.GetEnabledHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmGetEnabled"), typeof(NativeMethods.GetEnabledHandler));
				if (GetEnabled == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmGetEnabled\n");
				}
				StartUpload = (NativeMethods.StartUploadHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmStartUpload"), typeof(NativeMethods.StartUploadHandler));
				if (StartUpload == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmStartUpload\n");
				}
				WaitForUploadComplete = (NativeMethods.WaitForUploadCompleteHandler)Marshal.GetDelegateForFunctionPointer(GetSqmProcAddress(sqmAPIDll, "SqmWaitForUploadComplete"), typeof(NativeMethods.WaitForUploadCompleteHandler));
				if (StartUpload == null)
				{
					throw new ASCommonSQMException("Failed to get deletgate instance for SqmWaitForUploadComplete\n");
				}
				flag = true;
			}
			catch (Exception)
			{
				if (sqmAPIDll != IntPtr.Zero)
				{
					FreeSqmLibrary();
				}
				flag = false;
			}
			return flag;
		}
	}

	internal static void FreeSqmLibrary()
	{
		lock (typeof(SQMAPI))
		{
			sqmDllReferenceCount--;
			if (sqmDllReferenceCount > 0)
			{
				return;
			}
			try
			{
				if (sqmAPIDll != IntPtr.Zero)
				{
					NativeMethods.FreeLibrary(sqmAPIDll);
				}
			}
			catch
			{
			}
			sqmAPIDll = IntPtr.Zero;
		}
	}
}
