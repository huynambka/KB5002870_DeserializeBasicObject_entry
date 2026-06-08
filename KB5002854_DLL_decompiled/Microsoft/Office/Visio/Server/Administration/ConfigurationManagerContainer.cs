using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Visio.Server.Administration;

internal class ConfigurationManagerContainer
{
	private static ConfigurationManagerContainer instance = new ConfigurationManagerContainer();

	private Dictionary<Guid, ConfigurationManager> serviceAppConfig;

	internal static ConfigurationManagerContainer Instance => instance;

	internal Dictionary<Guid, ConfigurationManager> ConfigurationManager => serviceAppConfig;

	private ConfigurationManagerContainer()
	{
		serviceAppConfig = new Dictionary<Guid, ConfigurationManager>();
		ReInitialize();
	}

	internal void ReInitialize()
	{
		ReInitialize(Guid.Empty);
	}

	internal void ReInitialize(Guid serviceApplicationId)
	{
		if (serviceAppConfig.Count > 0)
		{
			serviceAppConfig.Clear();
		}
		VisioGraphicsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<VisioGraphicsService>();
		foreach (SPServiceApplication item in (SPPersistedObjectCollection<SPServiceApplication>)(object)((SPService)value).Applications)
		{
			ISharedServiceApplication val = (ISharedServiceApplication)(object)((item is ISharedServiceApplication) ? item : null);
			if (val != null && serviceApplicationId != ((SPPersistedObject)item).Id && ((object)val).GetType().Equals(typeof(VisioGraphicsServiceApplication)))
			{
				VisioGraphicsServiceApplication visioGraphicsServiceApplication = (VisioGraphicsServiceApplication)(object)item;
				ConfigurationManager value2 = new ConfigurationManager(visioGraphicsServiceApplication);
				serviceAppConfig.Add(((SPPersistedObject)visioGraphicsServiceApplication).Id, value2);
			}
		}
	}
}
