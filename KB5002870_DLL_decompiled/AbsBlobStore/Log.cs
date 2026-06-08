using System;
using System.Globalization;
using System.Linq;
using System.Text;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public static class Log
{
	public enum Tag
	{
		Nil,
		Memory,
		Config,
		BlobStore,
		Emulator,
		PartitionLayer,
		TransportLayer,
		Metrics,
		ContainerGroup,
		Runtime,
		AzureCloudService,
		BlobStoreUtils,
		AzureCommand,
		AbsDiagnosis,
		Host,
		Container,
		Migration,
		SiteKeyStore,
		GAPI,
		WriteBlobConsistencyCheck
	}

	public enum Level
	{
		Critical,
		Error,
		Warning,
		Info,
		Verbose,
		VerboseEx,
		Max
	}

	[Flags]
	public enum LogFlags
	{
		Nil = 0,
		LogElapsedTime = 1
	}

	public sealed class LogContext : IDisposable
	{
		private bool _disposed;

		public static LogContext Create(Guid correlationId)
		{
			if (HostServices.Singleton.StartLoggingCorrelationId(correlationId) != Guid.Empty)
			{
				return new LogContext();
			}
			return null;
		}

		private LogContext()
		{
		}

		public void Dispose()
		{
			if (!_disposed)
			{
				HostServices.Singleton.EndLoggingCorrelationId();
				_disposed = true;
			}
		}
	}

	public const int PrefixLengthToLog = 13;

	public const uint NilTagId = 0u;

	private static Tag _disabledTag;

	public static bool IsTagEnabled(Tag tag)
	{
		return tag != _disabledTag;
	}

	public static bool IsEnabled(Tag tag, Level level)
	{
		if (IsTagEnabled(tag))
		{
			return HostServices.Singleton.IsLoggingLevelEnabled(level);
		}
		return false;
	}

	public static void Write(Tag tag, Level level, string message)
	{
		WriteTag(0u, tag, level, message);
	}

	public static void WriteTag(uint tagId, Tag tag, Level level, string message)
	{
		if (!IsEnabled(tag, level))
		{
			return;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(message);
			HostServices.Singleton.WriteToLogTag(tagId, tag, level, stringBuilder.ToString());
		}
		catch (Exception)
		{
		}
	}

	public static void Write(Tag tag, Level level, string message, params int[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(0u, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((int n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagId, Tag tag, Level level, string message, params int[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(tagId, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((int n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(Tag tag, Level level, string message, params ulong[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(0u, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((ulong n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagId, Tag tag, Level level, string message, params ulong[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(tagId, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((ulong n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(Tag tag, Level level, string message, params long[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(0u, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((long n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void WriteTag(uint tagId, Tag tag, Level level, string message, params long[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(tagId, tag, level, string.Format(CultureInfo.InvariantCulture, message, args.Select((long n) => n.ToString(CultureInfo.InvariantCulture)).ToArray()));
		}
	}

	public static void Write(Tag tag, Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(0u, tag, level, string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public static void WriteTag(uint tagId, Tag tag, Level level, string message, params object[] args)
	{
		if (IsEnabled(tag, level))
		{
			WriteTag(tagId, tag, level, string.Format(CultureInfo.InvariantCulture, message, args));
		}
	}

	public static void DisableLoggingTag(Tag tag)
	{
		_disabledTag = tag;
	}

	public static void WriteConciseLog(HostRequestMetrics metrics)
	{
		HostServices.Singleton.WriteConciseLogTag(0u, metrics);
	}

	public static void WriteConciseLogTag(uint tagId, HostRequestMetrics metrics)
	{
		HostServices.Singleton.WriteConciseLogTag(tagId, metrics);
	}
}
