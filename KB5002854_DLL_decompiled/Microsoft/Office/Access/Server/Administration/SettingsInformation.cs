using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;
using Microsoft.Office.Access.Server.MossHost;

namespace Microsoft.Office.Access.Server.Administration;

internal sealed class SettingsInformation
{
	internal const int DefaultMaxColumns = 40;

	internal const int UnlimitedMaxColumns = 1;

	internal const int SmallestMaxColumns = 1;

	internal const int BiggestMaxColumns = 255;

	internal const int DefaultMaxRows = 25000;

	internal const int UnlimitedMaxRows = 1;

	internal const int SmallestMaxRows = 1;

	internal const int BiggestMaxRows = 200000;

	internal const int DefaultMaxSources = 12;

	internal const int UnlimitedMaxSources = 1;

	internal const int SmallestMaxSources = 1;

	internal const int BiggestMaxSources = 20;

	internal const int DefaultMaxOutputCalculatedColumns = 10;

	internal const int UnlimitedMaxOutputCalculatedColumns = 0;

	internal const int SmallestMaxOutputCalculatedColumns = 0;

	internal const int BiggestMaxOutputCalculatedColumns = 32;

	internal const int DefaultMaxOrderBy = 4;

	internal const int UnlimitedMaxOrderBy = 0;

	internal const int SmallestMaxOrderBy = 0;

	internal const int BiggestMaxOrderBy = 8;

	internal const bool DefaultAllowOuterJoins = true;

	internal const bool DefaultAllowNonRemotableQueries = true;

	internal const int DefaultMaxRecordsInTable = 500000;

	internal const int UnlimitedMaxRecordsInTable = -1;

	internal const int SmallestMaxRecordsInTable = 1;

	internal const int BiggestMaxRecordsInTable = int.MaxValue;

	internal const int DefaultApplicationLogMaxSize = 3000;

	internal const int UnlimitedApplicationLogMaxSize = -1;

	internal const int SmallestApplicationLogMaxSize = 1;

	internal const int BiggestApplicationLogMaxSize = int.MaxValue;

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

	internal const int DefaultCacheTimeout = 1500;

	internal const int UnlimitedCacheTimeout = -1;

	internal const int SmallestCacheTimeout = 1;

	internal const int BiggestCacheTimeout = 2073600;

	internal const int DefaultMaxSessionMemory = 64;

	internal const int UnlimitedMaxSessionMemory = 0;

	internal const int SmallestMaxSessionMemory = 0;

	internal const int BiggestMaxSessionMemory = 4096;

	internal const int DefaultMaxPrivateBytes = -1;

	internal const int UnlimitedMaxPrivateBytes = -1;

	internal const int SmallestMaxPrivateBytes = 1;

	internal const int BiggestMaxPrivateBytes = int.MaxValue;

	internal const int DefaultMaxTemplateSize = 30;

	internal const int UnlimitedMaxTemplateSize = -1;

	internal const int SmallestMaxTemplateSize = 1;

	internal const int BiggestMaxTemplateSize = int.MaxValue;

	private AccessServerWebServiceApplication m_application;

	private List<FieldInfo> m_fieldInfos;

	private bool m_initializedAttributes;

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxColumns_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxColumns_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxColumns_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxColumns_ExampleText)]
	[Setting("m_maxColumnsSetting", SettingAttribute.Group.ListsAndQueries, "ColumnsMax")]
	[SettingDefaultValue(40)]
	[SettingIntValidation(1, 255)]
	private IntSetting m_maxColumnsSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRows_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRows_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRows_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRows_ExampleText)]
	[Setting("m_maxRowsSetting", SettingAttribute.Group.ListsAndQueries, "RowsMax")]
	[SettingDefaultValue(25000)]
	[SettingIntValidation(1, 200000)]
	private IntSetting m_maxRowsSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxSources_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxSources_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxSources_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxSources_ExampleText)]
	[Setting("m_maxSourcesSetting", SettingAttribute.Group.ListsAndQueries, "SourcesMax")]
	[SettingDefaultValue(12)]
	[SettingIntValidation(1, 20)]
	private IntSetting m_maxSourcesSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOutputCalculatedColumns_ExampleText)]
	[Setting("m_maxOutputCalculatedColumnsSetting", SettingAttribute.Group.ListsAndQueries, "OutputCalculatedColumnsMax")]
	[SettingDefaultValue(10)]
	[SettingIntValidation(0, 32)]
	private IntSetting m_maxOutputCalculatedColumnsSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxOrderBy_ExampleText)]
	[Setting("m_maxOrderBySetting", SettingAttribute.Group.ListsAndQueries, "OrderByMax")]
	[SettingDefaultValue(4)]
	[SettingIntValidation(0, 8)]
	private IntSetting m_maxOrderBySetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_Description)]
	[ManagementUIControl(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowOuterJoins_Enabled)]
	[Setting("m_allowOuterJoinsSetting", SettingAttribute.Group.ListsAndQueries, "OuterJoinsAllowed")]
	[SettingDefaultValue(true)]
	private BooleanSetting m_allowOuterJoinsSetting = new BooleanSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_Description)]
	[ManagementUIControl(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_AllowNonRemotableQueries_Enabled)]
	[Setting("m_allowNonRemotableQueriesSetting", SettingAttribute.Group.ListsAndQueries, "NonRemotableQueriesAllowed")]
	[SettingDefaultValue(true)]
	private BooleanSetting m_allowNonRemotableQueriesSetting = new BooleanSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_Description, true, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_LabelText, StringManager.StringId.ManagementUI_MacrosAndQueriesGroup_MaxRecordsInTable_ExampleText)]
	[Setting("m_maxRecordsInTableSetting", SettingAttribute.Group.ListsAndQueries, "RecordsInTableMax")]
	[SettingDefaultValue(500000)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxRecordsInTableSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_LabelText, StringManager.StringId.ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_Description, true, StringManager.StringId.ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_LabelText, StringManager.StringId.ManagementUI_ApplicationObjectsGroup_ApplicationLogMaxSize_ExampleText)]
	[Setting("m_applicationLogMaxSizeSetting", SettingAttribute.Group.ApplicationObjects, "ApplicationLogSizeMax")]
	[SettingDefaultValue(3000)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_applicationLogMaxSizeSetting = new IntSetting();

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
	[SettingDefaultValue(1500)]
	[SettingIntValidation(1, 2073600, -1)]
	private IntSetting m_cacheTimeoutSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionMemory_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionMemory_Description, true, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionMemory_LabelText, StringManager.StringId.ManagementUI_SessionManagementGroup_MaxSessionMemory_ExampleText)]
	[Setting("m_maxSessionMemorySetting", SettingAttribute.Group.SessionManagement, "SessionMemoryMax")]
	[SettingDefaultValue(64)]
	[SettingIntValidation(0, 4096)]
	private IntSetting m_maxSessionMemorySetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_Description, true, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_LabelText, StringManager.StringId.ManagementUI_MemoryUtilizationGroup_MaxPrivateBytes_ExampleText)]
	[Setting("m_maxPrivateBytesSetting", SettingAttribute.Group.MemoryUtilization, "PrivateBytesMax")]
	[SettingDefaultValue(-1)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxPrivateBytesSetting = new IntSetting();

	[ManagementUI(StringManager.StringId.ManagementUI_TemplatesGroup_MaxTemplateSize_LabelText, StringManager.StringId.ManagementUI_TemplatesGroup_MaxTemplateSize_Description, true, StringManager.StringId.ManagementUI_TemplatesGroup_MaxTemplateSize_LabelText, StringManager.StringId.ManagementUI_TemplatesGroup_MaxTemplateSize_ExampleText)]
	[Setting("m_maxTemplateSizeSetting", SettingAttribute.Group.Templates, "TemplateSizeMax")]
	[SettingDefaultValue(30)]
	[SettingIntValidation(1, int.MaxValue, -1)]
	private IntSetting m_maxTemplateSizeSetting = new IntSetting();

	internal IntSetting MaxColumnsSetting => m_maxColumnsSetting;

	internal IntSetting MaxRowsSetting => m_maxRowsSetting;

	internal IntSetting MaxSourcesSetting => m_maxSourcesSetting;

	internal IntSetting MaxOutputCalculatedColumnsSetting => m_maxOutputCalculatedColumnsSetting;

	internal IntSetting MaxOrderBySetting => m_maxOrderBySetting;

	internal BooleanSetting AllowOuterJoinsSetting => m_allowOuterJoinsSetting;

	internal BooleanSetting AllowNonRemotableQueriesSetting => m_allowNonRemotableQueriesSetting;

	internal IntSetting MaxRecordsInTableSetting => m_maxRecordsInTableSetting;

	internal IntSetting ApplicationLogMaxSizeSetting => m_applicationLogMaxSizeSetting;

	internal IntSetting MaxRequestDurationSetting => m_maxRequestDurationSetting;

	internal IntSetting MaxSessionsPerUserSetting => m_maxSessionsPerUserSetting;

	internal IntSetting MaxSessionsPerAnonymousUserSetting => m_maxSessionsPerAnonymousUserSetting;

	internal IntSetting CacheTimeoutSetting => m_cacheTimeoutSetting;

	internal IntSetting MaxSessionMemorySetting => m_maxSessionMemorySetting;

	internal IntSetting MaxPrivateBytesSetting => m_maxPrivateBytesSetting;

	internal IntSetting MaxTemplateSizeSetting => m_maxTemplateSizeSetting;

	internal AccessServerWebServiceApplication Application => m_application;

	public SettingsInformation(AccessServerWebServiceApplication application)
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
