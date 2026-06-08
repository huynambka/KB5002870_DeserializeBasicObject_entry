using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.SharePoint.Diagnostics;

internal static class OpenHandleHelper
{
	private enum RM_APP_TYPE
	{
		RmUnknownApp = 0,
		RmMainWindow = 1,
		RmOtherWindow = 2,
		RmService = 3,
		RmExplorer = 4,
		RmConsole = 5,
		RmCritical = 1000
	}

	private enum RestartManagerErrorCodes
	{
		ERROR_SUCCESS = 0,
		ERROR_INVALID_HANDLE = 6,
		ERROR_OUTOFMEMORY = 14,
		ERROR_WRITE_FAULT = 29,
		ERROR_SEM_TIMEOUT = 121,
		ERROR_BAD_ARGUMENTS = 160,
		ERROR_MORE_DATA = 234,
		ERROR_CANCELLED = 1223
	}

	private struct RM_UNIQUE_PROCESS
	{
		public int dwProcessId;

		public System.Runtime.InteropServices.ComTypes.FILETIME ProcessStartTime;
	}

	[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
	private struct RM_PROCESS_INFO
	{
		public RM_UNIQUE_PROCESS Process;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string strAppName;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
		public string strServiceShortName;

		public RM_APP_TYPE ApplicationType;

		public uint AppStatus;

		public uint TSSessionId;

		[MarshalAs(UnmanagedType.Bool)]
		public bool bRestartable;
	}

	private const int ApplicationNameMaximumLength = 256;

	private const int ServiceNameMaximumLength = 64;

	private const int SessionKeyMaximumLength = 33;

	private const uint MaximumProcessesReturned = 4u;

	[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
	private static extern int RmStartSession(out uint pSessionHandle, int dwSessionFlags, string strSessionKey);

	[DllImport("rstrtmgr.dll")]
	private static extern int RmEndSession(uint pSessionHandle);

	[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
	private static extern int RmRegisterResources(uint pSessionHandle, uint nFiles, string[] rgsFilenames, uint nApplications, [In] RM_UNIQUE_PROCESS[] rgApplications, uint nServices, string[] rgsServiceNames);

	[DllImport("rstrtmgr.dll")]
	private static extern int RmGetList(uint dwSessionHandle, out uint pnProcInfoNeeded, ref uint pnProcInfo, [In][Out] RM_PROCESS_INFO[] rgAffectedApps, out uint lpdwRebootReasons);

	public static void LogProcessesWithHandleToFile(string file, ULSCat category, ULSTraceLevel level)
	{
		if (ULS.ShouldTrace(category, level))
		{
			bool moreData;
			List<string> processesUsingFile = GetProcessesUsingFile(file, 4u, out moreData);
			if (processesUsingFile == null)
			{
				ULS.SendTraceTag(20015131u, category, level, "Unable to detect processes using {0}", file);
			}
			else if (moreData)
			{
				ULS.SendTraceTag(20015132u, category, level, "The following processes are using {0}: {1}. This list is incomplete.", file, string.Join(", ", processesUsingFile));
			}
			else
			{
				ULS.SendTraceTag(20015133u, category, level, "The following processes are using {0}: {1}.", file, string.Join(", ", processesUsingFile));
			}
		}
	}

	private static List<string> GetProcessesUsingFile(string file, uint resultsLimit, out bool moreData)
	{
		if (file == null)
		{
			moreData = false;
			return null;
		}
		return GetProcessesUsingFiles(new string[1] { file }, resultsLimit, out moreData);
	}

	private static List<string> GetProcessesUsingFiles(string[] files, uint resultsLimit, out bool moreData)
	{
		moreData = false;
		if (files == null)
		{
			return null;
		}
		string strSessionKey = new string('\0', 33);
		int num = RmStartSession(out var pSessionHandle, 0, strSessionKey);
		if (num != 0)
		{
			ULS.SendTraceTag(20015134u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to start new RestartManager session. Failed with error code: {0}", ((RestartManagerErrorCodes)num).ToString("F"));
			return null;
		}
		try
		{
			num = RmRegisterResources(pSessionHandle, (uint)files.Length, files, 0u, null, 0u, null);
			if (num != 0)
			{
				ULS.SendTraceTag(20015135u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to register resources with RestartManager. Failed with error code: {0}", ((RestartManagerErrorCodes)num).ToString("F"));
				return null;
			}
			uint pnProcInfo = resultsLimit;
			RM_PROCESS_INFO[] array = new RM_PROCESS_INFO[pnProcInfo];
			num = RmGetList(pSessionHandle, out var _, ref pnProcInfo, array, out var _);
			if (num == 0 || num == 234)
			{
				List<string> list = new List<string>();
				for (int i = 0; i < pnProcInfo; i++)
				{
					list.Add(array[i].strAppName);
				}
				moreData = num == 234;
				return list;
			}
			ULS.SendTraceTag(20015136u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to RmGetList processes holding files: {0}, with error code {1}", string.Join(", ", files), ((RestartManagerErrorCodes)num).ToString("F"));
			return null;
		}
		finally
		{
			RmEndSession(pSessionHandle);
		}
	}
}
