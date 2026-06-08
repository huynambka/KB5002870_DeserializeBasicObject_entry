using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.TranslationServices.MachineTranslation;

internal class Log
{
	public class Level
	{
		public static ULSTraceLevel Verbose = ULSTraceLevel.Verbose;

		public static ULSTraceLevel Info = ULSTraceLevel.Medium;

		public static ULSTraceLevel Warning = ULSTraceLevel.Monitorable;

		public static ULSTraceLevel Error = ULSTraceLevel.Unexpected;
	}

	public class Category
	{
		public static ULSCatBase DocumentParsing = ULSCat.msoulscat_TranslationServices_DocumentParsing;

		public static ULSCatBase MachineTranslation = ULSCat.msoulscat_TranslationServices_MachineTranslation;
	}

	public static void Trace(ULSCatBase category, ULSTraceLevel level, string formatString, object[] data)
	{
		ULS.SendTraceTag(0u, category, level, formatString, data);
	}

	public static void Trace(ULSCatBase category, ULSTraceLevel level, string message)
	{
		ULS.SendTraceTag(0u, category, level, message);
	}

	public static void TraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string formatString, object[] data)
	{
		ULS.SendTraceTag(tag, category, level, formatString, data);
	}

	public static void TraceTag(uint tag, ULSCatBase category, ULSTraceLevel level, string message)
	{
		ULS.SendTraceTag(tag, category, level, message);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ShouldTrace(ULSCatBase category, ULSTraceLevel level)
	{
		return ULS.ShouldTrace(category, level);
	}

	public static void DebugAssert(ULSCatBase A_0, [MarshalAs(UnmanagedType.U1)] bool A_1, string A_2, object[] A_3)
	{
	}

	public static void DebugAssertTag(uint A_0, ULSCatBase A_1, [MarshalAs(UnmanagedType.U1)] bool A_2, string A_3, object[] A_4)
	{
	}

	public static void ShipAssert(ULSCatBase category, [MarshalAs(UnmanagedType.U1)] bool condition, string formatString, object[] data)
	{
		ULS.ShipAssertTag(0u, category, condition, formatString, data);
	}

	public static void ShipAssertTag(uint tag, ULSCatBase category, [MarshalAs(UnmanagedType.U1)] bool condition, string formatString, object[] data)
	{
		ULS.ShipAssertTag(tag, category, condition, formatString, data);
	}

	public static void CorrelationStart(Guid guid)
	{
		ULS.CorrelationStart(guid);
	}

	public static void CorrelationEnd()
	{
		ULS.CorrelationEnd();
	}

	public static Guid CorrelationGet()
	{
		return ULS.CorrelationGet();
	}
}
