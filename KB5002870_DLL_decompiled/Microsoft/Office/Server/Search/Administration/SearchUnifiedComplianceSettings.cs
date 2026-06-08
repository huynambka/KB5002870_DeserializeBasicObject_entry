using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SearchUnifiedComplianceSettings : SPAutoSerializingObject
{
	internal delegate T GetSettingDelegate<T>();

	internal delegate void SetSettingDelegaet<T>(string settingName, T settingValue);

	internal class SearchUnifiedComplianceSettingInfo<T>
	{
		private T minimumValue;

		private T maximumValue;

		internal Type SettingType;

		internal SearchServiceApplication.BackupRestoreProperties BackupRestorePropertyName;

		internal T DefaulValue;

		internal bool HasMinimumValue;

		internal bool HasMaximumValue;

		internal GetSettingDelegate<T> GetSettingFunc;

		internal SetSettingDelegaet<T> SetSettingFunc;

		internal T MinimumValue
		{
			get
			{
				return minimumValue;
			}
			set
			{
				if (!(value is IComparable))
				{
					ULS.SendTraceTag(18634565u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Cannot set minimum value for setting because the type {0} is not IComparable.", typeof(T).FullName);
				}
				else
				{
					HasMinimumValue = true;
					minimumValue = value;
				}
			}
		}

		internal T MaximumValue
		{
			get
			{
				return maximumValue;
			}
			set
			{
				if (!(value is IComparable))
				{
					ULS.SendTraceTag(18634566u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Cannot set maximum value for setting because the type {0} is not IComparable.", typeof(T).FullName);
				}
				else
				{
					HasMaximumValue = true;
					maximumValue = value;
				}
			}
		}
	}

	internal const string ObjectName = "SearchUnifiedComplianceSettings";

	internal const string Setting_DlpExpressLane_DiscoveryEndpoint = "DlpExpressLaneClient_ServiceDiscoveryEndpoint";

	internal const string Setting_DlpExpressLane_ProcessTimeSpan = "DlpExpressLaneClient_ProcessTimeSpan";

	internal const string Setting_DlpExpressLane_WebRequestTimeout = "DlpExpressLaneClient_WebRequestTimeout";

	internal const string Setting_DlpExpressLane_FrontEndUriCacheTimeout = "DlpExpressLaneClient_FrontEndUriCacheTimeout";

	internal const string Setting_DlpExpressLane_DocRecordsCacheTimeout = "DlpExpressLaneClient_DocRecordsCacheTimeout";

	internal const string Setting_DlpExpressLane_DocRecordsCacheSize = "DlpExpressLaneClient_DocRecordsCacheMaxBufferSize";

	internal const string Setting_DlpExpressLane_FrontEndEndpoint = "DlpExpressLane_FrontEndEndpoint";

	internal const string Setting_DlpExpressLane_CertThumbprint = "DlpExpressLane_CertThumbprint";

	internal const string Setting_CustomClassification_DefinitionMaxSizeInKb = "CustomClassifition_DefinitionMaxSizeInKb";

	internal const string Setting_SqlCommandTimeoutInSeconds = "UnifiedCompliance_SqlCommandTimeoutInSeconds";

	internal static readonly int Defaults_DlpExpressLane_ProcessTimeSpanInSeconds = 3600;

	internal static readonly int Defaults_DlpExpressLane_WebRequestTimeoutInMsec = 5000;

	internal static readonly int Defaults_DlpExpressLane_FrontEndUriCacheTimeoutInMsec = 3600000;

	internal static readonly int Defaults_DlpExpressLane_DocRecordsCacheTimeoutInMsec = 5000;

	internal static readonly int Defaults_DlpExpressLane_DocRecordsCacheMaxSizeInBytes = 100000;

	internal static readonly int Defaults_CustomClassification_DefinitionMaxSizeInKb = 20480;

	internal static readonly int MaxValue_CustomClassification_DefinitionMaxSizeInKb = 51200;

	internal static readonly int Defaults_SqlCommandTimeoutInSeconds = 30;

	private static object lockObject = new object();

	private static bool staticInitialized = false;

	[Persisted]
	private Uri dlpExpressLaneDiscoveryEndpoint;

	[Persisted]
	private int dlpExpressLaneProcessTimeSpan = Defaults_DlpExpressLane_ProcessTimeSpanInSeconds;

	[Persisted]
	private int dlpExpressLaneWebRequestTimeoutInMsec = Defaults_DlpExpressLane_WebRequestTimeoutInMsec;

	[Persisted]
	private int dlpExpressLaneFrontEndUriCacheTimeoutInMsec = Defaults_DlpExpressLane_FrontEndUriCacheTimeoutInMsec;

	[Persisted]
	private int dlpExpressLaneDocRecordsCacheTimeoutInMsec = Defaults_DlpExpressLane_DocRecordsCacheTimeoutInMsec;

	[Persisted]
	private int dlpExpressLaneDocRecordsCacheSizeInBytes = Defaults_DlpExpressLane_DocRecordsCacheMaxSizeInBytes;

	[Persisted]
	private Uri dlpExpressLaneFrontEndEndpoint;

	[Persisted]
	private string dlpExpressLaneCertThumbprint;

	[Persisted]
	private int customSensitiveTypeDefinitionMaxSizeInKb = Defaults_CustomClassification_DefinitionMaxSizeInKb;

	[Persisted]
	private int sqlCommandTimeoutInSeconds = Defaults_SqlCommandTimeoutInSeconds;

	[Persisted]
	private int dlpClassificationCacheItemExpirationMinutes = 60;

	[Persisted]
	private int dlpClassificationCacheMaxCachedItemNumber = 100;

	[Persisted]
	private int dlpClassificationCacheRefreshIntervalSeconds = 900;

	private bool instanceInitialized;

	private HashSet<SearchServiceApplication.BackupRestoreProperties> dirtyConfigProperties;

	private readonly Dictionary<string, SearchUnifiedComplianceSettingInfo<object>> allComplianceSettings = new Dictionary<string, SearchUnifiedComplianceSettingInfo<object>>(StringComparer.OrdinalIgnoreCase);

	internal IDictionary<string, SearchUnifiedComplianceSettingInfo<object>> AllComplianceSettingDefinitions => allComplianceSettings;

	public T GetSetting<T>(string settingName)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentNullException("settingName");
		}
		if (!allComplianceSettings.TryGetValue(settingName, out var value))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Setting {0} is unknown", new object[1] { settingName }));
		}
		object obj = value.GetSettingFunc();
		if (obj == null)
		{
			return default(T);
		}
		if (obj.GetType() != typeof(T))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Value of setting {0} has invalid type. Expect:{1}, Actual:{2}", new object[3]
			{
				settingName,
				typeof(T).FullName,
				obj.GetType().FullName
			}));
		}
		return (T)obj;
	}

	public void SetSetting<T>(string settingName, T newValue)
	{
		if (string.IsNullOrEmpty(settingName))
		{
			throw new ArgumentNullException("settingName");
		}
		if (!allComplianceSettings.TryGetValue(settingName, out var value))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Setting {0} is unknown", new object[1] { settingName }));
		}
		value.SetSettingFunc(settingName, newValue);
	}

	internal void EnsureInitialization(SearchServiceApplication ssa, List<SearchSetting> searchSettings, HashSet<SearchServiceApplication.BackupRestoreProperties> dirtyConfigProperties)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		if (searchSettings == null)
		{
			throw new ArgumentNullException("searchSettings");
		}
		if (dirtyConfigProperties == null)
		{
			throw new ArgumentNullException("dirtyConfigProperties");
		}
		if (!instanceInitialized)
		{
			instanceInitialized = true;
			if (this.dirtyConfigProperties != null && this.dirtyConfigProperties.Count > 0)
			{
				ULS.SendTraceTag(18360003u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "Collection for dirty compliance settings is not empty when initializing. Discarding unsaved changes...");
			}
			this.dirtyConfigProperties = dirtyConfigProperties;
			CreateAllSettingDefinitions();
		}
		if (staticInitialized)
		{
			return;
		}
		lock (lockObject)
		{
			if (staticInitialized)
			{
				return;
			}
			ULS.SendTraceTag(18360004u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Initialize SearchUnifiedComplianceSettings...");
			foreach (KeyValuePair<string, SearchUnifiedComplianceSettingInfo<object>> allComplianceSetting in allComplianceSettings)
			{
				string key = allComplianceSetting.Key;
				SearchUnifiedComplianceSettingInfo<object> value = allComplianceSetting.Value;
				if (value.SettingType == typeof(int))
				{
					searchSettings.Add(new IntegerSearchSetting(ssa, SearchSetting.SearchSettingDatabaseType.Config, key, (int)value.DefaulValue, value.HasMinimumValue ? ((int)value.MinimumValue) : 0, value.HasMaximumValue ? ((int)value.MaximumValue) : int.MaxValue));
				}
				else if (value.SettingType == typeof(string))
				{
					searchSettings.Add(new StringSearchSetting(ssa, SearchSetting.SearchSettingDatabaseType.Config, key, (string)value.DefaulValue));
				}
				else if (value.SettingType == typeof(bool))
				{
					searchSettings.Add(new BooleanSearchSetting(ssa, SearchSetting.SearchSettingDatabaseType.Config, key, (bool)value.DefaulValue));
				}
				else if (value.SettingType == typeof(Uri))
				{
					Uri uri = value.DefaulValue as Uri;
					searchSettings.Add(new StringSearchSetting(ssa, SearchSetting.SearchSettingDatabaseType.Config, key, (uri == null) ? null : uri.ToString()));
				}
				else
				{
					ULS.SendTraceTag(18491157u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Setting {0} has a type '{1}' which is not supported. It must be string, int, bool or Uri.", key, value.SettingType.FullName);
				}
			}
			staticInitialized = true;
		}
	}

	internal void StoreConfigurationSettingsInAdminDB(SearchServiceApplication ssa, bool checkPerPropertyFlag)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		VerifyInitializationOrThrow();
		ULS.SendTraceTag(18360005u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchUnifiedComplianceSettings::StoreConfigurationSettingsInAdminDB started.");
		foreach (KeyValuePair<string, SearchUnifiedComplianceSettingInfo<object>> allComplianceSetting in allComplianceSettings)
		{
			string key = allComplianceSetting.Key;
			SearchUnifiedComplianceSettingInfo<object> value = allComplianceSetting.Value;
			if (checkPerPropertyFlag && !dirtyConfigProperties.Contains(value.BackupRestorePropertyName))
			{
				continue;
			}
			if (value.SettingType == typeof(int))
			{
				SearchAdminUtils.SetIntegerProperty(ssa, key, (int)value.GetSettingFunc());
			}
			else if (value.SettingType == typeof(string))
			{
				SearchAdminUtils.SetStringProperty(ssa, key, (string)value.GetSettingFunc());
			}
			else if (value.SettingType == typeof(bool))
			{
				SearchAdminUtils.SetBoolProperty(ssa, key, (bool)value.GetSettingFunc());
			}
			else
			{
				if (!(value.SettingType == typeof(Uri)))
				{
					ULS.SendTraceTag(18491158u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Setting {0} has a type '{1}' which is not supported. It must be string, int, bool or Uri.", key, value.SettingType.FullName);
					continue;
				}
				Uri uri = value.GetSettingFunc() as Uri;
				SearchAdminUtils.SetStringProperty(ssa, key, (uri == null) ? null : uri.ToString());
			}
			dirtyConfigProperties.Remove(value.BackupRestorePropertyName);
		}
	}

	internal void LoadConfigSettingsFromAdminDB(SearchServiceApplication ssa)
	{
		if ((SPPersistedObject)(object)ssa == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("ssa");
		}
		VerifyInitializationOrThrow();
		ULS.SendTraceTag(18360006u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SearchUnifiedComplianceSettings::LoadConfigSettingsFromAdminDB started.");
		foreach (KeyValuePair<string, SearchUnifiedComplianceSettingInfo<object>> allComplianceSetting in allComplianceSettings)
		{
			string key = allComplianceSetting.Key;
			SearchUnifiedComplianceSettingInfo<object> value = allComplianceSetting.Value;
			if (value.SettingType == typeof(int))
			{
				int intVal = (int)value.GetSettingFunc();
				SearchAdminUtils.TryGetIntegerProperty(ssa, key, ref intVal);
				value.SetSettingFunc(key, intVal);
			}
			else if (value.SettingType == typeof(string))
			{
				string strVal = (string)value.GetSettingFunc();
				SearchAdminUtils.TryGetStringProperty(ssa, key, ref strVal);
				value.SetSettingFunc(key, strVal);
			}
			else if (value.SettingType == typeof(bool))
			{
				bool boolVal = (bool)value.GetSettingFunc();
				SearchAdminUtils.TryGetBoolProperty(ssa, key, ref boolVal);
				value.SetSettingFunc(key, boolVal);
			}
			else if (value.SettingType == typeof(Uri))
			{
				Uri uri = (Uri)value.GetSettingFunc();
				string strVal2 = ((uri == null) ? null : uri.ToString());
				SearchAdminUtils.TryGetStringProperty(ssa, key, ref strVal2);
				try
				{
					if (string.IsNullOrEmpty(strVal2))
					{
						value.SetSettingFunc(key, null);
						continue;
					}
					Uri settingValue = new Uri(strVal2);
					value.SetSettingFunc(key, settingValue);
				}
				catch (UriFormatException ex)
				{
					ULS.SendTraceTag(18634562u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "LoadConfigSettingsFromAdminDB: Uri string '{1}' from AdminDB for Setting {0} is invalid. Skip loading the value. Exception:{2}", key, strVal2, ex);
				}
			}
			else
			{
				ULS.SendTraceTag(18491159u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Setting {0} has a type '{1}' which is not supported. It must be string, int, bool or Uri.", key, value.SettingType.FullName);
			}
		}
	}

	private void CreateAllSettingDefinitions()
	{
		allComplianceSettings["DlpExpressLaneClient_ServiceDiscoveryEndpoint"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(Uri),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneDiscoveryEndpoint,
			DefaulValue = null,
			GetSettingFunc = () => dlpExpressLaneDiscoveryEndpoint,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (Uri)newValue, ref dlpExpressLaneDiscoveryEndpoint);
			}
		};
		allComplianceSettings["DlpExpressLaneClient_ProcessTimeSpan"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneProcessTimeSpan,
			DefaulValue = Defaults_DlpExpressLane_ProcessTimeSpanInSeconds,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpExpressLaneProcessTimeSpan,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpExpressLaneProcessTimeSpan);
			}
		};
		allComplianceSettings["DlpExpressLaneClient_WebRequestTimeout"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneWebRequestTimeout,
			DefaulValue = Defaults_DlpExpressLane_WebRequestTimeoutInMsec,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpExpressLaneWebRequestTimeoutInMsec,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpExpressLaneWebRequestTimeoutInMsec);
			}
		};
		allComplianceSettings["DlpExpressLaneClient_FrontEndUriCacheTimeout"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneFrontEndUriCacheTimeout,
			DefaulValue = Defaults_DlpExpressLane_FrontEndUriCacheTimeoutInMsec,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpExpressLaneFrontEndUriCacheTimeoutInMsec,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpExpressLaneFrontEndUriCacheTimeoutInMsec);
			}
		};
		allComplianceSettings["DlpExpressLaneClient_DocRecordsCacheTimeout"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneDocRecordsCacheTimeout,
			DefaulValue = Defaults_DlpExpressLane_DocRecordsCacheTimeoutInMsec,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpExpressLaneDocRecordsCacheTimeoutInMsec,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpExpressLaneDocRecordsCacheTimeoutInMsec);
			}
		};
		allComplianceSettings["DlpExpressLaneClient_DocRecordsCacheMaxBufferSize"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneDocRecordsCacheSize,
			DefaulValue = Defaults_DlpExpressLane_DocRecordsCacheMaxSizeInBytes,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpExpressLaneDocRecordsCacheSizeInBytes,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpExpressLaneDocRecordsCacheSizeInBytes);
			}
		};
		allComplianceSettings["DlpExpressLane_FrontEndEndpoint"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(Uri),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneFrontEndEndpoint,
			DefaulValue = null,
			GetSettingFunc = () => dlpExpressLaneFrontEndEndpoint,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (Uri)newValue, ref dlpExpressLaneFrontEndEndpoint);
			}
		};
		allComplianceSettings["DlpExpressLane_CertThumbprint"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(string),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceDlpExpressLaneCertThumbprint,
			DefaulValue = null,
			GetSettingFunc = () => dlpExpressLaneCertThumbprint,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (string)newValue, ref dlpExpressLaneCertThumbprint);
			}
		};
		allComplianceSettings["CustomClassifition_DefinitionMaxSizeInKb"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceCustomSensitiveTypeDefinitionMaxSize,
			DefaulValue = Defaults_CustomClassification_DefinitionMaxSizeInKb,
			MinimumValue = 1,
			MaximumValue = MaxValue_CustomClassification_DefinitionMaxSizeInKb,
			GetSettingFunc = () => customSensitiveTypeDefinitionMaxSizeInKb,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref customSensitiveTypeDefinitionMaxSizeInKb);
			}
		};
		allComplianceSettings["UnifiedCompliance_SqlCommandTimeoutInSeconds"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceSqlCommandTimeoutInSeconds,
			DefaulValue = Defaults_SqlCommandTimeoutInSeconds,
			MinimumValue = 1,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => sqlCommandTimeoutInSeconds,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref sqlCommandTimeoutInSeconds);
			}
		};
		allComplianceSettings["ClassificationCache_ItemExpirationMinutes"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceClassificationCacheItemExpirationMinutes,
			DefaulValue = 60,
			MinimumValue = 0,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpClassificationCacheItemExpirationMinutes,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpClassificationCacheItemExpirationMinutes);
			}
		};
		allComplianceSettings["ClassificationCache_MaxCachedItemNumber"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceClassificationCacheMaxCachedItemNumber,
			DefaulValue = 100,
			MinimumValue = 1,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpClassificationCacheMaxCachedItemNumber,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpClassificationCacheMaxCachedItemNumber);
			}
		};
		allComplianceSettings["ClassificationCache_RefeshIntervalSeconds"] = new SearchUnifiedComplianceSettingInfo<object>
		{
			SettingType = typeof(int),
			BackupRestorePropertyName = SearchServiceApplication.BackupRestoreProperties.ComplianceClassificationCacheRefeshIntervalSeconds,
			DefaulValue = 900,
			MinimumValue = 1,
			MaximumValue = int.MaxValue,
			GetSettingFunc = () => dlpClassificationCacheRefreshIntervalSeconds,
			SetSettingFunc = delegate(string settingName, object newValue)
			{
				SetSetting(settingName, (int)newValue, ref dlpClassificationCacheRefreshIntervalSeconds);
			}
		};
	}

	private void VerifyInitializationOrThrow()
	{
		if (!staticInitialized)
		{
			throw new InvalidOperationException("EnsureInitialization() needs to be invoked before this operation.");
		}
		if (dirtyConfigProperties == null)
		{
			throw new InvalidOperationException("dirtyConfigProperties should not be null after initialization");
		}
	}

	private void SetSetting<T>(string settingName, T newValue, ref T persistedField)
	{
		try
		{
			VerifyInitializationOrThrow();
			if (!allComplianceSettings.TryGetValue(settingName, out var value))
			{
				ULS.SendTraceTag(18491160u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "Could not find setting {0} in the dictionary. Skip setting value.", settingName);
				return;
			}
			object obj = value.GetSettingFunc();
			if (obj != null && obj.Equals(newValue))
			{
				ULS.SendTraceTag(18491161u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "New value of setting '{0}' is '{1}', which is same as the old value, skip updating.", settingName, newValue);
				return;
			}
			if (value.HasMinimumValue || value.HasMaximumValue)
			{
				IComparable comparable = (IComparable)(object)newValue;
				if (value.HasMinimumValue && comparable != null && comparable.CompareTo(value.MinimumValue) < 0)
				{
					ULS.SendTraceTag(18634563u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "New value of setting '{0}' is '{1}', which is smaller than the allowed minimum value '{2}', skip updating.", settingName, newValue, value.MinimumValue);
					return;
				}
				if (value.HasMaximumValue && comparable != null && comparable.CompareTo(value.MaximumValue) > 0)
				{
					ULS.SendTraceTag(18634564u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "New value of setting '{0}' is '{1}', which is larger than the allowed maximum value '{2}', skip updating.", settingName, newValue, value.MaximumValue);
					return;
				}
			}
			ULS.SendTraceTag(18491162u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Attempt to update value of setting '{0}' from '{1}' to '{2}'.", settingName, obj, newValue);
			persistedField = newValue;
			dirtyConfigProperties.Add(value.BackupRestorePropertyName);
			ULS.SendTraceTag(18491164u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "Updated setting {0} to {1} successfully.", settingName, newValue);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(18704074u, ULSCat.msoulscat_SEARCH_Admin, ex);
		}
	}
}
