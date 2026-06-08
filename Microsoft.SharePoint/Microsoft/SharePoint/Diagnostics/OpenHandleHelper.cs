using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02001988 RID: 6536
	internal static class OpenHandleHelper
	{
		// Token: 0x06010880 RID: 67712
		[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
		private static extern int RmStartSession(out uint pSessionHandle, int dwSessionFlags, string strSessionKey);

		// Token: 0x06010881 RID: 67713
		[DllImport("rstrtmgr.dll")]
		private static extern int RmEndSession(uint pSessionHandle);

		// Token: 0x06010882 RID: 67714
		[DllImport("rstrtmgr.dll", CharSet = CharSet.Unicode)]
		private static extern int RmRegisterResources(uint pSessionHandle, uint nFiles, string[] rgsFilenames, uint nApplications, [In] OpenHandleHelper.RM_UNIQUE_PROCESS[] rgApplications, uint nServices, string[] rgsServiceNames);

		// Token: 0x06010883 RID: 67715
		[DllImport("rstrtmgr.dll")]
		private static extern int RmGetList(uint dwSessionHandle, out uint pnProcInfoNeeded, ref uint pnProcInfo, [In] [Out] OpenHandleHelper.RM_PROCESS_INFO[] rgAffectedApps, out uint lpdwRebootReasons);

		// Token: 0x06010884 RID: 67716 RVA: 0x00657DF8 File Offset: 0x00655FF8
		public static void LogProcessesWithHandleToFile(string file, ULSCat category, ULSTraceLevel level)
		{
			if (!ULS.ShouldTrace(category, level))
			{
				return;
			}
			bool flag;
			List<string> processesUsingFile = OpenHandleHelper.GetProcessesUsingFile(file, 4U, out flag);
			if (processesUsingFile == null)
			{
				ULS.SendTraceTag(20015131U, category, level, "Unable to detect processes using {0}", new object[] { file });
				return;
			}
			if (flag)
			{
				ULS.SendTraceTag(20015132U, category, level, "The following processes are using {0}: {1}. This list is incomplete.", new object[]
				{
					file,
					string.Join(", ", processesUsingFile)
				});
				return;
			}
			ULS.SendTraceTag(20015133U, category, level, "The following processes are using {0}: {1}.", new object[]
			{
				file,
				string.Join(", ", processesUsingFile)
			});
		}

		// Token: 0x06010885 RID: 67717 RVA: 0x00657E98 File Offset: 0x00656098
		private static List<string> GetProcessesUsingFile(string file, uint resultsLimit, out bool moreData)
		{
			if (file == null)
			{
				moreData = false;
				return null;
			}
			return OpenHandleHelper.GetProcessesUsingFiles(new string[] { file }, resultsLimit, out moreData);
		}

		// Token: 0x06010886 RID: 67718 RVA: 0x00657EC0 File Offset: 0x006560C0
		private static List<string> GetProcessesUsingFiles(string[] files, uint resultsLimit, out bool moreData)
		{
			moreData = false;
			if (files == null)
			{
				return null;
			}
			string text = new string('\0', 33);
			uint num2;
			int num = OpenHandleHelper.RmStartSession(out num2, 0, text);
			if (num != 0)
			{
				ULS.SendTraceTag(20015134U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to start new RestartManager session. Failed with error code: {0}", new object[] { ((OpenHandleHelper.RestartManagerErrorCodes)num).ToString("F") });
				return null;
			}
			List<string> list;
			try
			{
				num = OpenHandleHelper.RmRegisterResources(num2, (uint)files.Length, files, 0U, null, 0U, null);
				if (num != 0)
				{
					ULS.SendTraceTag(20015135U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Unable to register resources with RestartManager. Failed with error code: {0}", new object[] { ((OpenHandleHelper.RestartManagerErrorCodes)num).ToString("F") });
					list = null;
				}
				else
				{
					uint num3 = resultsLimit;
					OpenHandleHelper.RM_PROCESS_INFO[] array = new OpenHandleHelper.RM_PROCESS_INFO[num3];
					uint num4;
					uint num5;
					num = OpenHandleHelper.RmGetList(num2, out num4, ref num3, array, out num5);
					if (num == 0 || num == 234)
					{
						List<string> list2 = new List<string>();
						int num6 = 0;
						while ((long)num6 < (long)((ulong)num3))
						{
							list2.Add(array[num6].strAppName);
							num6++;
						}
						moreData = num == 234;
						list = list2;
					}
					else
					{
						ULS.SendTraceTag(20015136U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to RmGetList processes holding files: {0}, with error code {1}", new object[]
						{
							string.Join(", ", files),
							((OpenHandleHelper.RestartManagerErrorCodes)num).ToString("F")
						});
						list = null;
					}
				}
			}
			finally
			{
				OpenHandleHelper.RmEndSession(num2);
			}
			return list;
		}

		// Token: 0x0400A902 RID: 43266
		private const int ApplicationNameMaximumLength = 256;

		// Token: 0x0400A903 RID: 43267
		private const int ServiceNameMaximumLength = 64;

		// Token: 0x0400A904 RID: 43268
		private const int SessionKeyMaximumLength = 33;

		// Token: 0x0400A905 RID: 43269
		private const uint MaximumProcessesReturned = 4U;

		// Token: 0x02001989 RID: 6537
		private enum RM_APP_TYPE
		{
			// Token: 0x0400A907 RID: 43271
			RmUnknownApp,
			// Token: 0x0400A908 RID: 43272
			RmMainWindow,
			// Token: 0x0400A909 RID: 43273
			RmOtherWindow,
			// Token: 0x0400A90A RID: 43274
			RmService,
			// Token: 0x0400A90B RID: 43275
			RmExplorer,
			// Token: 0x0400A90C RID: 43276
			RmConsole,
			// Token: 0x0400A90D RID: 43277
			RmCritical = 1000
		}

		// Token: 0x0200198A RID: 6538
		private enum RestartManagerErrorCodes
		{
			// Token: 0x0400A90F RID: 43279
			ERROR_SUCCESS,
			// Token: 0x0400A910 RID: 43280
			ERROR_INVALID_HANDLE = 6,
			// Token: 0x0400A911 RID: 43281
			ERROR_OUTOFMEMORY = 14,
			// Token: 0x0400A912 RID: 43282
			ERROR_WRITE_FAULT = 29,
			// Token: 0x0400A913 RID: 43283
			ERROR_SEM_TIMEOUT = 121,
			// Token: 0x0400A914 RID: 43284
			ERROR_BAD_ARGUMENTS = 160,
			// Token: 0x0400A915 RID: 43285
			ERROR_MORE_DATA = 234,
			// Token: 0x0400A916 RID: 43286
			ERROR_CANCELLED = 1223
		}

		// Token: 0x0200198B RID: 6539
		private struct RM_UNIQUE_PROCESS
		{
			// Token: 0x0400A917 RID: 43287
			public int dwProcessId;

			// Token: 0x0400A918 RID: 43288
			public global::System.Runtime.InteropServices.ComTypes.FILETIME ProcessStartTime;
		}

		// Token: 0x0200198C RID: 6540
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		private struct RM_PROCESS_INFO
		{
			// Token: 0x0400A919 RID: 43289
			public OpenHandleHelper.RM_UNIQUE_PROCESS Process;

			// Token: 0x0400A91A RID: 43290
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string strAppName;

			// Token: 0x0400A91B RID: 43291
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
			public string strServiceShortName;

			// Token: 0x0400A91C RID: 43292
			public OpenHandleHelper.RM_APP_TYPE ApplicationType;

			// Token: 0x0400A91D RID: 43293
			public uint AppStatus;

			// Token: 0x0400A91E RID: 43294
			public uint TSSessionId;

			// Token: 0x0400A91F RID: 43295
			[MarshalAs(UnmanagedType.Bool)]
			public bool bRestartable;
		}
	}
}
