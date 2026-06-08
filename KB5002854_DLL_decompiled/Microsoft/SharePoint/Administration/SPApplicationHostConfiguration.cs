using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal static class SPApplicationHostConfiguration
{
	internal const string IIS7_SHAREPOINT_14_MODULE = "SharePoint14Module";

	internal const string IIS7_SHAREPOINT_NATIVEREQUESTMODULE = "SPNativeRequestModule";

	internal const string OWSSVR_PATH = "isapi\\owssvr.dll";

	internal const string AUTHOR_PATH = "isapi\\_vti_aut\\author.dll";

	internal const string ADMIN_PATH = "isapi\\_vti_adm\\admin.dll";

	internal const string SHTML_PATH = "isapi\\shtml.dll";

	internal const string NATIVEREQUESTMODULE_PATH = "isapi\\spnativerequestmodule.dll";

	internal static void EnsureGlobalConfiguration(string setupRootPath)
	{
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				ConfigurationElementCollection collection = ((ConfigurationElement)applicationHostConfiguration.GetSection("system.webServer/globalModules")).GetCollection();
				ConfigurationElementCollection collection2 = ((ConfigurationElement)applicationHostConfiguration.GetSection("system.webServer/staticContent")).GetCollection();
				EnsureElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } }, new Dictionary<string, string> { 
				{
					"image",
					Path.Combine(setupRootPath, "isapi\\owssvr.dll")
				} });
				EnsureElement(collection, "add", new Dictionary<string, string> { { "name", "SPNativeRequestModule" } }, new Dictionary<string, string> { 
				{
					"image",
					Path.Combine(setupRootPath, "isapi\\spnativerequestmodule.dll")
				} });
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/httpCompression");
				ConfigurationElementCollection collection3 = ((ConfigurationElement)section).GetCollection("dynamicTypes");
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection3).Clear();
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "text/*" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "message/*" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/x-javascript" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "*/*" } }, new Dictionary<string, string> { { "enabled", "false" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/x-javascript; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/json" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/json; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/soap+xml; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
				EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/xml" } }, new Dictionary<string, string> { { "enabled", "true" } });
				ConfigurationElementCollection collection4 = ((ConfigurationElement)section).GetCollection("staticTypes");
				EnsureElement(collection4, "add", new Dictionary<string, string> { { "mimeType", "image/x-icon" } }, new Dictionary<string, string> { { "enabled", "true" } });
				section = applicationHostConfiguration.GetSection("system.webServer/serverRuntime");
				((ConfigurationElement)section).SetAttributeValue("frequentHitThreshold", (object)1);
				TimeSpan timeSpan = new TimeSpan(1, 0, 0);
				((ConfigurationElement)section).SetAttributeValue("frequentHitTimePeriod", (object)timeSpan);
				section = applicationHostConfiguration.GetSection("system.webServer/httpCompression");
				((ConfigurationElement)section).SetAttributeValue("noCompressionForProxies", (object)false);
				((ConfigurationElement)section).SetAttributeValue("noCompressionForHttp10", (object)false);
				EnsureElement(collection2, "mimeMap", new Dictionary<string, string> { { "fileExtension", ".axd" } }, new Dictionary<string, string> { { "mimeType", "application/javascript" } });
				EnsureElement(collection2, "mimeMap", new Dictionary<string, string> { { "fileExtension", ".ppdf" } }, new Dictionary<string, string> { { "mimeType", "application/ppdf" } });
				return true;
			});
		}
		else
		{
			ULS.SendTraceTag(4548257u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping global module configuration since IISBlast is enabled.");
		}
	}

	internal static void RemoveGlobalConfiguration()
	{
		if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/globalModules");
				ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
				ConfigurationElement val = FindElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } });
				bool result = false;
				if (val != null)
				{
					((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Remove(val);
					ULS.SendTraceTag(1668166448u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint IIS global module was removed.");
					result = true;
				}
				else
				{
					ULS.SendTraceTag(1668166449u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint IIS global module was not found, so removal was not necessary.");
				}
				ConfigurationElement val2 = FindElement(collection, "add", new Dictionary<string, string> { { "name", "SPNativeRequestModule" } });
				if (val2 != null)
				{
					((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Remove(val2);
					ULS.SendTraceTag(532612u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint SPNativeRequestModule global module was removed.");
					result = true;
				}
				else
				{
					ULS.SendTraceTag(532613u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SPNativeRequestModule global module was not found, so removal was not necessary.");
				}
				return result;
			});
		}
		else
		{
			ULS.SendTraceTag(4548258u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping removal of global module configuration since IISBlast is enabled.");
		}
	}

	internal static void EnsureGlobalModuleAppPool(string appPoolName)
	{
		ChangeGlobalModuleAppPool(appPoolName, removeAppPool: false);
	}

	internal static void RemoveGlobalModuleAppPool(string appPoolName)
	{
		ChangeGlobalModuleAppPool(appPoolName, removeAppPool: true);
	}

	private static void ChangeGlobalModuleAppPool(string appPoolName, bool removeAppPool)
	{
		SPIisServerManager.CommitChanges(delegate(ServerManager manager)
		{
			Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/globalModules");
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			ConfigurationElement val = FindElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } });
			if (val == null)
			{
				if (!removeAppPool)
				{
					ULS.SendTraceTag(1718825778u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SharePoint IIS global module was not found. The Web Application Service may need to be upgraded or reprovisioned.");
				}
				return false;
			}
			string text = val.GetAttributeValue("preCondition") as string;
			if (text == null)
			{
				text = string.Empty;
			}
			List<string> list = new List<string>(text.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries));
			int num = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].StartsWith("appPoolName=", StringComparison.OrdinalIgnoreCase))
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				list.Add("appPoolName=");
				num = list.IndexOf("appPoolName=");
			}
			string text2 = list[num].Substring(12, list[num].Length - 12);
			List<string> list2 = new List<string>(text2.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries));
			bool flag = false;
			foreach (string item in list2)
			{
				if (string.Equals(item, appPoolName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					if (removeAppPool)
					{
						list2.Remove(item);
					}
					break;
				}
			}
			if (!flag && !removeAppPool)
			{
				list2.Add(appPoolName);
			}
			list[num] = "appPoolName=" + string.Join(";", list2.ToArray());
			val.SetAttributeValue("preCondition", (object)string.Join(",", list.ToArray()));
			return true;
		});
	}

	internal static ConfigurationElement FindElement(ConfigurationElementCollection collection, string elementTagName, Dictionary<string, string> matchAttributes)
	{
		ConfigurationElement result = null;
		foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
		{
			if (!string.Equals(item.ElementTagName, elementTagName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			bool flag = true;
			if (matchAttributes != null)
			{
				foreach (KeyValuePair<string, string> matchAttribute in matchAttributes)
				{
					if (!string.Equals(item.GetAttributeValue(matchAttribute.Key) as string, matchAttribute.Value, StringComparison.OrdinalIgnoreCase))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				result = item;
				break;
			}
		}
		return result;
	}

	internal static ConfigurationElement EnsureElement(ConfigurationElementCollection collection, string elementTagName, Dictionary<string, string> matchAttributes, Dictionary<string, string> setAttributes)
	{
		ConfigurationElement val = FindElement(collection, elementTagName, matchAttributes);
		bool flag = false;
		if (val == null)
		{
			val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement(elementTagName);
			if (matchAttributes != null)
			{
				foreach (KeyValuePair<string, string> matchAttribute in matchAttributes)
				{
					val.SetAttributeValue(matchAttribute.Key, (object)matchAttribute.Value);
				}
			}
			flag = true;
		}
		if (setAttributes != null)
		{
			foreach (KeyValuePair<string, string> setAttribute in setAttributes)
			{
				val.SetAttributeValue(setAttribute.Key, (object)setAttribute.Value);
			}
		}
		if (flag)
		{
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
		}
		return val;
	}

	internal static string GetSiteName(long instanceId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ServerManager val = new ServerManager();
		try
		{
			foreach (Site item in (ConfigurationElementCollectionBase<Site>)(object)val.Sites)
			{
				if (instanceId == item.Id)
				{
					return item.Name;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return null;
	}
}
