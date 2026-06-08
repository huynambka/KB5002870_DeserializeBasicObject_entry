using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.ServiceModel;
using Microsoft.SharePoint;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon;

public static class AppSettings
{
	public static class Keys
	{
		public const string EnableAnnotation = "EnableAnnotation";

		public const string EnableDeletionByAuthor = "EnableDeletionByAuthor";

		public const string MaxAnnotationAllowed = "MaxAnnotationAllowed";

		public const string FilterRememberUserSelectionsDays = "FilterRememberUserSelectionsDays";

		public const string MaxHoursOfSessionObjects = "MaxHoursOfSessionObjects";

		public const string MsmQueueEnabled = "MsmQueueEnabled";

		public const string MsmQueueName = "MsmQueueName";

		public const string SdLargeRowLimit = "SdLargeRowLimit";

		public const string SdSmallRowLimit = "SdSmallRowLimit";

		public const string SdLargeEnableLimit = "SdLargeEnableLimit";

		public const string SelectMeasureMaximum = "SelectMeasureMaximum";

		public const string DecompositionTreeMaximum = "DecompositionTreeMaximum";

		public const string EnableAnalyticQueryLogging = "EnableAnalyticQueryLogging";

		public const string IndicatorImageCacheTime = "IndicatorImageCacheTime";

		public const string DataSourceQueryTimeout = "DataSourceQueryTimeout";

		public const string TreeViewControlMaxNumRecordsToRender = "TreeViewControlMaxNumRecordsToRender";

		public const string TreeViewControlMaxNumSearchResults = "TreeViewControlMaxNumSearchResults";

		public const string MaxFileTitleLength = "MaxFileTitleLength";

		public const string AnalyticChartTemplatePath = "AnalyticChartTemplatePath";

		public const string DataSourceTrustedLocationsRestricted = "DataSourceTrustedLocationsRestricted";

		public const string WorkspaceTrustedLocationsRestricted = "WorkspaceTrustedLocationsRestricted";

		public const string SharedIdentityUsername = "SharedIdentityUsername";

		public const string SharedIdentityTargetAppId = "SharedIdentityTargetAppId";

		public const string SharedIdentityTargetAppIdEnabled = "SharedIdentityTargetAppIdEnabled";

		public const string ApplicationProxyCacheEnabled = "ApplicationProxyCacheEnabled";

		public const string ApplicationCacheEnabled = "ApplicationCacheEnabled";

		public const string ApplicationCacheMinimumHitCount = "ApplicationCacheMinimumHitCount";

		public const string AnalyticResultCacheMinimumHitCount = "AnalyticResultCacheMinimumHitCount";

		public const string SpFcoCacheTimeout = "SpFcoCacheTimeout";

		public const string AnalyticQueryCellMax = "AnalyticQueryCellMax";

		public const string UseASEffectiveUserName = "UseEffectiveUserName";
	}

	private static bool _UseAppConfig;

	internal static Dictionary<string, SettingDefinition> SettingDefinitions;

	public static bool UseAppConfig
	{
		get
		{
			return _UseAppConfig;
		}
		set
		{
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			if (SPServiceContext.Current == (SPServiceContext)null || !value)
			{
				_UseAppConfig = value;
				return;
			}
			throw new BpmDevException("AppConfig override is only allowed outside a SharePoint process.");
		}
	}

	public static string GetValue(string key)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (_UseAppConfig)
		{
			return ConfigurationManager.AppSettings[key];
		}
		if (OperationContext.Current != null && OperationContext.Current.InstanceContext != null && OperationContext.Current.InstanceContext.GetServiceInstance() is IBIMonitoringServiceApplication)
		{
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = OperationContext.Current.InstanceContext.GetServiceInstance() as IBIMonitoringServiceApplication;
			return iBIMonitoringServiceApplication.GetSettingValue(key);
		}
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			return BIMonitoringServiceApplicationProxy.Default.GetSettingValue(key);
		}
		throw new BpmDevException("GetSetting is not supported outside a SharePoint process.");
	}

	public static int GetValueAsInt(string key)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		string value = GetValue(key);
		try
		{
			return int.Parse(value, CultureInfo.CurrentCulture);
		}
		catch
		{
			throw new BpmDevException("Unable to convert setting to requested type");
		}
	}

	public static bool GetValueAsBool(string key)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		string value = GetValue(key);
		try
		{
			return bool.Parse(value);
		}
		catch
		{
			throw new BpmDevException("Unable to convert setting to requested type");
		}
	}

	public static Setting GetSetting(string key)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (_UseAppConfig)
		{
			throw new BpmDevException("GetSetting not supported from app.config");
		}
		if (OperationContext.Current != null && OperationContext.Current.InstanceContext != null && OperationContext.Current.InstanceContext.GetServiceInstance() is IBIMonitoringServiceApplication)
		{
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = OperationContext.Current.InstanceContext.GetServiceInstance() as IBIMonitoringServiceApplication;
			return iBIMonitoringServiceApplication.GetSetting(key);
		}
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			return BIMonitoringServiceApplicationProxy.Default.GetSetting(key);
		}
		throw new BpmDevException("GetSetting is not supported outside a SharePoint process.");
	}

	public static void UpdateValue(string key, string value)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		if (_UseAppConfig)
		{
			ConfigurationManager.AppSettings.Set(key, value);
			return;
		}
		if (OperationContext.Current != null && OperationContext.Current.InstanceContext != null && OperationContext.Current.InstanceContext.GetServiceInstance() is IBIMonitoringServiceApplication)
		{
			IBIMonitoringServiceApplication iBIMonitoringServiceApplication = OperationContext.Current.InstanceContext.GetServiceInstance() as IBIMonitoringServiceApplication;
			iBIMonitoringServiceApplication.UpdateSettingValue(key, value);
			return;
		}
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			BIMonitoringServiceApplicationProxy.Default.UpdateSettingValue(key, value);
			return;
		}
		throw new BpmDevException("GetSetting is not supported outside a SharePoint process.");
	}

	public static SettingDefinition GetSettingDefinition(string key)
	{
		return SettingDefinitions[key];
	}

	static AppSettings()
	{
		_UseAppConfig = false;
		SettingDefinitions = new Dictionary<string, SettingDefinition>();
		SettingDefinitions.Add("EnableAnnotation", new SettingDefinition("EnableAnnotation", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("EnableDeletionByAuthor", new SettingDefinition("EnableDeletionByAuthor", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("MaxAnnotationAllowed", new SettingDefinition("MaxAnnotationAllowed", (SettingType)2, 1000, 0, 1000000));
		SettingDefinitions.Add("FilterRememberUserSelectionsDays", new SettingDefinition("FilterRememberUserSelectionsDays", (SettingType)2, 90, 1, 10000));
		SettingDefinitions.Add("MaxHoursOfSessionObjects", new SettingDefinition("MaxHoursOfSessionObjects", (SettingType)2, 10, 1, 48));
		SettingDefinitions.Add("MsmQueueEnabled", new SettingDefinition("MsmQueueEnabled", (SettingType)1, defaultValue: false));
		SettingDefinitions.Add("MsmQueueName", new SettingDefinition("MsmQueueName", (SettingType)0, ".\\Bpm", "\r\n\\+,\"", 380));
		SettingDefinitions.Add("SdLargeRowLimit", new SettingDefinition("SdLargeRowLimit", (SettingType)2, 10000, 1, 1000000));
		SettingDefinitions.Add("SdSmallRowLimit", new SettingDefinition("SdSmallRowLimit", (SettingType)2, 1000, 1, 100000));
		SettingDefinitions.Add("SdLargeEnableLimit", new SettingDefinition("SdLargeEnableLimit", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("SelectMeasureMaximum", new SettingDefinition("SelectMeasureMaximum", (SettingType)2, 1000, 0, 1000000));
		SettingDefinitions.Add("DecompositionTreeMaximum", new SettingDefinition("DecompositionTreeMaximum", (SettingType)2, 250, 0, 1000000));
		SettingDefinitions.Add("EnableAnalyticQueryLogging", new SettingDefinition("EnableAnalyticQueryLogging", (SettingType)1, defaultValue: false));
		SettingDefinitions.Add("IndicatorImageCacheTime", new SettingDefinition("IndicatorImageCacheTime", (SettingType)2, 10, 1, 3600));
		SettingDefinitions.Add("DataSourceQueryTimeout", new SettingDefinition("DataSourceQueryTimeout", (SettingType)2, 300, 1, 3600));
		SettingDefinitions.Add("TreeViewControlMaxNumRecordsToRender", new SettingDefinition("TreeViewControlMaxNumRecordsToRender", (SettingType)2, 5000, 1, 100000));
		SettingDefinitions.Add("TreeViewControlMaxNumSearchResults", new SettingDefinition("TreeViewControlMaxNumSearchResults", (SettingType)2, 100, 1, 100000));
		SettingDefinitions.Add("DataSourceTrustedLocationsRestricted", new SettingDefinition("DataSourceTrustedLocationsRestricted", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("WorkspaceTrustedLocationsRestricted", new SettingDefinition("WorkspaceTrustedLocationsRestricted", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("SharedIdentityUsername", new SettingDefinition("SharedIdentityUsername", (SettingType)0, string.Empty));
		SettingDefinitions.Add("SharedIdentityTargetAppId", new SettingDefinition("SharedIdentityTargetAppId", (SettingType)0, string.Empty));
		SettingDefinitions.Add("SharedIdentityTargetAppIdEnabled", new SettingDefinition("SharedIdentityTargetAppIdEnabled", (SettingType)1, defaultValue: false));
		SettingDefinitions.Add("ApplicationProxyCacheEnabled", new SettingDefinition("ApplicationProxyCacheEnabled", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("ApplicationCacheEnabled", new SettingDefinition("ApplicationCacheEnabled", (SettingType)1, defaultValue: true));
		SettingDefinitions.Add("ApplicationCacheMinimumHitCount", new SettingDefinition("ApplicationCacheMinimumHitCount", (SettingType)2, 2, 1, 1000));
		SettingDefinitions.Add("AnalyticResultCacheMinimumHitCount", new SettingDefinition("AnalyticResultCacheMinimumHitCount", (SettingType)2, 2, 1, 1000));
		SettingDefinitions.Add("SpFcoCacheTimeout", new SettingDefinition("SpFcoCacheTimeout", (SettingType)2, 15, 0, 3600));
		SettingDefinitions.Add("AnalyticQueryCellMax", new SettingDefinition("AnalyticQueryCellMax", (SettingType)2, 100000, 1, 1000000000));
		SettingDefinitions.Add("UseEffectiveUserName", new SettingDefinition("UseEffectiveUserName", (SettingType)1, defaultValue: false));
	}
}
