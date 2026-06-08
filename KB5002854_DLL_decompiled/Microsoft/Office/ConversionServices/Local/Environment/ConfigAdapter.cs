using System;
using System.Collections.Generic;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class ConfigAdapter : IConfigAdapter
{
	string IConfigAdapter.AppDirectory
	{
		get
		{
			Log.ShipAssertTag(1832020856u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	string IConfigAdapter.CacheDirectory
	{
		get
		{
			Log.ShipAssertTag(1832020857u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	string IConfigAdapter.DataDirectory
	{
		get
		{
			Log.ShipAssertTag(1832020858u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	string IConfigAdapter.ServiceLocalDirectory
	{
		get
		{
			Log.ShipAssertTag(8721756u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	string IConfigAdapter.WorkingDirectory
	{
		get
		{
			Log.ShipAssertTag(1832021040u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	bool IConfigAdapter.SupportsSettingsUpdateNotifications
	{
		get
		{
			Log.ShipAssertTag(1832021041u, Log.Category.Generic, false, "Unimplemented property called");
			throw new NotImplementedException();
		}
	}

	bool IConfigAdapter.ShouldRunAppWorkersAtLowPriority
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Invalid comparison between Unknown and I4
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Invalid comparison between Unknown and I4
			if ((int)SPServer.LocalServerRole != 4)
			{
				return (int)SPServer.LocalServerRole == 3;
			}
			return true;
		}
	}

	event EventHandler<EventArgs> IConfigAdapter.SettingsUpdated
	{
		add
		{
			Log.ShipAssertTag(1832021042u, Log.Category.Generic, false, "Unimplemented event handler");
			throw new NotImplementedException();
		}
		remove
		{
			Log.ShipAssertTag(1832021043u, Log.Category.Generic, false, "Unimplemented event handler");
			throw new NotImplementedException();
		}
	}

	internal ConfigAdapter()
	{
	}

	public string GetNativeBinaryNameWithRequiredQualification(string binary)
	{
		return binary;
	}

	bool IConfigAdapter.IsProductionEnvironment()
	{
		return true;
	}

	void IConfigAdapter.SetValue(string settingName, object value)
	{
		Log.ShipAssertTag(1832021045u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	bool IConfigAdapter.SupportsConfigurationModification()
	{
		return false;
	}

	bool IConfigAdapter.TryGetClusterSpecificValue<T>(string settingName, out T value)
	{
		return LocalAppWorkerProcessManagerEnvironment.TryGetBaseSetting(settingName, default(T), out value);
	}

	public bool TryGetClusterSpecificSettingNames(out IEnumerable<string> settingNames)
	{
		Log.ShipAssertTag(18942042u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	bool IConfigAdapter.TryGetValue<T>(string settingName, out T value)
	{
		return LocalAppWorkerProcessManagerEnvironment.TryGetBaseSetting(settingName, default(T), out value);
	}
}
