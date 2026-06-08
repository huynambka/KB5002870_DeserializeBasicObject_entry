using System;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPUnattendHandler
{
	public abstract string ExpectKey { get; }

	public abstract string ExpectValue { get; }

	protected bool HasInitializationSettingsValue(SPFarmInitializationSettings settings, string key, string expectValue)
	{
		if (settings.IsEnabled && !string.IsNullOrEmpty(key) && settings.TryGetValue(key, out var value))
		{
			return expectValue.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	protected bool TryGetInitializationSettingValue(SPFarmInitializationSettings settings, string key, out string value)
	{
		value = null;
		if (settings.IsEnabled && !string.IsNullOrEmpty(key))
		{
			return settings.TryGetValue(key, out value);
		}
		return false;
	}

	public virtual bool ShouldRun(SPFarmInitializationSettings settings)
	{
		return HasInitializationSettingsValue(settings, ExpectKey, ExpectValue);
	}
}
