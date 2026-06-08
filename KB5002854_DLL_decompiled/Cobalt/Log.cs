using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Cobalt;

public static class Log
{
	[AutoRandomEnum]
	public enum Level : uint
	{
		Always,
		Critical,
		Error,
		Warning,
		Info,
		Verbose,
		VerboseEx,
		Max
	}

	[Flags]
	public enum LogFlags : uint
	{
		Nil = 0u,
		LogElapsedTime = 1u
	}

	public const uint NilTagId = 0u;

	public static bool IsEnabled(ComponentId tag, Level level)
	{
		return GlobalLogWriter.Singleton.IsEnabled(tag, level);
	}

	public static void Write(ComponentId tag, Level level, string message)
	{
		GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level), message);
	}

	public static void WriteTag(uint tagid, ComponentId tag, Level level, string message)
	{
		GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), message);
	}

	public static void Write(ComponentId tag, Level level, string message, params int[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level), string.Format(CultureInfo.InvariantCulture, message, args.Select((int n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagid, ComponentId tag, Level level, string message, params int[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), string.Format(CultureInfo.InvariantCulture, message, args.Select((int n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(ComponentId tag, Level level, string message, params ulong[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level), string.Format(CultureInfo.InvariantCulture, message, args.Select((ulong n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagid, ComponentId tag, Level level, string message, params ulong[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), string.Format(CultureInfo.InvariantCulture, message, args.Select((ulong n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(ComponentId tag, Level level, string message, params long[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level), string.Format(CultureInfo.InvariantCulture, message, args.Select((long n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagid, ComponentId tag, Level level, string message, params long[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), string.Format(CultureInfo.InvariantCulture, message, args.Select((long n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(ComponentId tag, Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level), string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public static void WriteTag(uint tagid, ComponentId tag, Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public static void WriteWithTagPassedThrough(uint tagid, ComponentId tag, Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteMessage(new LogParams(tag, level, tagid), string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public static void Write(ComponentId tag, Exception exception, Level level = Level.Critical, bool logStackTrace = false, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteException(new LogParams(tag, level), exception, logStackTrace, memberName, sourceFilePath, sourceLineNumber);
		}
	}

	public static void WriteTag(uint tagid, ComponentId tag, Exception exception, Level level = Level.Critical, bool logStackTrace = false, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteException(new LogParams(tag, level), exception, logStackTrace, memberName, sourceFilePath, sourceLineNumber);
		}
	}

	public static void WriteCollection<T>(ComponentId tag, Level level, string summaryMessage, IEnumerable<T> collection, Func<T, string> selector = null, bool ignoreEmpty = false)
	{
		if (IsEnabled(tag, level) && (!ignoreEmpty || collection.Any()))
		{
			GlobalLogWriter.Singleton.WriteCollection(new LogParams(tag, level), summaryMessage, collection, selector);
		}
	}

	public static void WriteObject(ComponentId tag, Level level, string summaryMessage, object obj)
	{
		if (IsEnabled(tag, level))
		{
			GlobalLogWriter.Singleton.WriteObject(new LogParams(tag, level), summaryMessage, obj);
		}
	}
}
