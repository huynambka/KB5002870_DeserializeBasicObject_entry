using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Administration;

internal class ConfigurationManager
{
	private Dictionary<Guid, TrustedDataProvider> dataProviders;

	private ServiceSettings serviceSettings;

	private DateTime lastConfigLoadTime;

	private ConfigStore store;

	internal Dictionary<Guid, TrustedDataProvider> TrustedDataProviders => dataProviders;

	internal ServiceSettings ServiceSettings => serviceSettings;

	internal DateTime LastConfigLoadTime => lastConfigLoadTime;

	internal ConfigurationManager(VisioGraphicsServiceApplication serviceApplication)
	{
		store = new ConfigStore(serviceApplication);
		LoadConfiguration();
	}

	internal void LoadConfiguration()
	{
		lock (this)
		{
			dataProviders = store.GetDataProviders();
			serviceSettings = store.GetServiceSettings();
			lastConfigLoadTime = DateTime.UtcNow;
		}
	}

	internal void SaveConfiguration()
	{
		store.UpdateConfiguration(dataProviders, serviceSettings);
	}
}
