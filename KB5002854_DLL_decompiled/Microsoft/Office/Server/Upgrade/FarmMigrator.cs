using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Upgrade;

internal sealed class FarmMigrator
{
	private const string ParentServiceApplicationProxyGroupName = "ParentSSP";

	internal static void MigrateSharedResourceProviders(SPLog log, SPFarm fromFarm, SPFarm toFarm)
	{
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		log.Info("Migrating SSP's");
		if ((SPPersistedObject)null == (SPPersistedObject)(object)fromFarm)
		{
			throw new ArgumentNullException("fromFarm");
		}
		if ((SPPersistedObject)null == (SPPersistedObject)(object)toFarm)
		{
			throw new ArgumentNullException("toFarm");
		}
		ServerFarm serverFarm = ServerFarm.Open(fromFarm);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)serverFarm)
		{
			throw new InvalidOperationException();
		}
		Guid guid = Guid.Empty;
		SharedResourceProvider defaultSharedResourceProvider = serverFarm.DefaultSharedResourceProvider;
		if ((SPPersistedObject)null != (SPPersistedObject)(object)defaultSharedResourceProvider)
		{
			log.Info("Found default SSP '" + ((SPPersistedObject)defaultSharedResourceProvider).Name + "'");
			guid = ((SPPersistedObject)defaultSharedResourceProvider).Id;
		}
		IEnumerable<SharedResourceProvider> sharedResourceProviders = (IEnumerable<SharedResourceProvider>)(object)serverFarm.SharedResourceProviders;
		if (sharedResourceProviders != null)
		{
			foreach (SharedResourceProvider item in sharedResourceProviders)
			{
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)item))
				{
					continue;
				}
				log.Info("Creating upgradable object for SSP '" + ((SPPersistedObject)item).Name + "'");
				SharedDatabase serviceDatabase = item.ServiceDatabase;
				if (!((SPPersistedObject)null != (SPPersistedObject)(object)serviceDatabase))
				{
					continue;
				}
				log.Info("Found SSP database '" + ((SPPersistedObject)serviceDatabase).Name + "'");
				bool flag = ((SPPersistedObject)item).Id == guid;
				string text = ((SPPersistedObject)item).Name + "_V14";
				log.Debug("Upgrading SSP application pool '" + text + "'");
				SPProcessIdentityCollection val = new SPProcessIdentityCollection((SPPersistedObject)(object)item);
				SPProcessIdentity value = ((SPPersistedObjectCollection<SPProcessIdentity>)(object)val).GetValue<SPProcessIdentity>();
				SPIisWebServiceApplicationPool applicationPool = SPIisWebServiceApplicationPool.UpgradeFromProcessIdentity(value, text);
				log.Debug("Creating upgradable SSP object '" + ((SPPersistedObject)item).Name + "'");
				SharedResourceProvider12 sharedResourceProvider = new SharedResourceProvider12(toFarm, item, flag, applicationPool);
				((SPPersistedUpgradableObject)sharedResourceProvider).NeedsUpgrade = true;
				((SPPersistedObject)sharedResourceProvider).Update(true);
				log.Debug("Created upgradable SSP object '" + ((SPPersistedObject)sharedResourceProvider).Name + "'");
				if (flag)
				{
					continue;
				}
				SPServiceApplicationProxyGroup val2 = ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)toFarm.ServiceApplicationProxyGroups).GetValue<SPServiceApplicationProxyGroup>(((SPPersistedObject)sharedResourceProvider).Name);
				if ((SPPersistedObject)null == (SPPersistedObject)(object)val2)
				{
					log.Debug("Creating a new proxy group with name '" + ((SPPersistedObject)sharedResourceProvider).Name + "'");
					val2 = new SPServiceApplicationProxyGroup(((SPPersistedObject)sharedResourceProvider).Name, toFarm);
					((SPPersistedObject)val2).Update();
				}
				if ((SPPersistedObject)null != (SPPersistedObject)(object)val2)
				{
					log.Debug("Associating web applications with proxy group");
					foreach (SPWebApplication webApplication in item.WebApplications)
					{
						SPWebApplication val3 = webApplication;
						log.Info("Associating web application '" + ((SPPersistedObject)val3).Name + "' with proxy group '" + ((SPPersistedObject)val2).Name + "'");
						val3.ServiceApplicationProxyGroup = val2;
						((SPPersistedObject)val3).Update();
					}
				}
				else
				{
					log.Debug("SSP proxy group not found.");
				}
			}
		}
		else
		{
			log.Debug("SSP list not found.");
		}
		if (serverFarm.IsChildFarm && Guid.Empty != guid)
		{
			string text2 = "ParentSSP";
			SPServiceApplicationProxyGroup val4 = ((SPPersistedObjectCollection<SPServiceApplicationProxyGroup>)(object)toFarm.ServiceApplicationProxyGroups)[text2];
			if ((SPPersistedObject)null == (SPPersistedObject)(object)val4)
			{
				log.Info("Creating proxy group '" + text2 + "'");
				val4 = new SPServiceApplicationProxyGroup(text2, toFarm);
				((SPPersistedObject)val4).Update();
			}
			SPWebService value2 = ((SPPersistedObjectCollection<SPService>)(object)fromFarm.Services).GetValue<SPWebService>();
			if (!((SPPersistedObject)null == (SPPersistedObject)(object)value2))
			{
				foreach (SPWebApplication item2 in (SPPersistedObjectCollection<SPWebApplication>)(object)value2.WebApplications)
				{
					if (serverFarm.IsChildWebApplication(item2))
					{
						log.Info("Associating web application '" + ((SPPersistedObject)item2).Name + "' with proxy group '" + ((SPPersistedObject)val4).Name + "'");
						item2.ServiceApplicationProxyGroup = val4;
						((SPPersistedObject)item2).Update();
					}
				}
				return;
			}
			log.Warning("Unable to find the web service.  Web applications that were associated with the parent SSP will be associated with the default service application proxy group.");
		}
		else
		{
			log.Debug("The farm is not a child farm or the parent SSP is the default SSP.");
		}
	}
}
