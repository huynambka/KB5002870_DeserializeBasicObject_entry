using System.Runtime.InteropServices;
using Microsoft.Office.Web.Conversion.ViewerInterface;

namespace Microsoft.Office.TranslationServices.Parsing;

internal class Log
{
	public class Level
	{
		public static Level Verbose = (Level)1;

		public static Level Info = (Level)2;

		public static Level Warning = (Level)3;

		public static Level Error = (Level)4;
	}

	private static IServerLog _003Cbacking_store_003EServerLog;

	public static IServerLog ServerLog
	{
		get
		{
			return _003Cbacking_store_003EServerLog;
		}
		set
		{
			_003Cbacking_store_003EServerLog = value;
		}
	}

	public static void Trace(Level level, string formatString, object[] data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		_003Cbacking_store_003EServerLog.TraceTag(0u, (LogCategory)684, level, formatString, data);
	}

	public static void Trace(Level level, string message)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		object[] array = new object[0];
		_003Cbacking_store_003EServerLog.TraceTag(0u, (LogCategory)684, level, message, array);
	}

	public static void TraceTag(uint tag, Level level, string formatString, object[] data)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		_003Cbacking_store_003EServerLog.TraceTag(tag, (LogCategory)684, level, formatString, data);
	}

	public static void TraceTag(uint tag, Level level, string message)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		object[] array = new object[0];
		_003Cbacking_store_003EServerLog.TraceTag(tag, (LogCategory)684, level, message, array);
	}

	[return: MarshalAs(UnmanagedType.U1)]
	public static bool ShouldTrace(Level level)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		return _003Cbacking_store_003EServerLog.ShouldTrace((LogCategory)684, level);
	}

	public static void DebugAssert([MarshalAs(UnmanagedType.U1)] bool A_0, string A_1, object[] A_2)
	{
	}

	public static void DebugAssertTag(uint A_0, [MarshalAs(UnmanagedType.U1)] bool A_1, string A_2, object[] A_3)
	{
	}

	public static void ShipAssert([MarshalAs(UnmanagedType.U1)] bool condition, string formatString, object[] data)
	{
		_003Cbacking_store_003EServerLog.ShipAssertTag(0u, (LogCategory)684, condition, 0u, formatString, data);
	}

	public static void ShipAssertTag(uint tag, [MarshalAs(UnmanagedType.U1)] bool condition, string formatString, object[] data)
	{
		_003Cbacking_store_003EServerLog.ShipAssertTag(tag, (LogCategory)684, condition, 0u, formatString, data);
	}
}
