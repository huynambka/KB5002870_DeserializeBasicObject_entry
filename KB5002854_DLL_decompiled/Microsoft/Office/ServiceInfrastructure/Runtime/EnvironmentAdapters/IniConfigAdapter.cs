using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class IniConfigAdapter : IConfigAdapter2, IConfigAdapter, IDisposable
{
	private const int _bigRedSwitchReloadTimeInMinutes = 1;

	private const string _bigRedSwitchReloadTimeSettingName = "IniConfigAdapterBigRedSwitchReloadTimeInMinutes";

	private const string _skuSettingName = "SkuName";

	private const string _skuPrefix = "_SKU_PREFIX_";

	private const string _skuSuffix = "_SKU_SUFFIX_";

	private const string _scopeInternalSettingName = "InternalScope";

	private const string _internalScopePrefix = "_Internal_Scope_Prefix_";

	private const string _dataDirName = "DataDirectory";

	private readonly object _settingsUpdateLock = new object();

	private DateTime _bigRedSwitchLastLoaded = DateTime.MinValue;

	private DateTime _cachedBigRedSwitchLastModified = DateTime.MinValue;

	private string _configPath_BigRedSwitch;

	private string _dataDirValue = string.Empty;

	private bool _dataDirectoryConfigEnsured;

	private bool _doingFixup;

	private ConcurrentDictionary<string, string> _settings;

	private readonly ConcurrentDictionary<string, bool> _settingsObtainedFromBrs;

	private ConcurrentDictionary<string, string> _settings_BigRedSwitch;

	private PeriodicTimer _brsRefreshTimer;

	private ConcurrentDictionary<string, string> _settings_Service;

	private static string IniConfigAdapterShouldNotifyBrsChangesPerSetting = "IniConfigAdapterShouldNotifyBrsChangesPerSetting";

	private bool _inUpdate;

	protected string ConfigPath { get; set; }

	protected string ConfigPath_Service { get; set; }

	protected virtual bool BigRedSwitchTurnedOff => false;

	protected virtual string BigRedSwitchConfigPath
	{
		get
		{
			if (_configPath_BigRedSwitch == null)
			{
				_configPath_BigRedSwitch = Path.Combine(ServiceLocalDirectory, "brs.ini");
			}
			return _configPath_BigRedSwitch;
		}
	}

	protected object ThisLock => _settingsUpdateLock;

	public DateTime? EffectiveConfigurationTime { get; }

	public abstract string DataDirectory { get; }

	public abstract string AppDirectory { get; }

	public abstract string CacheDirectory { get; }

	public abstract string WorkingDirectory { get; }

	public virtual string ServiceLocalDirectory => Path.Combine(DataDirectory, "Local");

	public abstract bool ShouldRunAppWorkersAtLowPriority { get; }

	public virtual bool SupportsSettingsUpdateNotifications => true;

	public event EventHandler<SettingChangedEventArgs> OnSettingChanged;

	public event EventHandler<EventArgs> SettingsUpdated;

	protected IniConfigAdapter()
	{
		if (Log.ShouldTrace((LogCategory)389, Log.Level.Verbose))
		{
			_settingsObtainedFromBrs = new ConcurrentDictionary<string, bool>();
		}
	}

	~IniConfigAdapter()
	{
		Dispose(disposing: false);
	}

	public virtual bool TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		value = default(T);
		return false;
	}

	public virtual bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames)
	{
		settingNames = null;
		return false;
	}

	public virtual bool TryGetValue<T>(string settingName, out T value)
	{
		value = default(T);
		if (string.IsNullOrEmpty(settingName))
		{
			return false;
		}
		if (TryGetValueFromSettingAssembly<T>(settingName, out value))
		{
			return true;
		}
		try
		{
			EnsureIniLoad();
			string text = SettingKey(settingName, typeof(T));
			if (!TryGetBRSValue(text, out var settingValue) && !_settings_Service.TryGetValue(text, out settingValue) && !_settings.TryGetValue(text, out settingValue))
			{
				return false;
			}
			return TryConvertSettingValueToType<T>(settingValue, out value);
		}
		catch (InvalidCastException)
		{
			Log.TraceTag(4469072u, (LogCategory)389, Log.Level.Warning, "Type for setting {0} in configuration file does not match requested type {1}", settingName, typeof(T).ToString());
		}
		catch (FormatException)
		{
			Log.TraceTag(4469073u, (LogCategory)389, Log.Level.Warning, "Format exception was thrown when trying to retrieve value for '{0}' setting.", settingName);
		}
		catch (FileNotFoundException)
		{
			Log.TraceTag(4469074u, (LogCategory)389, Log.Level.Info, "Could not find settings file settings.ini when trying to read setting {0}", settingName);
			throw;
		}
		catch (DirectoryNotFoundException)
		{
			Log.TraceTag(4469075u, (LogCategory)389, Log.Level.Info, "Could not find directory when trying to read settings file settings.ini when trying to read setting {0}", settingName);
			throw;
		}
		return false;
	}

	public virtual bool SupportsConfigurationModification()
	{
		return false;
	}

	public virtual void SetValue(string settingName, object value)
	{
		throw new NotImplementedException("This method is not implemented in this environment!");
	}

	public virtual bool IsProductionEnvironment()
	{
		if (new FileInfo(Path.Combine(ServiceLocalDirectory, "TestEnvironment.snt")).Exists)
		{
			return false;
		}
		return true;
	}

	public virtual string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		return binary;
	}

	private void FixupSKUSpecificValues(IDictionary<string, string> settings)
	{
		if (settings == null || settings.Count < 1 || _doingFixup)
		{
			return;
		}
		_doingFixup = true;
		try
		{
			string value;
			try
			{
				if (!TryGetClusterSpecificValue<string>("SkuName", out value))
				{
					return;
				}
			}
			catch (OfficeServiceException ex)
			{
				Log.TraceTag(4469065u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in FixupSKUSpecificValues {0}", ex);
				return;
			}
			catch (IOException ex2)
			{
				Log.TraceTag(4469066u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in FixupSKUSpecificValues {0}", ex2);
				return;
			}
			string text = "_SKU_PREFIX_" + value + "_SKU_SUFFIX_";
			text = text.ToUpperInvariant();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string key in settings.Keys)
			{
				if (key.StartsWith(text, StringComparison.Ordinal))
				{
					string text2 = key.Substring(text.Length);
					if (text2.Length >= 1 && settings.TryGetValue(key, out var value2))
					{
						dictionary[text2] = value2;
					}
				}
			}
			foreach (string key2 in dictionary.Keys)
			{
				settings[key2] = dictionary[key2];
			}
		}
		finally
		{
			_doingFixup = false;
		}
	}

	private void FixupScopeSpecificValues(IDictionary<string, string> settings)
	{
		if (settings == null || settings.Count < 1 || _doingFixup)
		{
			return;
		}
		_doingFixup = true;
		try
		{
			bool value = false;
			try
			{
				if (!TryGetClusterSpecificValue<bool>("InternalScope", out value) || !value)
				{
					return;
				}
			}
			catch (OfficeServiceException ex)
			{
				Log.TraceTag(21525785u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in FixupScopeSpecificValues {0}", ex);
				return;
			}
			catch (IOException ex2)
			{
				Log.TraceTag(21525786u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in FixupScopeSpecificValues {0}", ex2);
				return;
			}
			string text = "_Internal_Scope_Prefix_";
			text = text.ToUpperInvariant();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (string key in settings.Keys)
			{
				if (key.StartsWith(text, StringComparison.Ordinal))
				{
					string text2 = key.Substring(text.Length);
					if (text2.Length >= 1 && settings.TryGetValue(key, out var value2))
					{
						dictionary[text2] = value2;
					}
				}
			}
			foreach (string key2 in dictionary.Keys)
			{
				settings[key2] = dictionary[key2];
			}
		}
		finally
		{
			_doingFixup = false;
		}
	}

	private void EnsureIniLoad()
	{
		if (_settings != null && _settings_Service != null)
		{
			return;
		}
		lock (_settingsUpdateLock)
		{
			try
			{
				Log.TraceTag(4469067u, (LogCategory)389, Log.Level.Verbose, "Entered ConfigAdapter update lock for settings.ini.");
				if (_settings == null)
				{
					ConcurrentDictionary<string, string> concurrentDictionary = new ConcurrentDictionary<string, string>();
					LoadSettings(concurrentDictionary, ConfigPath, FailOnFileNotFound: true);
					string key = SettingKey("DataDirectory", _dataDirValue.GetType());
					if (!concurrentDictionary.TryGetValue(key, out _dataDirValue))
					{
						_dataDirValue = string.Empty;
					}
					_dataDirectoryConfigEnsured = true;
					FixupSKUSpecificValues(concurrentDictionary);
					FixupScopeSpecificValues(concurrentDictionary);
					_settings = concurrentDictionary;
				}
				if (_settings_Service == null)
				{
					ConcurrentDictionary<string, string> concurrentDictionary2 = new ConcurrentDictionary<string, string>();
					LoadSettings(concurrentDictionary2, ConfigPath_Service, FailOnFileNotFound: false);
					FixupSKUSpecificValues(concurrentDictionary2);
					_settings_Service = concurrentDictionary2;
				}
			}
			finally
			{
				Log.TraceTag(4469068u, (LogCategory)389, Log.Level.Verbose, "Exiting ConfigAdapter update lock for settings.ini.");
			}
		}
	}

	private void EnsureDataDirectoryConfig()
	{
		if (_dataDirectoryConfigEnsured)
		{
			return;
		}
		lock (_settingsUpdateLock)
		{
			if (!_dataDirectoryConfigEnsured)
			{
				EnsureIniLoad();
			}
		}
	}

	protected static string SettingKey(string settingName, Type t)
	{
		return string.Concat(settingName, "=(", t, ")").ToUpperInvariant();
	}

	protected static string SettingName(string settingKey)
	{
		Match match = new Regex(".*(?=\\=\\(.*\\))").Match(settingKey);
		if (!match.Success)
		{
			Log.TraceTag(19166982u, (LogCategory)389, Log.Level.Warning, "Unable to get setting name for setting key {0}", settingKey);
			return string.Empty;
		}
		return match.Value.ToUpperInvariant();
	}

	protected static Type SettingType(string settingKey)
	{
		if (settingKey == null)
		{
			Log.TraceTag(20484633u, (LogCategory)389, Log.Level.Warning, "IniConfigAdapter.SettingType called with settingKey set to null.");
			return null;
		}
		Match match = new Regex("(?<=\\=\\().*(?=\\))").Match(settingKey);
		if (!match.Success)
		{
			Log.TraceTag(20484634u, (LogCategory)389, Log.Level.Warning, "Unable to get setting type for setting key {0}", settingKey);
			return null;
		}
		return IniTextSettingReader.GetTypeFromName(match.Value);
	}

	protected virtual bool TryGetBRSValue(string settingKey, out string settingValue)
	{
		settingValue = null;
		UpdateBigRedSwitchSettings();
		if (_settings_BigRedSwitch == null)
		{
			Log.TraceTag(6145300u, (LogCategory)389, Log.Level.Verbose, "BRS settings are not available");
			return false;
		}
		if (_settings_BigRedSwitch.TryGetValue(settingKey, out settingValue))
		{
			ConcurrentDictionary<string, bool> settingsObtainedFromBrs = _settingsObtainedFromBrs;
			if (settingsObtainedFromBrs != null && settingsObtainedFromBrs.TryAdd(settingKey, value: true))
			{
				Log.TraceTag(4469069u, (LogCategory)389, Log.Level.Verbose, "Setting '{0}' having Value '{1}' is present in BRS settings", settingKey, settingValue);
			}
			return true;
		}
		ConcurrentDictionary<string, bool> settingsObtainedFromBrs2 = _settingsObtainedFromBrs;
		if (settingsObtainedFromBrs2 != null && settingsObtainedFromBrs2.TryRemove(settingKey, out var _))
		{
			Log.TraceTag(4469070u, (LogCategory)389, Log.Level.Verbose, "Setting '{0}' is no longer present in BRS settings", settingKey);
		}
		return false;
	}

	public virtual bool TryGetValueFromSettingAssembly<T>(string fullyQualifiedSettingsAssemblyPropertyName, out T value)
	{
		bool flag = false;
		value = default(T);
		if (IsAFullyQualifiedSettingsAssemblyPropertyName(fullyQualifiedSettingsAssemblyPropertyName, out var indexOfComma))
		{
			try
			{
				string text = fullyQualifiedSettingsAssemblyPropertyName.Substring(0, indexOfComma);
				string text2 = fullyQualifiedSettingsAssemblyPropertyName.Substring(checked(indexOfComma + 1));
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					Type type = Type.GetType(text2, throwOnError: false, ignoreCase: true);
					if (type == null && HostEnvironment.DefinitionsAdapter != null)
					{
						Log.TraceTag(7620617u, (LogCategory)389, Log.Level.Verbose, "The specified Type is not available in the current AppDomain. Attempting to find via DefinitionsAdapter: {0}", text2);
						type = Type.GetType(text2, (AssemblyName name) => HostEnvironment.DefinitionsAdapter.GetOsiDefinitions().Assemblies.FirstOrDefault((Assembly x) => StringComparer.InvariantCultureIgnoreCase.Equals(x.GetName().Name, name.FullName)), null, throwOnError: false, ignoreCase: true);
					}
					if (type == null)
					{
						Log.TraceTag(5890271u, (LogCategory)389, Log.Level.Error, "Unable to find Type defined in 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
					}
					else
					{
						PropertyInfo property = type.GetProperty(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
						if (property == null)
						{
							Log.TraceTag(5890272u, (LogCategory)389, Log.Level.Error, "Unable to find Setting Property defined in 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
						}
						else
						{
							object obj = Activator.CreateInstance(type, nonPublic: true);
							object value2 = property.GetValue(obj);
							if (value2 is IOsiSetting<T> osiSetting)
							{
								object obj2 = osiSetting.CurrentValue;
								if (obj2 is T)
								{
									value = (T)obj2;
									Log.TraceTag(5890273u, (LogCategory)389, Log.Level.Verbose, "Successful request for setting based on a 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
									flag = true;
								}
								else
								{
									Log.TraceTag(5890274u, (LogCategory)389, Log.Level.Error, "Found property {0}, however the defined type {1} does not match the requested type {0}", text, obj2.GetType().FullName, typeof(T).FullName);
								}
							}
							else if (value2 is T)
							{
								value = (T)value2;
								Log.TraceTag(5890275u, (LogCategory)389, Log.Level.Verbose, "Successful request for setting based on a 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
								flag = true;
							}
							else
							{
								Log.TraceTag(5890304u, (LogCategory)389, Log.Level.Error, "Found property {0}, however the defined type {1} does not match the requested type {0}", text, value2.GetType().FullName, typeof(T).FullName);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(5890305u, (LogCategory)389, Log.Level.Error, "Exception encountered attempting to retrieve setting from 'Fully Qualified Settings Assembly Property Name': '{0}' Exception: {1}", fullyQualifiedSettingsAssemblyPropertyName, ex);
			}
			if (!flag)
			{
				Log.TraceTag(5890306u, (LogCategory)389, Log.Level.Warning, "Unsuccessful request for setting based on a 'Fully Qualified Settings Assembly Property Name': '{0}'.  Going to attempt a lookup based on simple setting name.", fullyQualifiedSettingsAssemblyPropertyName);
			}
		}
		return flag;
	}

	protected bool IsAFullyQualifiedSettingsAssemblyPropertyName(string fullyQualifiedSettingsAssemblyPropertyName, out int indexOfComma)
	{
		indexOfComma = fullyQualifiedSettingsAssemblyPropertyName.IndexOf(',');
		return indexOfComma > 0;
	}

	protected static bool TryConvertSettingValueToType<T>(string settingValue, out T value)
	{
		if (typeof(T).Equals(typeof(List<string>)) || typeof(T).Equals(typeof(Dictionary<string, string>)))
		{
			return TryGetListOrDictionaryFromString<T>(settingValue, out value);
		}
		if (typeof(T) == typeof(TimeSpan))
		{
			if (TimeSpan.TryParse(settingValue, out var result))
			{
				value = (T)Convert.ChangeType(result, typeof(T), CultureInfo.InvariantCulture);
				return true;
			}
			value = default(T);
			return false;
		}
		if (typeof(T).Equals(typeof(string)))
		{
			settingValue = ConfigHelper.ProcessValueString(settingValue);
		}
		value = (T)((IConvertible)settingValue).ToType(typeof(T), (IFormatProvider)CultureInfo.InvariantCulture);
		return true;
	}

	private bool TryGetBigRedSwitchLastModified(out DateTime lastModifiedTime)
	{
		try
		{
			if (!File.Exists(BigRedSwitchConfigPath))
			{
				Log.TraceTag(4469076u, (LogCategory)389, Log.Level.Warning, "BRS File not found at path - '{0}'", BigRedSwitchConfigPath);
			}
			lastModifiedTime = File.GetLastWriteTimeUtc(BigRedSwitchConfigPath);
			return true;
		}
		catch (Exception e)
		{
			if (ExceptionUtils.IsFatalException(e))
			{
				throw;
			}
			lastModifiedTime = DateTime.UtcNow;
			return false;
		}
	}

	protected void StartBrsTimer()
	{
		ThreadPool.QueueUserWorkItem(delegate
		{
			_brsRefreshTimer = new PeriodicTimer(UpdateBigRedSwitchSettings, "IniConfigAdapterBigRedSwitchReloadTimeInMinutes", PeriodicTimerSettingType.Minutes);
			_brsRefreshTimer.StartDelayed();
		});
	}

	protected void ForceBigRedSwitchSettingsRefresh()
	{
		Log.TraceTag(22905687u, (LogCategory)389, Log.Level.Verbose, "Forcing BRS refresh.");
		_bigRedSwitchLastLoaded = DateTime.MinValue;
		UpdateBigRedSwitchSettings();
	}

	protected void UpdateBigRedSwitchSettings()
	{
		if (BigRedSwitchTurnedOff || _bigRedSwitchLastLoaded.AddMinutes(1.0).CompareTo(DateTime.Now) >= 0)
		{
			return;
		}
		bool flag = false;
		Dictionary<string, string> prevSettings;
		lock (_settingsUpdateLock)
		{
			Log.TraceTag(4469077u, (LogCategory)389, Log.Level.Verbose, "Entered BRS update lock.");
			if (_bigRedSwitchLastLoaded.AddMinutes(1.0).CompareTo(DateTime.Now) >= 0)
			{
				return;
			}
			_bigRedSwitchLastLoaded = DateTime.Now;
			Log.TraceTag(4469078u, (LogCategory)389, Log.Level.Verbose, "Checking for BRS update at {0}", _bigRedSwitchLastLoaded);
			if (!TryGetBigRedSwitchLastModified(out var lastModifiedTime))
			{
				Log.TraceTag(4469079u, (LogCategory)389, Log.Level.Info, "Could not read BRS file at {0}. Settings will not be updated.", BigRedSwitchConfigPath);
				return;
			}
			if (_cachedBigRedSwitchLastModified.Equals(lastModifiedTime) || _inUpdate)
			{
				return;
			}
			Log.TraceTag(4469080u, (LogCategory)389, Log.Level.Verbose, "Updating BRS settings. File time stamp was {0}.", lastModifiedTime);
			try
			{
				_inUpdate = true;
				if (_settings_BigRedSwitch == null)
				{
					flag = true;
					Log.TraceTag(4469081u, (LogCategory)389, Log.Level.Info, "Using {0} as brs.ini configuration file", BigRedSwitchConfigPath);
					_settings_BigRedSwitch = new ConcurrentDictionary<string, string>();
				}
				prevSettings = new Dictionary<string, string>(_settings_BigRedSwitch);
				LoadSettings(_settings_BigRedSwitch, _configPath_BigRedSwitch, FailOnFileNotFound: false);
				FixupSKUSpecificValues(_settings_BigRedSwitch);
				_cachedBigRedSwitchLastModified = lastModifiedTime;
				Log.TraceTag(4469082u, (LogCategory)389, Log.Level.Verbose, "ConfigAdapter supports settings update: {0}. ConfigAdapter has at least one SettingsUpdatedEventHandler registered: {1}.", SupportsSettingsUpdateNotifications, this.SettingsUpdated != null);
				if (this.SettingsUpdated != null && SupportsSettingsUpdateNotifications)
				{
					this.SettingsUpdated(this, EventArgs.Empty);
				}
			}
			finally
			{
				_inUpdate = false;
			}
			Log.TraceTag(4469083u, (LogCategory)389, Log.Level.Verbose, "Exiting BRS update lock.");
		}
		bool value = default(bool);
		if (!flag && TryGetValue<bool>(IniConfigAdapterShouldNotifyBrsChangesPerSetting, out value) && value)
		{
			ProcessBrsSettingsForNotify(prevSettings, _settings_BigRedSwitch);
		}
	}

	private void ProcessBrsSettingsForNotify(Dictionary<string, string> prevSettings, ConcurrentDictionary<string, string> newSettings)
	{
		Dictionary<string, TextSetting> dictionary = new Dictionary<string, TextSetting>();
		foreach (KeyValuePair<string, string> prevSetting in prevSettings)
		{
			dictionary[prevSetting.Key] = new TextSetting(SettingName(prevSetting.Key), prevSetting.Value, SettingType(prevSetting.Key));
		}
		Dictionary<string, TextSetting> dictionary2 = new Dictionary<string, TextSetting>();
		foreach (KeyValuePair<string, string> newSetting in newSettings)
		{
			dictionary2[newSetting.Key] = new TextSetting(SettingName(newSetting.Key), newSetting.Value, SettingType(newSetting.Key));
		}
		List<TextSetting> list = new List<TextSetting>();
		foreach (KeyValuePair<string, TextSetting> item in dictionary2)
		{
			TextSetting value = item.Value;
			if (dictionary.TryGetValue(item.Key, out var value2))
			{
				if (StringComparer.Ordinal.Equals(value2.Value, value.Value))
				{
					Log.TraceTag(20484635u, (LogCategory)389, Log.Level.Verbose, "Setting '{0}' is present in the overrides list with the same value and data type as before, not re-notifying", item.Key);
					continue;
				}
				Log.TraceTag(20484636u, (LogCategory)389, Log.Level.Info, "Setting Value Change: Setting '{0}' was previously overridden with value [{1}], now it's overridden with a value [{2}]", item.Key, value2.Value, value.Value);
			}
			else
			{
				Log.TraceTag(20484637u, (LogCategory)389, Log.Level.Info, "Setting '{0}' is now overridden with DataType [{1}] and value [{2}]", item.Key, value.DataType.FullName, value.Value);
			}
			list.Add(value);
		}
		foreach (KeyValuePair<string, TextSetting> item2 in dictionary)
		{
			if (!dictionary2.ContainsKey(item2.Key))
			{
				Log.TraceTag(20484638u, (LogCategory)389, Log.Level.Info, "Setting '{0}' was present in the last overrides list, but is no longer, reverting to compile-time value", item2.Key);
				list.Add(item2.Value);
			}
		}
		NotifyForOnSettingChanged(list);
	}

	public void NotifyForOnSettingChanged(IEnumerable<TextSetting> toNotify)
	{
		if (this.OnSettingChanged == null)
		{
			Log.TraceTag(20484639u, (LogCategory)389, Log.Level.Verbose, "Settings updated, but no one has requested the OnSettingChanged notifications");
			return;
		}
		using (new CorrelationStarter())
		{
			foreach (TextSetting item in toNotify)
			{
				SettingChangedEventArgs e = new SettingChangedEventArgs(item.Name);
				Log.TraceTag(20484640u, (LogCategory)389, Log.Level.Info, "Raising OnSettingChanged for setting {0}", item.Name);
				this.OnSettingChanged(this, e);
				if (e.Cancelled)
				{
					Log.TraceTag(20484641u, (LogCategory)389, Log.Level.Warning, "Cancel for setting {0} was signaled", item.Name);
					if (HostingEnvironment.IsHosted)
					{
						Log.TraceTag(20484642u, (LogCategory)389, Log.Level.Info, "Hosted runtime detected, requesting AppDomain reload");
						HttpRuntime.UnloadAppDomain();
					}
					else
					{
						Log.TraceTag(20484643u, (LogCategory)389, Log.Level.Info, "Exiting process due to cancel event signalled for setting {0}", item.Name);
						Environment.Exit(1);
					}
				}
			}
		}
	}

	public Type GetTypeOfSetting(string settingName)
	{
		throw new NotImplementedException();
	}

	public virtual bool TryGetOverride<T>(string settingName, out T value)
	{
		value = default(T);
		if (!TryGetBRSValue(SettingKey(settingName, typeof(T)), out var settingValue))
		{
			return false;
		}
		return TryConvertSettingValueToType<T>(settingValue, out value);
	}

	public static void LoadSettings(IDictionary<string, string> settings, string configPath, bool FailOnFileNotFound)
	{
		settings.Clear();
		try
		{
			using StreamReader streamReader = new StreamReader(configPath);
			string text;
			while ((text = streamReader.ReadLine()) != null)
			{
				text = text.Trim();
				if (text.Length > 0 && text[0] == ';')
				{
					text = text.Remove(0);
				}
				if (string.IsNullOrEmpty(text))
				{
					continue;
				}
				Match match = Regex.Match(text, ".*?=\\(.*?\\)");
				if (match != Match.Empty)
				{
					string text2 = match.ToString().ToUpperInvariant();
					string value = text.Substring(match.Length);
					if (!settings.TryGetValue(text2, out var _))
					{
						settings[text2] = value;
						continue;
					}
					Log.TraceTag(4469084u, (LogCategory)389, Log.Level.Verbose, "Duplicate setting: {0}", text2);
				}
			}
		}
		catch (FileNotFoundException)
		{
			if (FailOnFileNotFound)
			{
				throw;
			}
		}
		catch (DirectoryNotFoundException)
		{
			if (FailOnFileNotFound)
			{
				throw;
			}
		}
		catch (IOException)
		{
			if (FailOnFileNotFound)
			{
				throw;
			}
		}
	}

	protected void ClearSettings()
	{
		_settings = null;
		_settings_Service = null;
		_bigRedSwitchLastLoaded = DateTime.MinValue;
		_cachedBigRedSwitchLastModified = DateTime.MinValue;
		_dataDirValue = string.Empty;
		_dataDirectoryConfigEnsured = false;
	}

	public static bool TryGetListOrDictionaryFromString<T>(string value, out T parsedObject)
	{
		bool flag = typeof(T).Equals(typeof(List<string>));
		List<string> list = null;
		Dictionary<string, string> dictionary = null;
		object obj;
		if (flag)
		{
			list = new List<string>();
			obj = list;
		}
		else
		{
			dictionary = new Dictionary<string, string>();
			obj = dictionary;
		}
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings settings = new XmlReaderSettings
			{
				ConformanceLevel = ConformanceLevel.Document,
				IgnoreWhitespace = true,
				IgnoreComments = true
			};
			using (MemoryStream input = new MemoryStream(Encoding.UTF8.GetBytes(value)))
			{
				using XmlReader reader = XmlReader.Create(input, settings);
				xmlDocument.Load(reader);
			}
			XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/List/Value");
			if (xmlNodeList != null)
			{
				foreach (XmlElement item in xmlNodeList)
				{
					string innerXml = item.InnerXml;
					if (flag)
					{
						list.Add(innerXml);
						continue;
					}
					string value2 = item.Attributes["key"].Value;
					dictionary.Add(value2, innerXml);
				}
			}
			parsedObject = (T)obj;
			return true;
		}
		catch (XmlException ex)
		{
			Log.TraceTag(4469085u, (LogCategory)389, Log.Level.Info, "Failed to parse list entry, got exception '{0}'", ex.ToString());
			parsedObject = default(T);
			return false;
		}
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && _brsRefreshTimer != null)
		{
			_brsRefreshTimer.Dispose();
		}
	}
}
