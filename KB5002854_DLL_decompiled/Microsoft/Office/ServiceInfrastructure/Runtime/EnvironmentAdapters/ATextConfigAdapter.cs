using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using Microsoft.Office.ServiceInfrastructure.Runtime.Settings;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public abstract class ATextConfigAdapter : IConfigAdapter2, IConfigAdapter, IDisposable
{
	private const LogCategory LogCategory = (LogCategory)389;

	private const string SkuSettingName = "SkuName";

	private const string SkuPrefix = "_SKU_PREFIX_";

	private const string SkuSuffix = "_SKU_SUFFIX_";

	private static readonly object _reinterpretStringValue = new object();

	private static readonly object _missingValueValue = new object();

	private static readonly object _wrongTypeQueriedValue = new object();

	private readonly ReaderWriterLockSlim _readerWriterLock = new ReaderWriterLockSlim();

	private readonly Func<ITextSettingReader> _dataReaderFactory;

	private readonly Func<ITextSettingReader> _agentSpecificDataReaderFactory;

	private readonly Func<ITextSettingReader> _overridesReaderFactory;

	private readonly Dictionary<string, object> _processedSettings = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, TextSetting> _rawSettings;

	private Dictionary<string, TextSetting> _rawOverrideSettings;

	private DateTime _configEffectiveTime = DateTime.MinValue;

	private bool _processingSkuSpecificSettings;

	public DateTime? EffectiveConfigurationTime => _configEffectiveTime;

	public abstract string DataDirectory { get; }

	public abstract string AppDirectory { get; }

	public abstract string CacheDirectory { get; }

	public abstract string WorkingDirectory { get; }

	public virtual string ServiceLocalDirectory => Path.Combine(DataDirectory, "Local");

	public abstract bool ShouldRunAppWorkersAtLowPriority { get; }

	public virtual bool SupportsSettingsUpdateNotifications => true;

	public event EventHandler<SettingChangedEventArgs> OnSettingChanged;

	public event EventHandler<EventArgs> SettingsUpdated;

	~ATextConfigAdapter()
	{
		Dispose(disposing: false);
	}

	protected ATextConfigAdapter(Func<ITextSettingReader> dataReaderFactory, Func<ITextSettingReader> agentSpecificDataReaderFactory, Func<ITextSettingReader> overridesReaderFactory)
	{
		if (dataReaderFactory == null)
		{
			throw new ArgumentNullException("dataReaderFactory", "Data Reader Factory may not be null");
		}
		_dataReaderFactory = dataReaderFactory;
		_agentSpecificDataReaderFactory = agentSpecificDataReaderFactory;
		_overridesReaderFactory = overridesReaderFactory;
	}

	public virtual bool TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		value = default(T);
		return false;
	}

	public bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames)
	{
		throw new NotImplementedException();
	}

	public virtual bool TryGetValue<T>(string settingName, out T value)
	{
		value = default(T);
		if (TryGetValueFromSettingAssembly<T>(settingName, out value))
		{
			return true;
		}
		if (_rawSettings == null)
		{
			EnsureSettingsLoaded();
		}
		if (_rawOverrideSettings == null)
		{
			RefreshOverrides();
		}
		_readerWriterLock.EnterReadLock();
		return TryGetValueReadLocked<T>(settingName, out value);
	}

	private bool TryGetValueReadLocked<T>(string settingName, out T value)
	{
		value = default(T);
		if (!_readerWriterLock.IsReadLockHeld)
		{
			throw new InvalidOperationException("TryGetValueReadLocked<T>( ) invoked without holding a ReadLock");
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		TextSetting value3;
		try
		{
			if (_processedSettings.TryGetValue(settingName, out var value2))
			{
				if (value2 == _missingValueValue)
				{
					return false;
				}
				if (value2 == _wrongTypeQueriedValue)
				{
					flag3 = true;
				}
				else
				{
					if (value2 != _reinterpretStringValue)
					{
						return ValueAs<T>(settingName, value2, out value);
					}
					flag = true;
				}
			}
			if (!_rawOverrideSettings.TryGetValue(settingName, out value3) && !_rawSettings.TryGetValue(settingName, out value3))
			{
				Log.TraceTag(5793613u, (LogCategory)389, Log.Level.Warning, "Requested setting {0}, which doesn't exist", settingName);
				flag2 = true;
			}
		}
		finally
		{
			_readerWriterLock.ExitReadLock();
		}
		if (flag2)
		{
			_readerWriterLock.EnterWriteLock();
			try
			{
				_processedSettings[settingName] = _missingValueValue;
				return false;
			}
			finally
			{
				_readerWriterLock.ExitWriteLock();
			}
		}
		if (flag)
		{
			value = (T)(object)ConfigHelper.ProcessValueString(value3.Value);
			return true;
		}
		if (typeof(T) != value3.DataType)
		{
			Log.TraceTag(5793614u, (LogCategory)389, Log.Level.Error, "Requested setting {0} as type {1}, but config says its type is {2}.  Stack trace: {3}", value3.Name, typeof(T).FullName, value3.DataType.FullName, new StackTrace());
			if (!flag3)
			{
				_readerWriterLock.EnterWriteLock();
				try
				{
					_processedSettings[settingName] = _wrongTypeQueriedValue;
				}
				finally
				{
					_readerWriterLock.ExitWriteLock();
				}
			}
			return false;
		}
		_readerWriterLock.EnterWriteLock();
		try
		{
			if (_processedSettings.TryGetValue(settingName, out var value4))
			{
				if (value4 == _reinterpretStringValue)
				{
					value = (T)(object)ConfigHelper.ProcessValueString(value3.Value);
					return true;
				}
				if (value4 != _wrongTypeQueriedValue)
				{
					return ValueAs<T>(settingName, value4, out value);
				}
			}
			return ProcessAndCacheValue<T>(value3, out value);
		}
		finally
		{
			_readerWriterLock.ExitWriteLock();
		}
	}

	public virtual bool TryGetOverride<T>(string settingName, out T value)
	{
		value = default(T);
		if (_rawOverrideSettings == null)
		{
			RefreshOverrides();
		}
		_readerWriterLock.EnterReadLock();
		if (_rawOverrideSettings != null && _rawOverrideSettings.ContainsKey(settingName))
		{
			return TryGetValueReadLocked<T>(settingName, out value);
		}
		_readerWriterLock.ExitReadLock();
		return false;
	}

	public virtual bool TryGetValueFromSettingAssembly<T>(string fullyQualifiedSettingsAssemblyPropertyName, out T value)
	{
		bool flag = false;
		value = default(T);
		int num = fullyQualifiedSettingsAssemblyPropertyName.IndexOf(',');
		if (num > 0)
		{
			try
			{
				string text = fullyQualifiedSettingsAssemblyPropertyName.Substring(0, num);
				string text2 = fullyQualifiedSettingsAssemblyPropertyName.Substring(checked(num + 1));
				if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
				{
					Type type = Type.GetType(text2, throwOnError: false, ignoreCase: true);
					if (type == null && HostEnvironment.DefinitionsAdapter != null)
					{
						Log.TraceTag(7620616u, (LogCategory)389, Log.Level.Verbose, "The specified Type is not available in the current AppDomain. Attempting to find via DefinitionsAdapter: {0}", text2);
						type = Type.GetType(text2, (AssemblyName name) => HostEnvironment.DefinitionsAdapter.GetOsiDefinitions().Assemblies.FirstOrDefault((Assembly x) => StringComparer.InvariantCultureIgnoreCase.Equals(x.GetName().Name, name.FullName)), null, throwOnError: false, ignoreCase: true);
					}
					if (type == null)
					{
						Log.TraceTag(5793615u, (LogCategory)389, Log.Level.Error, "Unable to find Type defined in 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
					}
					else
					{
						PropertyInfo property = type.GetProperty(text, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty);
						if (property == null)
						{
							Log.TraceTag(5793616u, (LogCategory)389, Log.Level.Error, "Unable to find Setting Property defined in 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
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
									Log.TraceTag(5793617u, (LogCategory)389, Log.Level.Verbose, "Successful request for setting based on a 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
									flag = true;
								}
								else
								{
									Log.TraceTag(5793618u, (LogCategory)389, Log.Level.Error, "Found property {0}, however the defined type {1} does not match the requested type {0}", text, obj2.GetType().FullName, typeof(T).FullName);
								}
							}
							else if (value2 is T)
							{
								value = (T)value2;
								Log.TraceTag(5793619u, (LogCategory)389, Log.Level.Verbose, "Successful request for setting based on a 'Fully Qualified Settings Assembly Property Name': {0}", fullyQualifiedSettingsAssemblyPropertyName);
								flag = true;
							}
							else
							{
								Log.TraceTag(5793620u, (LogCategory)389, Log.Level.Error, "Found property {0}, however the defined type {1} does not match the requested type {0}", text, value2.GetType().FullName, typeof(T).FullName);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(5793621u, (LogCategory)389, Log.Level.Error, "Exception encountered attempting to retrieve setting from 'Fully Qualified Settings Assembly Property Name': '{0}' Exception: {1}", fullyQualifiedSettingsAssemblyPropertyName, ex);
			}
			if (!flag)
			{
				Log.TraceTag(5793622u, (LogCategory)389, Log.Level.Warning, "Unsuccessful request for setting based on a 'Fully Qualified Settings Assembly Property Name': '{0}'.  Going to attempt a lookup based on simple setting name.", fullyQualifiedSettingsAssemblyPropertyName);
			}
		}
		return flag;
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
		if (!RuntimeSettings.Instance.IsProduction.TryGetCurrentValue(out var value))
		{
			return true;
		}
		return value;
	}

	public virtual string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		return binary;
	}

	public Type GetTypeOfSetting(string settingName)
	{
		if (_rawSettings == null)
		{
			EnsureSettingsLoaded();
		}
		if (_rawOverrideSettings == null)
		{
			RefreshOverrides();
		}
		_readerWriterLock.EnterReadLock();
		try
		{
			if (!_rawOverrideSettings.TryGetValue(settingName, out var value) && !_rawSettings.TryGetValue(settingName, out value))
			{
				return null;
			}
			return value.DataType;
		}
		finally
		{
			_readerWriterLock.ExitReadLock();
		}
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_readerWriterLock.Dispose();
		}
	}

	protected void RefreshOverrides()
	{
		if (_overridesReaderFactory == null)
		{
			if (_rawOverrideSettings == null)
			{
				_rawOverrideSettings = new Dictionary<string, TextSetting>(StringComparer.OrdinalIgnoreCase);
			}
			return;
		}
		if (_rawSettings == null)
		{
			EnsureSettingsLoaded();
		}
		_readerWriterLock.EnterWriteLock();
		List<TextSetting> list = new List<TextSetting>();
		bool flag = _rawOverrideSettings == null;
		try
		{
			if (_rawOverrideSettings == null)
			{
				_rawOverrideSettings = new Dictionary<string, TextSetting>(StringComparer.OrdinalIgnoreCase);
			}
			ITextSettingReader textSettingReader = _overridesReaderFactory();
			if (textSettingReader == null)
			{
				Log.TraceTag(5793626u, (LogCategory)389, Log.Level.Warning, "Overrides data reader factory produced no reader");
				return;
			}
			if (!flag && textSettingReader.EffectiveConfigurationTime.Equals(EffectiveConfigurationTime))
			{
				Log.TraceTag(5793627u, (LogCategory)389, Log.Level.Verbose, "Skipping load, reader EffectiveConfigurationTime matches current EffectiveConfigurationTime ({0})", EffectiveConfigurationTime);
				return;
			}
			Dictionary<string, TextSetting> dictionary = ReadRawSettings(textSettingReader);
			ConvertSkuSpecificValues(dictionary);
			foreach (KeyValuePair<string, TextSetting> item in dictionary)
			{
				string key = item.Key;
				TextSetting value = item.Value;
				TextSetting value3;
				if (_rawOverrideSettings.TryGetValue(key, out var value2))
				{
					if (value2.DataType == value.DataType && StringComparer.Ordinal.Equals(value2.Value, value.Value))
					{
						Log.TraceTag(5793628u, (LogCategory)389, Log.Level.Verbose, "Setting '{0}' is present in the overrides list with the same value and data type as before, not re-notifying", key);
						continue;
					}
					if (value2.DataType != value.DataType)
					{
						Log.TraceTag(5793629u, (LogCategory)389, Log.Level.Warning, "Setting DataType Change: Setting '{0}' was previously overridden with DataType [{1}], now is overridden with DataType [{2}] and value [{3}]", key, value2.DataType.FullName, value.DataType.FullName, value.Value);
					}
					else
					{
						Log.TraceTag(5793630u, (LogCategory)389, Log.Level.Verbose, "Setting Value Change: Setting '{0}' was previously overridden with value [{1}], now it's overridden with a value [{2}]", key, value2.Value, value.Value);
					}
				}
				else if (_rawSettings.TryGetValue(key, out value3))
				{
					if (value3.DataType != value.DataType)
					{
						Log.TraceTag(5793631u, (LogCategory)389, Log.Level.Warning, "Setting DataType Change: Setting '{0}' was defined at compile time with DataType [{1}], now is overridden with DataType [{2}], and value [{3}]", key, value3.DataType.FullName, value.DataType.FullName, value.Value);
					}
					else
					{
						Log.TraceTag(5793632u, (LogCategory)389, Log.Level.Info, "Setting Value Change: Setting '{0}' is no longer using the compile-time value.  Compile-time value: [{1}], New value being used: [{2}]", key, value3.Value, value.Value);
					}
				}
				else
				{
					Log.TraceTag(5793633u, (LogCategory)389, Log.Level.Info, "Setting '{0}' was not previously defined, it is now overridden with DataType [{1}] and value [{2}]", key, value.DataType.FullName, value.Value);
				}
				_processedSettings.Remove(key);
				list.Add(value);
			}
			foreach (KeyValuePair<string, TextSetting> rawOverrideSetting in _rawOverrideSettings)
			{
				string key2 = rawOverrideSetting.Key;
				if (!dictionary.ContainsKey(key2))
				{
					Log.TraceTag(5793634u, (LogCategory)389, Log.Level.Info, "Setting '{0}' was present in the last overrides list, but is no longer, reverting to compile-time value", key2);
					_processedSettings.Remove(key2);
					list.Add(rawOverrideSetting.Value);
				}
			}
			_configEffectiveTime = textSettingReader.EffectiveConfigurationTime;
			_rawOverrideSettings = dictionary;
			Log.TraceTag(5793635u, (LogCategory)389, Log.Level.Info, "Done processing configuration changes, EffectiveConfigurationTime is now {0}", _configEffectiveTime);
		}
		finally
		{
			_readerWriterLock.ExitWriteLock();
		}
		Log.TraceTag(5793664u, (LogCategory)389, Log.Level.Info, "Finished processing settings overrides. {0} setting(s) were modified which had already been read: {1}", list.Count, string.Join(", ", from a in list
			select a.Name into a
			orderby a
			select a));
		if (!flag)
		{
			FireUpdateEvents(list);
		}
	}

	private void FireUpdateEvents(IEnumerable<TextSetting> toNotify)
	{
		if (SupportsSettingsUpdateNotifications)
		{
			if (this.SettingsUpdated == null)
			{
				Log.TraceTag(5793665u, (LogCategory)389, Log.Level.Verbose, "Settings updated, but no one has requested the SettingsUpdated notification");
			}
			else
			{
				Log.TraceTag(5793666u, (LogCategory)389, Log.Level.Info, "Raising generic SettingsUpdated event");
				this.SettingsUpdated(this, EventArgs.Empty);
			}
			if (this.OnSettingChanged != null)
			{
				using (new CorrelationStarter())
				{
					foreach (TextSetting item in toNotify)
					{
						SettingChangedEventArgs e = new SettingChangedEventArgs(item.Name);
						Log.TraceTag(5793668u, (LogCategory)389, Log.Level.Info, "Raising OnSettingChanged for setting {0}", item.Name);
						this.OnSettingChanged(this, e);
						if (e.Cancelled)
						{
							Log.TraceTag(5793669u, (LogCategory)389, Log.Level.Warning, "Change notification was cancelled");
							if (HostingEnvironment.IsHosted)
							{
								Log.TraceTag(5793670u, (LogCategory)389, Log.Level.Info, "Hosted runtime detected, requesting AppDomain reload");
								HttpRuntime.UnloadAppDomain();
							}
							else
							{
								Log.TraceTag(5793671u, (LogCategory)389, Log.Level.Info, "Exiting process");
								Environment.Exit(1);
							}
						}
					}
					return;
				}
			}
			Log.TraceTag(5793667u, (LogCategory)389, Log.Level.Verbose, "Settings updated, but no one has requested the OnSettingChanged notifications");
		}
		else
		{
			bool flag = false;
			if (this.SettingsUpdated != null)
			{
				flag = true;
				Log.TraceTag(5793672u, (LogCategory)389, Log.Level.Warning, "A SettingsUpdated event would be fired if the adapter supported it");
			}
			if (this.OnSettingChanged != null)
			{
				flag = true;
				Log.TraceTag(5793673u, (LogCategory)389, Log.Level.Warning, "OnSettingsUpdated event(s) would be fired if the adapter supported it");
			}
			if (!flag)
			{
				Log.TraceTag(5793674u, (LogCategory)389, Log.Level.Verbose, "Adapter reports it does not support update notifications, and no one asked for them.");
			}
		}
	}

	private void EnsureSettingsLoaded()
	{
		if (_rawSettings != null)
		{
			return;
		}
		_readerWriterLock.EnterWriteLock();
		try
		{
			if (_rawSettings != null)
			{
				return;
			}
			ITextSettingReader textSettingReader = _dataReaderFactory();
			if (textSettingReader == null)
			{
				throw new InvalidOperationException("Data Reader Factory returned a null reader");
			}
			if (_configEffectiveTime == DateTime.MinValue)
			{
				_configEffectiveTime = textSettingReader.EffectiveConfigurationTime;
			}
			Dictionary<string, TextSetting> dictionary = ReadRawSettings(textSettingReader);
			if (_agentSpecificDataReaderFactory != null)
			{
				ITextSettingReader textSettingReader2 = _agentSpecificDataReaderFactory();
				if (textSettingReader2 != null)
				{
					foreach (KeyValuePair<string, TextSetting> item in ReadRawSettings(textSettingReader2))
					{
						dictionary[item.Key] = item.Value;
					}
				}
			}
			ConvertSkuSpecificValues(dictionary);
			_rawSettings = dictionary;
		}
		finally
		{
			_readerWriterLock.ExitWriteLock();
		}
	}

	protected static Dictionary<string, TextSetting> ReadRawSettings(ITextSettingReader reader)
	{
		Dictionary<string, TextSetting> dictionary = new Dictionary<string, TextSetting>(StringComparer.OrdinalIgnoreCase);
		foreach (TextSetting item in ReadFilteredSettings(reader))
		{
			if (!dictionary.ContainsKey(item.Name))
			{
				dictionary.Add(item.Name, item);
				continue;
			}
			Log.TraceTag(5793675u, (LogCategory)389, Log.Level.Spam, "Duplicate setting: {0}", item.Name);
		}
		return dictionary;
	}

	private static IEnumerable<TextSetting> ReadFilteredSettings(ITextSettingReader reader)
	{
		foreach (TextSetting item in reader.ReadSettings())
		{
			if (item == null)
			{
				Log.TraceTag(5793676u, (LogCategory)389, Log.Level.Error, "Reader (of type {0}) returned a null setting", reader.GetType().FullName);
			}
			else if (string.IsNullOrEmpty(item.Name))
			{
				Log.TraceTag(5793677u, (LogCategory)389, Log.Level.Error, "Reader (of type {0}) returned a setting with no name", reader.GetType().FullName);
			}
			else if (item.DataType == null)
			{
				Log.TraceTag(5793678u, (LogCategory)389, Log.Level.Error, "Setting {0} provided by reader of type {1} has no data type", item.Name, reader.GetType().FullName);
			}
			else
			{
				yield return item;
			}
		}
	}

	private static bool ValueAs<T>(string settingName, object valueIn, out T valueOut)
	{
		if (valueIn is T)
		{
			valueOut = (T)valueIn;
			return true;
		}
		Log.TraceTag(5793679u, (LogCategory)389, Log.Level.Error, "Requested setting {0} as type {1}, but the precomputed value is of type {2}.  Stack trace: {3}", settingName, typeof(T).FullName, (valueIn == null) ? "(null value)" : valueIn.GetType().FullName, new StackTrace());
		valueOut = default(T);
		return false;
	}

	private bool ProcessAndCacheValue<T>(TextSetting toProcess, out T value)
	{
		Log.ShipAssertTag(5793680u, (LogCategory)389, _readerWriterLock.IsWriteLockHeld, "ProcessAndCacheValue was called without the writer lock held");
		if (typeof(T).Equals(typeof(List<string>)) || typeof(T).Equals(typeof(Dictionary<string, string>)))
		{
			if (IniConfigAdapter.TryGetListOrDictionaryFromString<T>(toProcess.Value, out value))
			{
				_processedSettings[toProcess.Name] = value;
				return true;
			}
			return false;
		}
		if (typeof(T) == typeof(TimeSpan))
		{
			if (TimeSpan.TryParse(toProcess.Value, out var result))
			{
				value = (T)Convert.ChangeType(result, typeof(T), CultureInfo.InvariantCulture);
				return true;
			}
			value = default(T);
			return false;
		}
		if (typeof(T).Equals(typeof(string)))
		{
			string text = ConfigHelper.ProcessValueString(toProcess.Value);
			value = (T)(object)text;
			if (StringComparer.Ordinal.Equals(toProcess.Value, text))
			{
				_processedSettings[toProcess.Name] = text;
			}
			else
			{
				_processedSettings[toProcess.Name] = _reinterpretStringValue;
			}
			return true;
		}
		try
		{
			value = (T)((IConvertible)toProcess.Value).ToType(typeof(T), (IFormatProvider)CultureInfo.InvariantCulture);
			_processedSettings[toProcess.Name] = value;
			return true;
		}
		catch (FormatException)
		{
			Log.TraceTag(5793681u, (LogCategory)389, Log.Level.Warning, "Format exception was thrown when trying to retrieve setting '{0}' as type {1} with value {2}", toProcess.Name, typeof(T).FullName, toProcess.Value);
		}
		value = default(T);
		return false;
	}

	private void ConvertSkuSpecificValues(IDictionary<string, TextSetting> settings)
	{
		if (settings == null || settings.Count < 1 || _processingSkuSpecificSettings)
		{
			return;
		}
		_processingSkuSpecificSettings = true;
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
				Log.TraceTag(5793682u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in ConvertSkuSpecificValues {0}", ex);
				return;
			}
			catch (IOException ex2)
			{
				Log.TraceTag(5793683u, (LogCategory)389, Log.Level.Error, "TryGetClusterSpecificValue failed in ConvertSkuSpecificValues {0}", ex2);
				return;
			}
			string text = "_SKU_PREFIX_" + value + "_SKU_SUFFIX_";
			text = text.ToUpperInvariant();
			Dictionary<string, TextSetting> dictionary = new Dictionary<string, TextSetting>();
			foreach (KeyValuePair<string, TextSetting> setting in settings)
			{
				if (setting.Key.Length >= checked(text.Length + 1) && setting.Key.StartsWith(text, StringComparison.Ordinal))
				{
					string key = setting.Key.Substring(text.Length);
					dictionary[key] = setting.Value;
				}
			}
			foreach (KeyValuePair<string, TextSetting> item in dictionary)
			{
				settings[item.Key] = item.Value;
			}
		}
		finally
		{
			_processingSkuSpecificSettings = false;
		}
	}
}
