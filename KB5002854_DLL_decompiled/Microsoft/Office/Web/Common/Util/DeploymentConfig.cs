using System;

namespace Microsoft.Office.Web.Common.Util;

public class DeploymentConfig : IConfig
{
	private static readonly Lazy<DeploymentConfig> _instance = new Lazy<DeploymentConfig>(() => new DeploymentConfig());

	public static DeploymentConfig Instance => _instance.Value;

	private DeploymentConfig()
	{
	}

	public T GetValue<T>(string settingName, T defaultValue)
	{
		return Config.GetValue(settingName, defaultValue);
	}

	public T GetClusterSpecificValueWithFallback<T>(string settingName, T defaultValue)
	{
		return Config.GetClusterSpecificValueWithFallback(settingName, defaultValue);
	}
}
