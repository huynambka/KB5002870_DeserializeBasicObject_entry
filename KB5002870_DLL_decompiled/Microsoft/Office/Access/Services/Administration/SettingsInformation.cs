using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using Microsoft.Office.Access.Services.MossHost;

namespace Microsoft.Office.Access.Services.Administration;

internal sealed class SettingsInformation
{
	internal const int DefaultApplicationLogMaxSize = 3000;

	internal const int UnlimitedApplicationLogMaxSize = -1;

	internal const int SmallestApplicationLogMaxSize = 1;

	internal const int BiggestApplicationLogMaxSize = int.MaxValue;

	internal const int DefaultLogicalServerBuffer = 0;

	internal const int DefaultMaxDatabasesPerLogicalServer = -1;

	internal const int DefaultMinDatabasesReserved = -1;

	internal const int DefaultMaxRequestDuration = 30;

	internal const int UnlimitedMaxRequestDuration = -1;

	internal const int SmallestMaxRequestDuration = 1;

	internal const int BiggestMaxRequestDuration = 2073600;

	internal const int DefaultMaxSessionsPerUser = 10;

	internal const int UnlimitedMaxSessionsPerUser = -1;

	internal const int SmallestMaxSessionsPerUser = 1;

	internal const int BiggestMaxSessionsPerUser = int.MaxValue;

	internal const int DefaultMaxSessionsPerAnonymousUser = 25;

	internal const int UnlimitedMaxSessionsPerAnonymousUser = -1;

	internal const int SmallestMaxSessionsPerAnonymousUser = 1;

	internal const int BiggestMaxSessionsPerAnonymousUser = int.MaxValue;

	internal const int DefaultCacheTimeout = 300;

	internal const int UnlimitedCacheTimeout = -1;

	internal const int SmallestCacheTimeout = 1;

	internal const int BiggestCacheTimeout = 2073600;

	internal const int DefaultMaxPrivateBytes = -1;

	internal const int UnlimitedMaxPrivateBytes = -1;

	internal const int SmallestMaxPrivateBytes = 1;

	internal const int BiggestMaxPrivateBytes = int.MaxValue;

	internal const int DefaultQueryTimeout = 60;

	internal const int UnlimitedQueryTimeout = -1;

	internal const int SmallestQueryTimeout = 1;

	internal const int BiggestQueryTimeout = 2073600;

	internal const int DefaultRecoveryPointObjective = 60;

	internal const int UnlimitedRecoveryPointObjective = -1;

	internal const int SmallestRecoveryPointObjective = 5;

	internal const int BiggestRecoveryPointObjective = 1440;

	private AccessServicesWebServiceApplication m_application;

	private List<FieldInfo> m_fieldInfos;

	private bool m_initializedAttributes;

	[ManagementUI(StringManager.StringId.ManagementUI_SessionManagementGroup_MaxRequestDuration_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxRequestDuration_Description, true, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxRequestDuration_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxRequestDuration_ExampleText)]
	[Setting("m_maxRequestDurationSetting", SettingAttribute.Group.SessionManagement, "RequestDurationMax")]
	[SettingDefaultValue(30)]
	[SettingIntValidation(1, 2073600, -1)]
	private IntSetting m_maxRequestDurationSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerUser_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerUser_Description, true, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerUser_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerUser_ExampleText)]
	[Setting("m_maxSessionsPerUserSetting", SettingAttribute.Group.SessionManagement, "SessionsPerUserMax")]
	[SettingDefaultValue(10)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxSessionsPerUserSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_Description, true, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionsPerAnonymousUser_ExampleText)]
	[Setting("m_maxSessionsPerAnonymousUserSetting", SettingAttribute.Group.SessionManagement, "SessionsPerAnonymousUserMax")]
	[SettingDefaultValue(25)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxSessionsPerAnonymousUserSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_SessionManagementGroup_CacheTimeout_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_CacheTimeout_Description, true, StringManager.StringId.ManagementUI_SessionManagementGroup_CacheTimeout_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_CacheTimeout_ExampleText)]
	[Setting("m_cacheTimeoutSetting", SettingAttribute.Group.SessionManagement, "CacheTimeout")]
	[SettingDefaultValue(300)]
	[SettingIntValidation(1, 2073600, -1)]
	private IntSetting m_cacheTimeoutSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_Description, true, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_ExampleText)]
	[Setting("m_maxPrivateBytesSetting", SettingAttribute.Group.MemoryUtilization, "PrivateBytesMax")]
	[SettingDefaultValue(-1)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxPrivateBytesSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_TablesAndQueriesGroup_QueryTimeout_LabelText, StringManager.StringId.ManagementUI_TablesAndQueriesGroup_QueryTimeout_Description, true, StringManager.StringId.ManagementUI_TablesAndQueriesGroup_QueryTimeout_LabelText, StringManager.StringId.ManagementUI_TablesAndQueriesGroup_QueryTimeout_ExampleText)]
	[Setting("m_queryTimeoutSetting", SettingAttribute.Group.TablesAndQueries, "QueryTimeout")]
	[SettingDefaultValue(60)]
	[SettingIntValidation(1, 2073600, -1)]
	private IntSetting m_queryTimeoutSetting = new IntSetting();

	[Setting("m_recoveryPointObjective", SettingAttribute.Group.DisasterRecovery, "RecoveryPointObjective")]
	[SettingDefaultValue(60)]
	[SettingIntValidation(5, 1440, -1)]
	private IntSetting m_recoveryPointObjective = new IntSetting();

	internal IntSetting MaxRequestDurationSetting => m_maxRequestDurationSetting;

	internal IntSetting MaxSessionsPerUserSetting => m_maxSessionsPerUserSetting;

	internal IntSetting MaxSessionsPerAnonymousUserSetting => m_maxSessionsPerAnonymousUserSetting;

	internal IntSetting CacheTimeoutSetting => m_cacheTimeoutSetting;

	internal IntSetting MaxPrivateBytesSetting => m_maxPrivateBytesSetting;

	internal IntSetting QueryTimeoutSetting => m_queryTimeoutSetting;

	internal IntSetting RecoveryPointObjective => m_recoveryPointObjective;

	internal AccessServicesWebServiceApplication Application => m_application;

	public SettingsInformation(AccessServicesWebServiceApplication application)
	{
		m_application = application;
		InitAttributes();
	}

	public SettingsInformation()
	{
		InitAttributes();
	}

	internal void SetValuesFromDictionary(HybridDictionary incomingValues)
	{
		List<ValueSetting> valueSettings = GetValueSettings();
		foreach (ValueSetting item in valueSettings)
		{
			if (incomingValues[item.ArgumentName] != null)
			{
				item.ValidateObjectValue(incomingValues[item.ArgumentName], throwException: true);
			}
		}
		foreach (ValueSetting item2 in valueSettings)
		{
			if (incomingValues[item2.ArgumentName] != null)
			{
				string text = incomingValues[item2.ArgumentName].ToString();
				if (text != null)
				{
					item2.SetValue(text);
				}
			}
		}
	}

	internal void Update()
	{
		List<ValueSetting> valueSettings = GetValueSettings();
		foreach (ValueSetting item in valueSettings)
		{
			item.UpdateValue();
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

	private void InitAttributes()
	{
		if (m_initializedAttributes)
		{
			return;
		}
		List<FieldInfo> settingsFieldInfos = GetSettingsFieldInfos();
		foreach (FieldInfo item in settingsFieldInfos)
		{
			ValueSetting valueSetting = item.GetValue(this) as ValueSetting;
			object[] customAttributes = item.GetCustomAttributes(inherit: false);
			valueSetting.SetAttributes(customAttributes);
			valueSetting.ApplicationObject = Application;
			valueSetting.InitializeValue();
		}
		m_initializedAttributes = true;
	}

	private List<FieldInfo> GetSettingsFieldInfos()
	{
		if (m_fieldInfos == null)
		{
			Type typeFromHandle = typeof(SettingsInformation);
			m_fieldInfos = GetSettingsFieldInfos(typeFromHandle);
		}
		return m_fieldInfos;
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
}
