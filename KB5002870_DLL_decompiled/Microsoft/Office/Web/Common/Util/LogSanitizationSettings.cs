using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Microsoft.Internal.Diagnostics;

namespace Microsoft.Office.Web.Common.Util;

public class LogSanitizationSettings : IDisposable, ILogSanitizationSettings
{
	private bool _disposed;

	public const uint LoggingTag = 20988617u;

	private const int PiiSettingsRefreshTimerRunFrequency = 60000;

	internal const string RedactTheseTagsCompletelyListSettingName = "LogSanitizationRedactTheseTagsCompletelyList";

	private const string PermanentTagExclusionListSettingName = "LogSanitizationPermanentTagExclusionList";

	private const string TagExclusionListSettingName = "LogSanitizationTagExclusionList";

	private const string IsLogSanitizationEnabledInDebugSettingName = "LogSanitizationEnabledInDebug";

	private const string IsDebugRedactionEnabledSettingName = "LogSanitizationMatchEnableDebugRedactors";

	private const string IsAccessTokenSanitizerEnabledSettingName = "LogSanitizationMatchIsAccessTokenSanitizerEnabled";

	private const string IsWopiSrcSanitizerEnabledSettingName = "LogSanitizationMatchIsWopiSrcSanitizerEnabled";

	private const string IsUrlSha256HashingEnabledSettingName = "LogSanitizationMatchIsUrlSha256HashingEnabled";

	private const string IsOptimizedUrlSearcherEnabledSettingName = "LogSanitizationMatchOptimizedUrlSearcherEnabled";

	private const string SearcherUrlRegexPatternSettingName = "LogSanitizationMatchUrlRegexPatternOverride";

	private const string SearcherFilenameInvalidNameCharactersSettingName = "LogSanitizationMatchFilenameInvalidNameCharactersOverride";

	private const bool IsEnabledInDebugDefaultValue = false;

	private const bool IsDebugRedactionEnabledDefaultValue = false;

	private const bool IsAccessTokenSanitizerEnabledDefaultValue = true;

	private const bool IsWopiSrcSanitizerEnabledDefaultValue = false;

	private const bool IsUrlSha256HashingEnabledDefaultValue = true;

	private const bool IsOptimizedUrlSearcherEnabledDefaultValue = true;

	private const string SearcherUrlRegexPatternDefaultValue = "https?(:|%|\\\\)[^\\s\"]*[^\\s\\]'\",.;?!\\\\]";

	private const string SearcherFilenameInvalidNameCharactersDefaultValue = "\\/:*?<>| '\"[]";

	private static readonly List<string> PermanentTagExclusionListDefaultValue;

	private static readonly List<string> TagExclusionListDefaultValue;

	private Timer _piiSettingsRefreshTimer;

	private bool _settingsRefreshInProgress;

	private readonly object _lock = new object();

	private bool _isEnabledInDebug;

	private HashSet<uint> _redactTheseTagsCompletelyList = new HashSet<uint>();

	private HashSet<uint> _permanentTagExclusionList = new HashSet<uint>(PermanentTagExclusionListDefaultValue.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetiTagFromTag));

	private HashSet<uint> _tagExclusionList = new HashSet<uint>(TagExclusionListDefaultValue.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetiTagFromTag));

	private bool _isDebugRedactionEnabled;

	private bool _isAccessTokenSanitizerEnabled = true;

	private bool _isWopiSrcSanitizerEnabled;

	private bool _isOptimizedUrlSearcherEnabled = true;

	private bool _isUrlSha256HashingEnabled = true;

	private string _searcherUrlRegexPattern = "https?(:|%|\\\\)[^\\s\"]*[^\\s\\]'\",.;?!\\\\]";

	private string _searcherFilenameInvalidNameCharacters = "\\/:*?<>| '\"[]";

	private static readonly Lazy<ILogSanitizationSettings> _instance;

	private static bool _exchangePiiProcessingDllIsAvailable;

	public bool IsEnabledInDebug
	{
		get
		{
			return _isEnabledInDebug;
		}
		internal set
		{
			if (value != IsEnabledInDebug)
			{
				OnSettingValueChanged("IsEnabledInDebug", IsEnabledInDebug.ToString(), value.ToString());
				_isEnabledInDebug = value;
			}
		}
	}

	public HashSet<uint> RedactTheseTagsCompletelyList
	{
		get
		{
			return _redactTheseTagsCompletelyList;
		}
		internal set
		{
			if (!value.SetEquals(_redactTheseTagsCompletelyList))
			{
				OnSettingValueChanged("RedactTheseTagsCompletelyList", string.Join(",", RedactTheseTagsCompletelyList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)), string.Join(",", value.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)));
				_redactTheseTagsCompletelyList = value;
			}
		}
	}

	public HashSet<uint> PermanentTagExclusionList
	{
		get
		{
			return _permanentTagExclusionList;
		}
		internal set
		{
			if (!value.SetEquals(_permanentTagExclusionList))
			{
				OnSettingValueChanged("PermanentTagExclusionList", string.Join(",", PermanentTagExclusionList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)), string.Join(",", value.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)));
				_permanentTagExclusionList = value;
			}
		}
	}

	public HashSet<uint> TagExclusionList
	{
		get
		{
			return _tagExclusionList;
		}
		internal set
		{
			if (!value.SetEquals(_tagExclusionList))
			{
				OnSettingValueChanged("TagExclusionList", string.Join(",", TagExclusionList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)), string.Join(",", value.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag)));
				_tagExclusionList = value;
			}
		}
	}

	public bool IsDebugRedactionEnabled
	{
		get
		{
			return _isDebugRedactionEnabled;
		}
		internal set
		{
			if (value != IsDebugRedactionEnabled)
			{
				OnSettingValueChanged("IsDebugRedactionEnabled", IsDebugRedactionEnabled.ToString(), value.ToString());
				_isDebugRedactionEnabled = value;
				this.SanitizationRulesSettingsChanged?.Invoke(this, null);
			}
		}
	}

	public bool IsAccessTokenSanitizerEnabled
	{
		get
		{
			return _isAccessTokenSanitizerEnabled;
		}
		internal set
		{
			if (value != IsAccessTokenSanitizerEnabled)
			{
				OnSettingValueChanged("IsAccessTokenSanitizerEnabled", IsAccessTokenSanitizerEnabled.ToString(), value.ToString());
				_isAccessTokenSanitizerEnabled = value;
				this.SanitizationRulesSettingsChanged?.Invoke(this, null);
			}
		}
	}

	public bool IsWopiSrcSanitizerEnabled
	{
		get
		{
			return _isWopiSrcSanitizerEnabled;
		}
		internal set
		{
			if (value != IsWopiSrcSanitizerEnabled)
			{
				OnSettingValueChanged("IsWopiSrcSanitizerEnabled", IsWopiSrcSanitizerEnabled.ToString(), value.ToString());
				_isWopiSrcSanitizerEnabled = value;
				this.SanitizationRulesSettingsChanged?.Invoke(this, null);
			}
		}
	}

	public bool IsOptimizedUrlSearcherEnabled
	{
		get
		{
			return _isOptimizedUrlSearcherEnabled;
		}
		internal set
		{
			if (value != IsOptimizedUrlSearcherEnabled)
			{
				OnSettingValueChanged("IsOptimizedUrlSearcherEnabled", IsOptimizedUrlSearcherEnabled.ToString(), value.ToString());
				_isOptimizedUrlSearcherEnabled = value;
				this.SanitizationRulesSettingsChanged?.Invoke(this, null);
			}
		}
	}

	public bool IsUrlSha256HashingEnabled
	{
		get
		{
			return _isUrlSha256HashingEnabled;
		}
		internal set
		{
			if (value != IsUrlSha256HashingEnabled)
			{
				OnSettingValueChanged("IsUrlSha256HashingEnabled", IsUrlSha256HashingEnabled.ToString(), value.ToString());
				_isUrlSha256HashingEnabled = value;
				this.SanitizationRulesSettingsChanged?.Invoke(this, null);
			}
		}
	}

	public string SearcherUrlRegexPattern
	{
		get
		{
			return _searcherUrlRegexPattern;
		}
		internal set
		{
			if (!string.IsNullOrWhiteSpace(value) && value != SearcherUrlRegexPattern)
			{
				OnSettingValueChanged("SearcherUrlRegexPattern", SearcherUrlRegexPattern, value);
				_searcherUrlRegexPattern = value;
				this.SearcherUrlRegexPatternChanged?.Invoke(this, null);
			}
		}
	}

	public string SearcherFilenameInvalidNameCharacters
	{
		get
		{
			return _searcherFilenameInvalidNameCharacters;
		}
		internal set
		{
			if (!string.IsNullOrWhiteSpace(value) && value != SearcherFilenameInvalidNameCharacters)
			{
				OnSettingValueChanged("SearcherFilenameInvalidNameCharacters", SearcherFilenameInvalidNameCharacters, value);
				_searcherFilenameInvalidNameCharacters = value;
				this.SearcherFilenameInvalidNameCharactersChanged?.Invoke(this, null);
			}
		}
	}

	public bool IsExchangePiiProcessingDllAvailable => _exchangePiiProcessingDllIsAvailable;

	public static ILogSanitizationSettings Instance => _instance.Value;

	public static bool ExchangePiiProcessingDllIsAvailable => _exchangePiiProcessingDllIsAvailable;

	public event EventHandler<EventArgs> SanitizationRulesSettingsChanged;

	public event EventHandler<EventArgs> SearcherUrlRegexPatternChanged;

	public event EventHandler<EventArgs> SearcherFilenameInvalidNameCharactersChanged;

	static LogSanitizationSettings()
	{
		PermanentTagExclusionListDefaultValue = new List<string> { "bhn6", "asea6" };
		TagExclusionListDefaultValue = new List<string>
		{
			"apl3p", "axunq", "aq22u", "arxsh", "a2hi1", "brmnt", "abvf", "145c", "bm3be", "brl0b",
			"145g", "d718", "d719", "d71b", "bggrs", "abrf", "abuh", "g1hc", "a0er5", "b1wj",
			"a0ffn", "sql02", "ada8", "cm4f", "ashg1", "aw772", "bm3av", "b1gc2", "b1gc3", "b1gc4",
			"bj0ho", "ar0nl", "as59h", "bm262", "bm3bf", "bm268", "bm269", "bm297", "bm29k", "bm29r",
			"bm29m", "a8ak2", "bm3a1", "a8alc", "a8akx", "adhrt", "cm4h", "cajyg", "cf3gx", "cfzzb",
			"chqqk", "clkrt"
		};
		_exchangePiiProcessingDllIsAvailable = true;
		_instance = new Lazy<ILogSanitizationSettings>(delegate
		{
			LogSanitizationSettings logSanitizationSettings = new LogSanitizationSettings();
			logSanitizationSettings.SchedulePeriodicRefreshTimer();
			return logSanitizationSettings;
		});
	}

	public static void MarkExchangePiiProcessingDllAsUnavailable()
	{
		_exchangePiiProcessingDllIsAvailable = false;
	}

	internal LogSanitizationSettings()
	{
	}

	internal void SchedulePeriodicRefreshTimer()
	{
		_piiSettingsRefreshTimer = new Timer(RefreshPiiSettings, null, 0, 60000);
	}

	private void RefreshPiiSettings(object state)
	{
		try
		{
			lock (_lock)
			{
				if (_settingsRefreshInProgress)
				{
					LogMessage(Log.Level.Warning, "Pii settings refresh is already in progress...skipping the refresh");
					return;
				}
				_settingsRefreshInProgress = true;
			}
			RedactTheseTagsCompletelyList = new HashSet<uint>(Config.GetClusterSpecificValueWithFallback("LogSanitizationRedactTheseTagsCompletelyList", new List<string>()).Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetiTagFromTag));
			PermanentTagExclusionList = new HashSet<uint>(Config.GetClusterSpecificValueWithFallback("LogSanitizationPermanentTagExclusionList", PermanentTagExclusionListDefaultValue).Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetiTagFromTag));
			TagExclusionList = new HashSet<uint>(Config.GetClusterSpecificValueWithFallback("LogSanitizationTagExclusionList", TagExclusionListDefaultValue).Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetiTagFromTag));
			IsEnabledInDebug = Config.GetClusterSpecificValueWithFallback("LogSanitizationEnabledInDebug", defaultValue: false);
			IsDebugRedactionEnabled = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchEnableDebugRedactors", defaultValue: false);
			IsOptimizedUrlSearcherEnabled = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchOptimizedUrlSearcherEnabled", defaultValue: true);
			IsUrlSha256HashingEnabled = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchIsUrlSha256HashingEnabled", defaultValue: true);
			IsAccessTokenSanitizerEnabled = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchIsAccessTokenSanitizerEnabled", defaultValue: true);
			IsWopiSrcSanitizerEnabled = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchIsWopiSrcSanitizerEnabled", defaultValue: false);
			SearcherUrlRegexPattern = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchUrlRegexPatternOverride", "https?(:|%|\\\\)[^\\s\"]*[^\\s\\]'\",.;?!\\\\]");
			SearcherFilenameInvalidNameCharacters = Config.GetClusterSpecificValueWithFallback("LogSanitizationMatchFilenameInvalidNameCharactersOverride", "\\/:*?<>| '\"[]");
			LogMessage(Log.Level.Spam, "Refreshed Pii settings");
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "RedactTheseTagsCompletelyList", string.Join(",", RedactTheseTagsCompletelyList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag))));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "PermanentTagExclusionList", string.Join(",", PermanentTagExclusionList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag))));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "TagExclusionList", string.Join(",", TagExclusionList.Select(Microsoft.Internal.Diagnostics.TaggingUtilities.GetTagFromiTag))));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsEnabledInDebug", IsEnabledInDebug));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsDebugRedactionEnabled", IsDebugRedactionEnabled));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsOptimizedUrlSearcherEnabled", IsOptimizedUrlSearcherEnabled));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsUrlSha256HashingEnabled", IsUrlSha256HashingEnabled));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsAccessTokenSanitizerEnabled", IsAccessTokenSanitizerEnabled));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "IsWopiSrcSanitizerEnabled", IsWopiSrcSanitizerEnabled));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "SearcherUrlRegexPattern", SearcherUrlRegexPattern));
			LogMessage(Log.Level.Spam, string.Format("{0}=[{1}]", "SearcherFilenameInvalidNameCharacters", SearcherFilenameInvalidNameCharacters));
		}
		catch (ThreadAbortException)
		{
			LogMessage(Log.Level.Verbose, "Refreshing Pii settings - thread is being aborted");
		}
		catch (Exception ex2)
		{
			LogMessage(Log.Level.Error, $"Refreshing Pii settings Failed with exception: {ex2}");
			if (ex2.IsFatal())
			{
				throw;
			}
		}
		finally
		{
			lock (_lock)
			{
				_settingsRefreshInProgress = false;
			}
		}
	}

	protected virtual void OnSettingValueChanged(string settingName, string oldValue, string newValue)
	{
		LogMessage(Log.Level.Error, $"Setting {settingName} value changed from [{oldValue}] -> [{newValue}]");
	}

	private void LogMessage(Log.Level level, string message)
	{
		Log.TraceTag(20988617u, (LogCategory)386, level, message);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _piiSettingsRefreshTimer != null)
			{
				_piiSettingsRefreshTimer.Dispose();
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
