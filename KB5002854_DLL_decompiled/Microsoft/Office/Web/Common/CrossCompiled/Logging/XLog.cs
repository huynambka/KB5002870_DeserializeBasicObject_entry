using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.Office.Web.Common.CrossCompiled.Logging;

public class XLog
{
	private readonly Dictionary<XLogLevel, Log.Level> _logLevelMapping = new Dictionary<XLogLevel, Log.Level>
	{
		{
			XLogLevel.Error,
			Log.Level.Error
		},
		{
			XLogLevel.Warning,
			Log.Level.Warning
		},
		{
			XLogLevel.Info,
			Log.Level.Info
		},
		{
			XLogLevel.Verbose,
			Log.Level.Verbose
		},
		{
			XLogLevel.Spam,
			Log.Level.Spam
		}
	};

	private readonly Dictionary<XLogCategory, LogCategory> _logCategoryMapping = new Dictionary<XLogCategory, LogCategory>
	{
		{
			XLogCategory.WordMerge,
			(LogCategory)798
		},
		{
			XLogCategory.RevisionDiffer,
			(LogCategory)807
		},
		{
			XLogCategory.WordCoauth,
			(LogCategory)795
		},
		{
			XLogCategory.NodeLogger,
			(LogCategory)827
		},
		{
			XLogCategory.MsospError,
			(LogCategory)387
		},
		{
			XLogCategory.UpdateHints,
			(LogCategory)899
		},
		{
			XLogCategory.Box4Crash,
			(LogCategory)820
		},
		{
			XLogCategory.Box4General,
			(LogCategory)821
		}
	};

	private static Lazy<XLog> _instance = new Lazy<XLog>(() => new XLog());

	public static XLog Instance => _instance.Value;

	private XLog()
	{
	}

	private Log.Level GetLogLevel(XLogLevel desiredLevel)
	{
		if (!_logLevelMapping.TryGetValue(desiredLevel, out var value))
		{
			value = Log.Level.Spam;
			Log.ShipAssertTag(3286913u, (LogCategory)385, false, "Failed to find XLogLevel: {0}", desiredLevel);
		}
		return value;
	}

	private LogCategory GetLogCategory(XLogCategory desiredCategory)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (!_logCategoryMapping.TryGetValue(desiredCategory, out var value))
		{
			value = (LogCategory)385;
			Log.ShipAssertTag(3286914u, (LogCategory)385, false, "Failed to find XLogCategory: {0}", desiredCategory);
		}
		return value;
	}

	public bool ShouldTrace(XLogCategory category, XLogLevel level)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		LogCategory logCategory = GetLogCategory(category);
		Log.Level logLevel = GetLogLevel(level);
		return Log.ShouldTrace(logCategory, logLevel);
	}

	public void TraceTag(uint tagId, XLogCategory category, XLogLevel level, string message, params object[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		LogCategory logCategory = GetLogCategory(category);
		Log.Level logLevel = GetLogLevel(level);
		Log.TraceTag(tagId, logCategory, logLevel, message, args);
	}

	[Conditional("DEBUG")]
	public void DebugAssertTag(uint tagId, XLogCategory category, bool condition, string message, params object[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		GetLogCategory(category);
	}

	public void ShipAssertTag(uint tagId, XLogCategory category, bool condition, string message, params object[] args)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		LogCategory logCategory = GetLogCategory(category);
		Log.ShipAssertTag(tagId, logCategory, condition, message, args);
	}

	public void TraceMultiPartMessageTag(uint tagId, XLogCategory category, XLogLevel level, string prefix, string message)
	{
		TraceTag(tagId, category, level, "{0}: {1}", prefix, message);
	}
}
