using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002C4C RID: 11340
	[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
	internal sealed class SQM
	{
		// Token: 0x0601B4BF RID: 111807 RVA: 0x00961C6E File Offset: 0x0095FE6E
		private SQM()
		{
		}

		// Token: 0x0601B4C0 RID: 111808 RVA: 0x00961C76 File Offset: 0x0095FE76
		static SQM()
		{
			ULS.SendTraceTag(1634820718U, ULSCat.msoulscat_Unknown, ULSTraceLevel.Verbose, "Initializing managed SQM");
		}

		// Token: 0x0601B4C1 RID: 111809 RVA: 0x00961C8E File Offset: 0x0095FE8E
		public static bool IsSqmEnabled()
		{
			return SQM.NativeMethods.SqmFEnabled();
		}

		// Token: 0x0601B4C2 RID: 111810 RVA: 0x00961C95 File Offset: 0x0095FE95
		public static bool IsSqmThrottled(uint officeAppId, int userSampleId)
		{
			return SQM.NativeMethods.SqmFThrottleUser(officeAppId, userSampleId);
		}

		// Token: 0x0601B4C3 RID: 111811 RVA: 0x00961C9E File Offset: 0x0095FE9E
		public static uint GetStudyId()
		{
			return SQM.NativeMethods.SqmGetStudyId();
		}

		// Token: 0x0601B4C4 RID: 111812 RVA: 0x00961CA5 File Offset: 0x0095FEA5
		public static uint GetInstalledAppBitfield()
		{
			return SQM.NativeMethods.SqmGetInstalledAppBitfield();
		}

		// Token: 0x0601B4C5 RID: 111813 RVA: 0x00961CAC File Offset: 0x0095FEAC
		public static void DisableSqmThisSession()
		{
			SQM.NativeMethods.SqmDisableSqmThisSession();
		}

		// Token: 0x0601B4C6 RID: 111814 RVA: 0x00961CB3 File Offset: 0x0095FEB3
		public static void SetDpValue(SQMDP dpID, uint value)
		{
			SQM.NativeMethods.SqmSetDw((uint)dpID, value);
		}

		// Token: 0x0601B4C7 RID: 111815 RVA: 0x00961CBC File Offset: 0x0095FEBC
		public static void SetDpBool(SQMDP dpID, bool value)
		{
			if (value)
			{
				SQM.NativeMethods.SqmSetBool((uint)dpID, 1U);
				return;
			}
			SQM.NativeMethods.SqmSetBool((uint)dpID, 0U);
		}

		// Token: 0x0601B4C8 RID: 111816 RVA: 0x00961CD0 File Offset: 0x0095FED0
		public static void SetDpBitsOr(SQMDP dpID, uint bitsOrValue)
		{
			SQM.NativeMethods.SqmSetBitsOr((uint)dpID, bitsOrValue);
		}

		// Token: 0x0601B4C9 RID: 111817 RVA: 0x00961CD9 File Offset: 0x0095FED9
		public static void SetDpIfMax(SQMDP dpID, uint value)
		{
			SQM.NativeMethods.SqmSetIfMax((uint)dpID, value);
		}

		// Token: 0x0601B4CA RID: 111818 RVA: 0x00961CE2 File Offset: 0x0095FEE2
		public static void SetDpIfMin(SQMDP dpID, uint value)
		{
			SQM.NativeMethods.SqmSetIfMin((uint)dpID, value);
		}

		// Token: 0x0601B4CB RID: 111819 RVA: 0x00961CEB File Offset: 0x0095FEEB
		public static void DpIncrement(SQMDP dpID, uint incValue)
		{
			SQM.NativeMethods.SqmIncrement((uint)dpID, incValue);
		}

		// Token: 0x0601B4CC RID: 111820 RVA: 0x00961CF4 File Offset: 0x0095FEF4
		public static void DpIncrementOne(SQMDP dpID)
		{
			SQM.NativeMethods.SqmIncrementOne((uint)dpID);
		}

		// Token: 0x0601B4CD RID: 111821 RVA: 0x00961CFC File Offset: 0x0095FEFC
		public static void AddToAvgDp(SQMDP dpID, uint value)
		{
			SQM.NativeMethods.SqmAddToAvg((uint)dpID, value);
		}

		// Token: 0x0601B4CE RID: 111822 RVA: 0x00961D05 File Offset: 0x0095FF05
		public static void StartTimer(ref SQM.DpTimer timer)
		{
			SQM.NativeMethods.SqmStartTime(ref timer);
		}

		// Token: 0x0601B4CF RID: 111823 RVA: 0x00961D0D File Offset: 0x0095FF0D
		public static void DpSetTime(SQMDP dpID, ref SQM.DpTimer timer)
		{
			SQM.NativeMethods.SqmSetTime((uint)dpID, ref timer);
		}

		// Token: 0x0601B4D0 RID: 111824 RVA: 0x00961D16 File Offset: 0x0095FF16
		public static void DpSetTimeIfMax(SQMDP dpID, ref SQM.DpTimer timer)
		{
			SQM.NativeMethods.SqmSetTimeIfMax((uint)dpID, ref timer);
		}

		// Token: 0x0601B4D1 RID: 111825 RVA: 0x00961D1F File Offset: 0x0095FF1F
		public static void DpSetTimeIfMin(SQMDP dpID, ref SQM.DpTimer timer)
		{
			SQM.NativeMethods.SqmSetTimeIfMin((uint)dpID, ref timer);
		}

		// Token: 0x0601B4D2 RID: 111826 RVA: 0x00961D28 File Offset: 0x0095FF28
		public static void SqmAddTimeToAvg(SQMDP dpID, ref SQM.DpTimer timer)
		{
			SQM.NativeMethods.SqmAddTimeToAvg((uint)dpID, ref timer);
		}

		// Token: 0x0601B4D3 RID: 111827 RVA: 0x00961D34 File Offset: 0x0095FF34
		public static bool SetStreamParameters(SQMDP dpID, uint maxElements, bool preAllocMax, ushort width, SQM.StreamType type)
		{
			SQM.StreamTemplate streamTemplate;
			streamTemplate.cbSize = (uint)Marshal.SizeOf(typeof(SQM.StreamTemplate));
			streamTemplate.maxElements = maxElements;
			streamTemplate.preAllocMax = preAllocMax;
			streamTemplate.width = width;
			streamTemplate.type = type;
			return SQM.NativeMethods.SqmFSetStreamParameters((uint)dpID, ref streamTemplate);
		}

		// Token: 0x0601B4D4 RID: 111828 RVA: 0x00961D80 File Offset: 0x0095FF80
		public static void AddTo1WideStream(SQMDP dpID, uint value)
		{
			SQM.NativeMethods.SqmAddToStreamDw((uint)dpID, value);
		}

		// Token: 0x0601B4D5 RID: 111829 RVA: 0x00961D89 File Offset: 0x0095FF89
		public static void AddTo2WideStream(SQMDP dpID, uint value1, uint value2)
		{
			SQM.NativeMethods.SqmAddToStreamDwDw((uint)dpID, value1, value2);
		}

		// Token: 0x0601B4D6 RID: 111830 RVA: 0x00961D93 File Offset: 0x0095FF93
		public static void AddTo3WideStream(SQMDP dpID, uint value1, uint value2, uint value3)
		{
			SQM.NativeMethods.SqmAddToStreamDwDwDw((uint)dpID, value1, value2, value3);
		}

		// Token: 0x0601B4D7 RID: 111831 RVA: 0x00961D9E File Offset: 0x0095FF9E
		public static void AddToStream(SQMDP dpID, ref uint[] values)
		{
			SQM.NativeMethods.SqmAddToStreamRg((uint)dpID, values, (uint)values.Length);
		}

		// Token: 0x0601B4D8 RID: 111832 RVA: 0x00961DAC File Offset: 0x0095FFAC
		public static bool GetCvrFile(StringBuilder cvrFilename)
		{
			cvrFilename.EnsureCapacity(256);
			return SQM.NativeMethods.SqmFGetCvrFileWz(cvrFilename, (uint)cvrFilename.Capacity);
		}

		// Token: 0x0601B4D9 RID: 111833 RVA: 0x00961DC6 File Offset: 0x0095FFC6
		public static bool AreThereFilesToUpload()
		{
			return SQM.NativeMethods.SqmFFilesToUpload();
		}

		// Token: 0x0601B4DA RID: 111834 RVA: 0x00961DCD File Offset: 0x0095FFCD
		public static void UploadAllFiles()
		{
			SQM.NativeMethods.SqmUploadAllFiles();
		}

		// Token: 0x0601B4DB RID: 111835 RVA: 0x00961DD4 File Offset: 0x0095FFD4
		public static void DeleteSqmDataFiles()
		{
			SQM.NativeMethods.SqmDeleteSqmDataFiles();
		}

		// Token: 0x0601B4DC RID: 111836 RVA: 0x00961DDB File Offset: 0x0095FFDB
		public static bool MakeDPCvrOnly(SQMDP dpID)
		{
			return SQM.NativeMethods.SqmFMakeDPCvrOnly((uint)dpID);
		}

		// Token: 0x0601B4DD RID: 111837 RVA: 0x00961DE3 File Offset: 0x0095FFE3
		[SecurityPermission(SecurityAction.Demand)]
		public static int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile)
		{
			return SQM.NativeMethods.SqmWriteDatafileFromBuffer(pbDatafile, cbDatafile);
		}

		// Token: 0x0601B4DE RID: 111838 RVA: 0x00961DEC File Offset: 0x0095FFEC
		[SecurityPermission(SecurityAction.Demand)]
		public static bool SqmMinimalRegister(StringBuilder wzRegTree, uint cwchRegTree, StringBuilder wzFilePath, uint cwchFilePath, StringBuilder wzHttpAgent, uint cwchHttpAgent)
		{
			return SQM.NativeMethods.SqmMinimalRegister(wzRegTree, cwchRegTree, wzFilePath, cwchFilePath, wzHttpAgent, cwchHttpAgent);
		}

		// Token: 0x04014BFE RID: 84990
		public const uint StreamDefaultMax = 0U;

		// Token: 0x04014BFF RID: 84991
		public const uint StreamCVROnlyMax1 = 8192U;

		// Token: 0x04014C00 RID: 84992
		public const uint StreamCVROnlyMax2 = 4096U;

		// Token: 0x04014C01 RID: 84993
		public const uint StreamCVROnlyMax3 = 4096U;

		// Token: 0x02002C4D RID: 11341
		public struct DpTimer
		{
			// Token: 0x04014C02 RID: 84994
			private uint StartTick;
		}

		// Token: 0x02002C4E RID: 11342
		public enum StreamType
		{
			// Token: 0x04014C04 RID: 84996
			Static = 1,
			// Token: 0x04014C05 RID: 84997
			Cyclic
		}

		// Token: 0x02002C4F RID: 11343
		public enum OfficeApplicationId
		{
			// Token: 0x04014C07 RID: 84999
			Unknown,
			// Token: 0x04014C08 RID: 85000
			DATAKEY_sqmAppWebMontage = 77,
			// Token: 0x04014C09 RID: 85001
			DATAKEY_sqmAppWebOneNote = 80,
			// Token: 0x04014C0A RID: 85002
			DATAKEY_sqmAppWebPowerPoint,
			// Token: 0x04014C0B RID: 85003
			DATAKEY_sqmAppWebWord,
			// Token: 0x04014C0C RID: 85004
			DATAKEY_sqmAppWebExcel,
			// Token: 0x04014C0D RID: 85005
			DATAKEY_sqmAppWebPowerPointBroadcast = 90,
			// Token: 0x04014C0E RID: 85006
			DATAKEY_sqmAppWebWordBroadcast = 160,
			// Token: 0x04014C0F RID: 85007
			DATAKEY_sqmAppWebPowerPointMobile = 181,
			// Token: 0x04014C10 RID: 85008
			DATAKEY_sqmAppWebWordMobile,
			// Token: 0x04014C11 RID: 85009
			DATAKEY_sqmAppWebExcelMobile,
			// Token: 0x04014C12 RID: 85010
			DATAKEY_sqmAppWebVisio = 205
		}

		// Token: 0x02002C50 RID: 11344
		private struct StreamTemplate
		{
			// Token: 0x04014C13 RID: 85011
			public uint cbSize;

			// Token: 0x04014C14 RID: 85012
			public uint maxElements;

			// Token: 0x04014C15 RID: 85013
			public bool preAllocMax;

			// Token: 0x04014C16 RID: 85014
			public ushort width;

			// Token: 0x04014C17 RID: 85015
			public SQM.StreamType type;
		}

		// Token: 0x02002C51 RID: 11345
		private static class NativeMethods
		{
			// Token: 0x0601B4DF RID: 111839
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFEnabled();

			// Token: 0x0601B4E0 RID: 111840
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFThrottleUser(uint officeAppId, int userSampleId);

			// Token: 0x0601B4E1 RID: 111841
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern uint SqmGetInstalledAppBitfield();

			// Token: 0x0601B4E2 RID: 111842
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern uint SqmGetStudyId();

			// Token: 0x0601B4E3 RID: 111843
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmDisableSqmThisSession();

			// Token: 0x0601B4E4 RID: 111844
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetDw(uint dpID, uint value);

			// Token: 0x0601B4E5 RID: 111845
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetBool(uint dpID, uint value);

			// Token: 0x0601B4E6 RID: 111846
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetBitsOr(uint dpID, uint bitsOrValue);

			// Token: 0x0601B4E7 RID: 111847
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetIfMax(uint dpID, uint value);

			// Token: 0x0601B4E8 RID: 111848
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetIfMin(uint dpID, uint value);

			// Token: 0x0601B4E9 RID: 111849
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmIncrement(uint dpID, uint incValue);

			// Token: 0x0601B4EA RID: 111850
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmIncrementOne(uint dpID);

			// Token: 0x0601B4EB RID: 111851
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddToAvg(uint dpID, uint value);

			// Token: 0x0601B4EC RID: 111852
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmStartTime(ref SQM.DpTimer pst);

			// Token: 0x0601B4ED RID: 111853
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetTime(uint dpID, ref SQM.DpTimer pst);

			// Token: 0x0601B4EE RID: 111854
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetTimeIfMax(uint dpID, ref SQM.DpTimer pst);

			// Token: 0x0601B4EF RID: 111855
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmSetTimeIfMin(uint dpID, ref SQM.DpTimer pst);

			// Token: 0x0601B4F0 RID: 111856
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddTimeToAvg(uint dpID, ref SQM.DpTimer pst);

			// Token: 0x0601B4F1 RID: 111857
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFSetStreamParameters(uint dpID, ref SQM.StreamTemplate psst);

			// Token: 0x0601B4F2 RID: 111858
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddToStreamDw(uint dpID, uint value);

			// Token: 0x0601B4F3 RID: 111859
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddToStreamDwDw(uint dpID, uint value1, uint value2);

			// Token: 0x0601B4F4 RID: 111860
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddToStreamDwDwDw(uint dpID, uint value1, uint value2, uint value3);

			// Token: 0x0601B4F5 RID: 111861
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmAddToStreamRg(uint dpID, uint[] values, uint cValues);

			// Token: 0x0601B4F6 RID: 111862
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFGetCvrFileWz(StringBuilder cvrFilename, uint cwchSqmCvrFile);

			// Token: 0x0601B4F7 RID: 111863
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFFilesToUpload();

			// Token: 0x0601B4F8 RID: 111864
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmUploadAllFiles();

			// Token: 0x0601B4F9 RID: 111865
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern void SqmDeleteSqmDataFiles();

			// Token: 0x0601B4FA RID: 111866
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmFMakeDPCvrOnly(uint dpID);

			// Token: 0x0601B4FB RID: 111867
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile);

			// Token: 0x0601B4FC RID: 111868
			[DllImport("onetnative.dll", CharSet = CharSet.Unicode)]
			public static extern bool SqmMinimalRegister(StringBuilder wzRegTree, uint cwchRegTree, StringBuilder wzFilePath, uint cwchFilePath, StringBuilder wzHttpAgent, uint cwchHttpAgent);

			// Token: 0x04014C18 RID: 85016
			private const string _nativeDll = "onetnative.dll";
		}
	}
}
