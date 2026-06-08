using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace Microsoft.Office.Project.Server.Diagnostics;

[SecurityPermission(SecurityAction.Assert, UnmanagedCode = true)]
internal sealed class SQM
{
	public struct DpTimer
	{
		private uint StartTick;
	}

	public enum StreamType
	{
		Static = 1,
		Cyclic
	}

	public enum OfficeApplicationId
	{
		Unknown = 0,
		DATAKEY_sqmAppWebMontage = 77,
		DATAKEY_sqmAppWebOneNote = 80,
		DATAKEY_sqmAppWebPowerPoint = 81,
		DATAKEY_sqmAppWebWord = 82,
		DATAKEY_sqmAppWebExcel = 83,
		DATAKEY_sqmAppWebPowerPointBroadcast = 90,
		DATAKEY_sqmAppWebWordBroadcast = 160,
		DATAKEY_sqmAppWebPowerPointMobile = 181,
		DATAKEY_sqmAppWebWordMobile = 182,
		DATAKEY_sqmAppWebExcelMobile = 183,
		DATAKEY_sqmAppWebVisio = 205
	}

	private struct StreamTemplate
	{
		public uint cbSize;

		public uint maxElements;

		public bool preAllocMax;

		public ushort width;

		public StreamType type;
	}

	private static class NativeMethods
	{
		private const string _nativeDll = "Microsoft.Office.Project.Server.Native.dll";

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFEnabled();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFThrottleUser(uint officeAppId, int userSampleId);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern uint SqmGetInstalledAppBitfield();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern uint SqmGetStudyId();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmDisableSqmThisSession();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetDw(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetBool(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetBitsOr(uint dpID, uint bitsOrValue);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetIfMax(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetIfMin(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmIncrement(uint dpID, uint incValue);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmIncrementOne(uint dpID);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddToAvg(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmStartTime(ref DpTimer pst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetTime(uint dpID, ref DpTimer pst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetTimeIfMax(uint dpID, ref DpTimer pst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmSetTimeIfMin(uint dpID, ref DpTimer pst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddTimeToAvg(uint dpID, ref DpTimer pst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFSetStreamParameters(uint dpID, ref StreamTemplate psst);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddToStreamDw(uint dpID, uint value);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddToStreamDwDw(uint dpID, uint value1, uint value2);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddToStreamDwDwDw(uint dpID, uint value1, uint value2, uint value3);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmAddToStreamRg(uint dpID, uint[] values, uint cValues);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFGetCvrFileWz(StringBuilder cvrFilename, uint cwchSqmCvrFile);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFFilesToUpload();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmUploadAllFiles();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern void SqmDeleteSqmDataFiles();

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmFMakeDPCvrOnly(uint dpID);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile);

		[DllImport("Microsoft.Office.Project.Server.Native.dll", CharSet = CharSet.Unicode)]
		public static extern bool SqmMinimalRegister(StringBuilder wzRegTree, uint cwchRegTree, StringBuilder wzFilePath, uint cwchFilePath, StringBuilder wzHttpAgent, uint cwchHttpAgent);
	}

	public const uint StreamDefaultMax = 0u;

	public const uint StreamCVROnlyMax1 = 8192u;

	public const uint StreamCVROnlyMax2 = 4096u;

	public const uint StreamCVROnlyMax3 = 4096u;

	private SQM()
	{
	}

	static SQM()
	{
		ULS.SendTraceTag(1634820718u, ULSCat.msoulscat_Unknown, ULSTraceLevel.Verbose, "Initializing managed SQM");
	}

	public static bool IsSqmEnabled()
	{
		return NativeMethods.SqmFEnabled();
	}

	public static bool IsSqmThrottled(uint officeAppId, int userSampleId)
	{
		return NativeMethods.SqmFThrottleUser(officeAppId, userSampleId);
	}

	public static uint GetStudyId()
	{
		return NativeMethods.SqmGetStudyId();
	}

	public static uint GetInstalledAppBitfield()
	{
		return NativeMethods.SqmGetInstalledAppBitfield();
	}

	public static void DisableSqmThisSession()
	{
		NativeMethods.SqmDisableSqmThisSession();
	}

	public static void SetDpValue(SQMDP dpID, uint value)
	{
		NativeMethods.SqmSetDw((uint)dpID, value);
	}

	public static void SetDpBool(SQMDP dpID, bool value)
	{
		if (value)
		{
			NativeMethods.SqmSetBool((uint)dpID, 1u);
		}
		else
		{
			NativeMethods.SqmSetBool((uint)dpID, 0u);
		}
	}

	public static void SetDpBitsOr(SQMDP dpID, uint bitsOrValue)
	{
		NativeMethods.SqmSetBitsOr((uint)dpID, bitsOrValue);
	}

	public static void SetDpIfMax(SQMDP dpID, uint value)
	{
		NativeMethods.SqmSetIfMax((uint)dpID, value);
	}

	public static void SetDpIfMin(SQMDP dpID, uint value)
	{
		NativeMethods.SqmSetIfMin((uint)dpID, value);
	}

	public static void DpIncrement(SQMDP dpID, uint incValue)
	{
		NativeMethods.SqmIncrement((uint)dpID, incValue);
	}

	public static void DpIncrementOne(SQMDP dpID)
	{
		NativeMethods.SqmIncrementOne((uint)dpID);
	}

	public static void AddToAvgDp(SQMDP dpID, uint value)
	{
		NativeMethods.SqmAddToAvg((uint)dpID, value);
	}

	public static void StartTimer(ref DpTimer timer)
	{
		NativeMethods.SqmStartTime(ref timer);
	}

	public static void DpSetTime(SQMDP dpID, ref DpTimer timer)
	{
		NativeMethods.SqmSetTime((uint)dpID, ref timer);
	}

	public static void DpSetTimeIfMax(SQMDP dpID, ref DpTimer timer)
	{
		NativeMethods.SqmSetTimeIfMax((uint)dpID, ref timer);
	}

	public static void DpSetTimeIfMin(SQMDP dpID, ref DpTimer timer)
	{
		NativeMethods.SqmSetTimeIfMin((uint)dpID, ref timer);
	}

	public static void SqmAddTimeToAvg(SQMDP dpID, ref DpTimer timer)
	{
		NativeMethods.SqmAddTimeToAvg((uint)dpID, ref timer);
	}

	public static bool SetStreamParameters(SQMDP dpID, uint maxElements, bool preAllocMax, ushort width, StreamType type)
	{
		StreamTemplate psst = default(StreamTemplate);
		psst.cbSize = (uint)Marshal.SizeOf(typeof(StreamTemplate));
		psst.maxElements = maxElements;
		psst.preAllocMax = preAllocMax;
		psst.width = width;
		psst.type = type;
		return NativeMethods.SqmFSetStreamParameters((uint)dpID, ref psst);
	}

	public static void AddTo1WideStream(SQMDP dpID, uint value)
	{
		NativeMethods.SqmAddToStreamDw((uint)dpID, value);
	}

	public static void AddTo2WideStream(SQMDP dpID, uint value1, uint value2)
	{
		NativeMethods.SqmAddToStreamDwDw((uint)dpID, value1, value2);
	}

	public static void AddTo3WideStream(SQMDP dpID, uint value1, uint value2, uint value3)
	{
		NativeMethods.SqmAddToStreamDwDwDw((uint)dpID, value1, value2, value3);
	}

	public static void AddToStream(SQMDP dpID, ref uint[] values)
	{
		NativeMethods.SqmAddToStreamRg((uint)dpID, values, (uint)values.Length);
	}

	public static bool GetCvrFile(StringBuilder cvrFilename)
	{
		cvrFilename.EnsureCapacity(256);
		return NativeMethods.SqmFGetCvrFileWz(cvrFilename, (uint)cvrFilename.Capacity);
	}

	public static bool AreThereFilesToUpload()
	{
		return NativeMethods.SqmFFilesToUpload();
	}

	public static void UploadAllFiles()
	{
		NativeMethods.SqmUploadAllFiles();
	}

	public static void DeleteSqmDataFiles()
	{
		NativeMethods.SqmDeleteSqmDataFiles();
	}

	public static bool MakeDPCvrOnly(SQMDP dpID)
	{
		return NativeMethods.SqmFMakeDPCvrOnly((uint)dpID);
	}

	[SecurityPermission(SecurityAction.Demand)]
	public static int SqmWriteDatafileFromBuffer(byte[] pbDatafile, uint cbDatafile)
	{
		return NativeMethods.SqmWriteDatafileFromBuffer(pbDatafile, cbDatafile);
	}

	[SecurityPermission(SecurityAction.Demand)]
	public static bool SqmMinimalRegister(StringBuilder wzRegTree, uint cwchRegTree, StringBuilder wzFilePath, uint cwchFilePath, StringBuilder wzHttpAgent, uint cwchHttpAgent)
	{
		return NativeMethods.SqmMinimalRegister(wzRegTree, cwchRegTree, wzFilePath, cwchFilePath, wzHttpAgent, cwchHttpAgent);
	}
}
