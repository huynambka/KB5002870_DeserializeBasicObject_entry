using System;
using System.Collections.Generic;
using Microsoft.Office.Web.Common;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;

public class ConfigAdapterBase : IConfigAdapter2, IConfigAdapter
{
	public virtual string DataDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string AppDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public string CacheDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string WorkingDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual string ServiceLocalDirectory
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool SupportsSettingsUpdateNotifications
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual bool ShouldRunAppWorkersAtLowPriority
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual DateTime? EffectiveConfigurationTime
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public virtual event EventHandler<EventArgs> SettingsUpdated;

	public virtual event EventHandler<SettingChangedEventArgs> OnSettingChanged;

	public virtual bool TryGetValue<T>(string settingName, out T value)
	{
		throw new NotImplementedException();
	}

	public virtual bool TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		throw new NotImplementedException();
	}

	public virtual bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames)
	{
		throw new NotImplementedException();
	}

	public bool TryGetOverride<T>(string settingName, out T value)
	{
		throw new NotImplementedException();
	}

	public virtual bool SupportsConfigurationModification()
	{
		throw new NotImplementedException();
	}

	public virtual void SetValue(string settingName, object value)
	{
		throw new NotImplementedException();
	}

	public virtual bool IsProductionEnvironment()
	{
		throw new NotImplementedException();
	}

	public virtual string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		throw new NotImplementedException();
	}

	public virtual Type GetTypeOfSetting(string settingName)
	{
		throw new NotImplementedException();
	}
}
