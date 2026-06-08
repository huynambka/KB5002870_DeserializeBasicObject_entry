using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using Microsoft.Office.Access.Server.Administration;
using Microsoft.Office.Access.Server.Host;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server;

internal sealed class ExcelServerSettingsContainer
{
	private const int SecondsIn24Hours = 86400;

	private const int SecondsIn24Days = 2073600;

	private bool m_initializedAttributes;

	private List<FieldInfo> m_fieldInfos;

	[Setting("m_connectionLifetime", SettingAttribute.Group.ExcelServices, "ConnectionLifetime")]
	[SettingDefaultValue(1800)]
	[SettingIntValidation(-1, 2073600)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_CONNECTIONLIFETIME)]
	private IntSetting m_connectionLifetime = new IntSetting();

	[Setting("m_unattendedAccountApplicationId", SettingAttribute.Group.ExcelServices, "UnattendedAccountApplicationId")]
	[SettingDefaultValue]
	[SettingStringValidation(0, 256)]
	private StringSetting m_unattendedAccountApplicationId = new StringSetting();

	[Setting("m_maxSessionsPerUser", SettingAttribute.Group.ExcelServices, "MaxSessionsPerUser")]
	[SettingDefaultValue(25)]
	[SettingIntValidation(-1, int.MaxValue)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_MAXSESSIONSPERUSER)]
	private IntSetting m_maxSessionsPerUser = new IntSetting();

	[Setting("m_maxPrivateBytes", SettingAttribute.Group.ExcelServices, "MaxPrivateBytes")]
	[SettingDefaultValue(-1)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_MAXPRIVATEBYTES)]
	private IntSetting m_maxPrivateBytes = new IntSetting();

	[Setting("m_memoryCacheThreshold", SettingAttribute.Group.ExcelServices, "MemoryCacheThreshold")]
	[SettingDefaultValue(90)]
	[SettingIntValidation(0, 95)]
	private IntSetting m_memoryCacheThreshold = new IntSetting();

	[Setting("m_maxUnusedObjectAge", SettingAttribute.Group.ExcelServices, "MaxUnusedObjectAge")]
	[SettingDefaultValue(-1)]
	[SettingIntValidation(1, 34560, -1)]
	private IntSetting m_maxUnusedObjectAge = new IntSetting();

	[Setting("m_maxSiteCollectionMemory", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionMemory")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 65535)]
	private IntSetting m_maxSiteCollectionMemory = new IntSetting();

	[Setting("m_maxSessionMemory", SettingAttribute.Group.ExcelServices, "MaxSessionMemory")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 4095)]
	private IntSetting m_maxSessionMemory = new IntSetting();

	[Setting("m_maxSiteCollectionCPUInterval", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionCPUInterval")]
	[SettingDefaultValue(1)]
	[SettingIntValidation(1, 1023)]
	private IntSetting m_maxSiteCollectionCPUInterval = new IntSetting();

	[Setting("m_maxSiteCollectionCpuUsage", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionCPUUsage")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 1023)]
	private IntSetting m_maxSiteCollectionCpuUsage = new IntSetting();

	[Setting("m_maxSiteCollectionChartInterval", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionChartInterval")]
	[SettingDefaultValue(1)]
	[SettingIntValidation(1, 1023)]
	private IntSetting m_maxSiteCollectionChartInterval = new IntSetting();

	[Setting("m_maxSiteCollectionChartUsage", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionChartUsage")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 1023)]
	private IntSetting m_maxSiteCollectionChartUsage = new IntSetting();

	[Setting("m_throttleAVsPerSiteCollection", SettingAttribute.Group.ExcelServices, "ThrottleAVsPerSiteCollection")]
	[SettingDefaultValue(0)]
	[SettingIntValidation(0, 2073600)]
	private IntSetting m_throttleAVsPerSiteCollection = new IntSetting();

	[Setting("m_maxSiteCollectionAnonymousSessions", SettingAttribute.Group.ExcelServices, "MaxSiteCollectionAnonymousSessions")]
	[SettingDefaultValue(25)]
	[SettingIntValidation(-1, int.MaxValue)]
	private IntSetting m_maxSiteCollectionAnonymousSessions = new IntSetting();

	[Setting("m_maxWorkbookCacheSize", SettingAttribute.Group.ExcelServices, "MaxCacheSize")]
	[SettingDefaultValue(40960)]
	[SettingIntValidation(1, int.MaxValue)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_MAXWORKBOOKCACHESIZE)]
	private IntSetting m_maxWorkbookCacheSize = new IntSetting();

	[Setting("m_enableCachingOfUnusedFiles", SettingAttribute.Group.ExcelServices, "EnableCachingOfUnusedFiles")]
	[SettingDefaultValue(true)]
	[SettingSqm(SQMDP.DATAID_EXCELSERVER_ADMIN_ENABLECACHINGOFUNUSEDFILES)]
	private BooleanSetting m_enableCachingOfUnusedFiles = new BooleanSetting();

	[Setting("m_allowCrossWebAppAccess", SettingAttribute.Group.ExcelServices, "AllowCrossDomainAccess")]
	[SettingDefaultValue(false)]
	private BooleanSetting m_allowCrossWebAppAccess = new BooleanSetting();

	[Setting("m_requireEncryptedUserConnection", SettingAttribute.Group.ExcelServices, "RequireEncryptedUserConnection")]
	private ExcelServerEncryptedConnectionSetting m_requireEncryptedUserConnection = new ExcelServerEncryptedConnectionSetting();

	[Setting("m_terminateProcessOnAccessViolation", SettingAttribute.Group.ExcelServices, "TerminateProcessOnAccessViolation")]
	[SettingDefaultValue(false)]
	private BooleanSetting m_terminateProcessOnAccessViolation = new BooleanSetting();

	[Setting("m_trustedLocationList", SettingAttribute.Group.ExcelServices, "TrustedLocationList")]
	private TrustedLocationList m_trustedLocationList = new TrustedLocationList();

	internal BooleanSetting TerminateProcessOnAccessViolation => m_terminateProcessOnAccessViolation;

	internal IntSetting MaxSessionsPerUser => m_maxSessionsPerUser;

	internal IntSetting ConnectionLifetime => m_connectionLifetime;

	internal IntSetting MaxPrivateBytes => m_maxPrivateBytes;

	internal IntSetting MemoryCacheThreshold => m_memoryCacheThreshold;

	internal IntSetting MaxUnusedObjectAge => m_maxUnusedObjectAge;

	internal IntSetting MaxSiteCollectionMemory => m_maxSiteCollectionMemory;

	internal IntSetting MaxSessionMemory => m_maxSessionMemory;

	internal IntSetting MaxSiteCollectionCPUInterval => m_maxSiteCollectionCPUInterval;

	internal IntSetting MaxSiteCollectionCPUUsage => m_maxSiteCollectionCpuUsage;

	internal IntSetting MaxSiteCollectionChartInterval => m_maxSiteCollectionChartInterval;

	internal IntSetting MaxSiteCollectionChartUsage => m_maxSiteCollectionChartUsage;

	internal IntSetting ThrottleAVsPerSiteCollection => m_throttleAVsPerSiteCollection;

	internal IntSetting MaxSiteCollectionAnonymousSessions => m_maxSiteCollectionAnonymousSessions;

	internal StringSetting UnattendedAccountApplicationId => m_unattendedAccountApplicationId;

	internal UriSetting EcsWorkbookCache => null;

	internal IntSetting MaxWorkbookCacheSize => m_maxWorkbookCacheSize;

	internal BooleanSetting EnableCachingOfUnusedFiles => m_enableCachingOfUnusedFiles;

	internal TrustedLocationList TrustedLocationList => m_trustedLocationList;

	internal BooleanSetting AllowCrossWebAppAccess => m_allowCrossWebAppAccess;

	internal EnumSetting<EncryptedConnectionMode> RequireEncryptedUserConnection => m_requireEncryptedUserConnection;

	internal ExcelServerSettingsContainer()
		: this(setDefaultValues: true)
	{
	}

	internal ExcelServerSettingsContainer(bool setDefaultValues)
	{
		if (setDefaultValues)
		{
			SetDefaultValues();
		}
	}

	internal ExcelServerSettingsContainer(IExcelServerSettingsDeserializer context)
	{
		InitAttributes();
		List<SettingBase> settings = GetSettings();
		foreach (SettingBase item in settings)
		{
			_ = item;
		}
	}

	internal void GetObjectData(IExcelServerSettingsSerializer context)
	{
		InitAttributes();
		List<SettingBase> settings = GetSettings();
		foreach (SettingBase item in settings)
		{
			_ = item;
		}
	}

	internal void Update()
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			if (item.GetValue(this) is SettingBase settingBase)
			{
				settingBase.ReportToSqm();
			}
		}
	}

	internal void InitAttributes()
	{
		if (m_initializedAttributes)
		{
			return;
		}
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			SettingBase settingBase = item.GetValue(this) as SettingBase;
			object[] customAttributes = item.GetCustomAttributes(inherit: false);
			settingBase.SetAttributes(customAttributes);
		}
		m_initializedAttributes = true;
	}

	internal void SetSetting(string groupName, string argumentName, string newValue)
	{
		ExceptionHelper.VerifyStringArgumentValid(argumentName, "argumentName");
		ExceptionHelper.VerifyArgumentNonNull(newValue, "newValue");
		InitAttributes();
		ValueSetting valueSetting = GetSetting(argumentName) as ValueSetting;
		string value = newValue;
		if (valueSetting is IntSetting && newValue.StartsWith("\\", ignoreCase: true, CultureInfo.InvariantCulture))
		{
			value = newValue.Substring(1);
		}
		valueSetting.SetValue(value);
	}

	internal void CopySettingsValuesToDictionary(StringDictionary dict)
	{
		dict.Clear();
		List<ValueSetting> valueSettings = GetValueSettings();
		foreach (ValueSetting item in valueSettings)
		{
			dict.Add(item.ArgumentName, item.ToString());
		}
	}

	internal void SetValuesFromDictionary(StringDictionary dict)
	{
		List<ValueSetting> valueSettings = GetValueSettings();
		foreach (ValueSetting item in valueSettings)
		{
			string text = dict[item.ArgumentName];
			if (text != null && !item.IsValid(text))
			{
				throw new SettingException(AccessServerMessageId.SettingValidationFailed, text.ToString());
			}
		}
		foreach (ValueSetting item2 in valueSettings)
		{
			string text2 = dict[item2.ArgumentName];
			if (text2 != null)
			{
				item2.SetValue(text2);
			}
		}
	}

	internal void LogChanges(string userName)
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			if (item.GetValue(this) is ValueSetting { IsDirty: not false } valueSetting)
			{
				valueSetting.LogChange(userName);
			}
		}
	}

	internal ExcelServerSettingsContainer Clone()
	{
		ExcelServerSettingsContainer excelServerSettingsContainer = new ExcelServerSettingsContainer(setDefaultValues: false);
		excelServerSettingsContainer.InitAttributes();
		List<SettingBase> settings = GetSettings();
		excelServerSettingsContainer.GetSettings();
		for (int i = 0; i < settings.Count; i++)
		{
		}
		return excelServerSettingsContainer;
	}

	private static List<FieldInfo> GetSettingsFieldInfos(Type type)
	{
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		List<FieldInfo> list = new List<FieldInfo>(fields.Length);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			Type fieldType = fieldInfo.FieldType;
			if (fieldType.IsSubclassOf(typeof(SettingBase)))
			{
				list.Add(fieldInfo);
			}
		}
		return list;
	}

	private List<FieldInfo> GetSettingsFieldInfos()
	{
		if (m_fieldInfos == null)
		{
			Type typeFromHandle = typeof(ExcelServerSettingsContainer);
			m_fieldInfos = GetSettingsFieldInfos(typeFromHandle);
		}
		return m_fieldInfos;
	}

	private List<SettingBase> GetSettings()
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		List<SettingBase> list = new List<SettingBase>(settingsFieldInfos.Count);
		foreach (FieldInfo item in settingsFieldInfos)
		{
			list.Add(item.GetValue(this) as SettingBase);
		}
		return list;
	}

	private List<ValueSetting> GetValueSettings()
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		List<ValueSetting> list = new List<ValueSetting>(settingsFieldInfos.Count);
		foreach (FieldInfo item2 in settingsFieldInfos)
		{
			if (item2.GetValue(this) is ValueSetting item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void SetDefaultValues()
	{
		InitAttributes();
		List<SettingBase> settings = GetSettings();
		foreach (SettingBase item in settings)
		{
			item.SetDefaultValue();
		}
	}

	private SettingBase GetSetting(string argumentName)
	{
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			SettingBase settingBase = (SettingBase)item.GetValue(this);
			if (string.Compare(settingBase.ArgumentName, argumentName, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				return settingBase;
			}
		}
		throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "A setting for argument {0} is not defined.", new object[1] { argumentName }), "argumentName");
	}
}
