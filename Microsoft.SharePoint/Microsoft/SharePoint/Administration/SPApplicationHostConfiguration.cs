using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200072A RID: 1834
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal static class SPApplicationHostConfiguration
	{
		// Token: 0x0600479A RID: 18330 RVA: 0x00233B7C File Offset: 0x00231D7C
		internal static void EnsureGlobalConfiguration(string setupRootPath)
		{
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager manager)
				{
					Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
					ConfigurationElementCollection collection = applicationHostConfiguration.GetSection("system.webServer/globalModules").GetCollection();
					ConfigurationElementCollection collection2 = applicationHostConfiguration.GetSection("system.webServer/staticContent").GetCollection();
					SPApplicationHostConfiguration.EnsureElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } }, new Dictionary<string, string> { 
					{
						"image",
						Path.Combine(setupRootPath, "isapi\\owssvr.dll")
					} });
					SPApplicationHostConfiguration.EnsureElement(collection, "add", new Dictionary<string, string> { { "name", "SPNativeRequestModule" } }, new Dictionary<string, string> { 
					{
						"image",
						Path.Combine(setupRootPath, "isapi\\spnativerequestmodule.dll")
					} });
					ConfigurationSection configurationSection = applicationHostConfiguration.GetSection("system.webServer/httpCompression");
					ConfigurationElementCollection collection3 = configurationSection.GetCollection("dynamicTypes");
					collection3.Clear();
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "text/*" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "message/*" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/x-javascript" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "*/*" } }, new Dictionary<string, string> { { "enabled", "false" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/x-javascript; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/json" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/json; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/soap+xml; charset=utf-8" } }, new Dictionary<string, string> { { "enabled", "true" } });
					SPApplicationHostConfiguration.EnsureElement(collection3, "add", new Dictionary<string, string> { { "mimeType", "application/xml" } }, new Dictionary<string, string> { { "enabled", "true" } });
					ConfigurationElementCollection collection4 = configurationSection.GetCollection("staticTypes");
					SPApplicationHostConfiguration.EnsureElement(collection4, "add", new Dictionary<string, string> { { "mimeType", "image/x-icon" } }, new Dictionary<string, string> { { "enabled", "true" } });
					configurationSection = applicationHostConfiguration.GetSection("system.webServer/serverRuntime");
					configurationSection.SetAttributeValue("frequentHitThreshold", 1);
					TimeSpan timeSpan = new TimeSpan(1, 0, 0);
					configurationSection.SetAttributeValue("frequentHitTimePeriod", timeSpan);
					configurationSection = applicationHostConfiguration.GetSection("system.webServer/httpCompression");
					configurationSection.SetAttributeValue("noCompressionForProxies", false);
					configurationSection.SetAttributeValue("noCompressionForHttp10", false);
					SPApplicationHostConfiguration.EnsureElement(collection2, "mimeMap", new Dictionary<string, string> { { "fileExtension", ".axd" } }, new Dictionary<string, string> { { "mimeType", "application/javascript" } });
					SPApplicationHostConfiguration.EnsureElement(collection2, "mimeMap", new Dictionary<string, string> { { "fileExtension", ".ppdf" } }, new Dictionary<string, string> { { "mimeType", "application/ppdf" } });
					return true;
				});
				return;
			}
			ULS.SendTraceTag(4548257U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping global module configuration since IISBlast is enabled.");
		}

		// Token: 0x0600479B RID: 18331 RVA: 0x00233CC0 File Offset: 0x00231EC0
		internal static void RemoveGlobalConfiguration()
		{
			if (!SPIisProvisioningAssistant.StaticDeploymentEnabled)
			{
				SPIisServerManager.CommitChanges(delegate(ServerManager manager)
				{
					Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
					ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/globalModules");
					ConfigurationElementCollection collection = section.GetCollection();
					ConfigurationElement configurationElement = SPApplicationHostConfiguration.FindElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } });
					bool flag = false;
					if (configurationElement != null)
					{
						collection.Remove(configurationElement);
						ULS.SendTraceTag(1668166448U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint IIS global module was removed.");
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(1668166449U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint IIS global module was not found, so removal was not necessary.");
					}
					ConfigurationElement configurationElement2 = SPApplicationHostConfiguration.FindElement(collection, "add", new Dictionary<string, string> { { "name", "SPNativeRequestModule" } });
					if (configurationElement2 != null)
					{
						collection.Remove(configurationElement2);
						ULS.SendTraceTag(532612U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SharePoint SPNativeRequestModule global module was removed.");
						flag = true;
					}
					else
					{
						ULS.SendTraceTag(532613U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The SPNativeRequestModule global module was not found, so removal was not necessary.");
					}
					return flag;
				});
				return;
			}
			ULS.SendTraceTag(4548258U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipping removal of global module configuration since IISBlast is enabled.");
		}

		// Token: 0x0600479C RID: 18332 RVA: 0x00233D0D File Offset: 0x00231F0D
		internal static void EnsureGlobalModuleAppPool(string appPoolName)
		{
			SPApplicationHostConfiguration.ChangeGlobalModuleAppPool(appPoolName, false);
		}

		// Token: 0x0600479D RID: 18333 RVA: 0x00233D16 File Offset: 0x00231F16
		internal static void RemoveGlobalModuleAppPool(string appPoolName)
		{
			SPApplicationHostConfiguration.ChangeGlobalModuleAppPool(appPoolName, true);
		}

		// Token: 0x0600479E RID: 18334 RVA: 0x00233F2C File Offset: 0x0023212C
		private static void ChangeGlobalModuleAppPool(string appPoolName, bool removeAppPool)
		{
			SPIisServerManager.CommitChanges(delegate(ServerManager manager)
			{
				Configuration applicationHostConfiguration = manager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/globalModules");
				ConfigurationElementCollection collection = section.GetCollection();
				ConfigurationElement configurationElement = SPApplicationHostConfiguration.FindElement(collection, "add", new Dictionary<string, string> { { "name", "SharePoint14Module" } });
				if (configurationElement == null)
				{
					if (!removeAppPool)
					{
						ULS.SendTraceTag(1718825778U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "The SharePoint IIS global module was not found. The Web Application Service may need to be upgraded or reprovisioned.");
					}
					return false;
				}
				string text = configurationElement.GetAttributeValue("preCondition") as string;
				if (text == null)
				{
					text = string.Empty;
				}
				List<string> list = new List<string>(text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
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
				List<string> list2 = new List<string>(text2.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries));
				bool flag = false;
				foreach (string text3 in list2)
				{
					if (string.Equals(text3, appPoolName, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						if (removeAppPool)
						{
							list2.Remove(text3);
							break;
						}
						break;
					}
				}
				if (!flag && !removeAppPool)
				{
					list2.Add(appPoolName);
				}
				list[num] = "appPoolName=" + string.Join(";", list2.ToArray());
				configurationElement.SetAttributeValue("preCondition", string.Join(",", list.ToArray()));
				return true;
			});
		}

		// Token: 0x0600479F RID: 18335 RVA: 0x00233F60 File Offset: 0x00232160
		internal static ConfigurationElement FindElement(ConfigurationElementCollection collection, string elementTagName, Dictionary<string, string> matchAttributes)
		{
			ConfigurationElement configurationElement = null;
			foreach (ConfigurationElement configurationElement2 in collection)
			{
				if (string.Equals(configurationElement2.ElementTagName, elementTagName, StringComparison.OrdinalIgnoreCase))
				{
					bool flag = true;
					if (matchAttributes != null)
					{
						foreach (KeyValuePair<string, string> keyValuePair in matchAttributes)
						{
							if (!string.Equals(configurationElement2.GetAttributeValue(keyValuePair.Key) as string, keyValuePair.Value, StringComparison.OrdinalIgnoreCase))
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						configurationElement = configurationElement2;
						break;
					}
				}
			}
			return configurationElement;
		}

		// Token: 0x060047A0 RID: 18336 RVA: 0x00234020 File Offset: 0x00232220
		internal static ConfigurationElement EnsureElement(ConfigurationElementCollection collection, string elementTagName, Dictionary<string, string> matchAttributes, Dictionary<string, string> setAttributes)
		{
			ConfigurationElement configurationElement = SPApplicationHostConfiguration.FindElement(collection, elementTagName, matchAttributes);
			bool flag = false;
			if (configurationElement == null)
			{
				configurationElement = collection.CreateElement(elementTagName);
				if (matchAttributes != null)
				{
					foreach (KeyValuePair<string, string> keyValuePair in matchAttributes)
					{
						configurationElement.SetAttributeValue(keyValuePair.Key, keyValuePair.Value);
					}
				}
				flag = true;
			}
			if (setAttributes != null)
			{
				foreach (KeyValuePair<string, string> keyValuePair2 in setAttributes)
				{
					configurationElement.SetAttributeValue(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			if (flag)
			{
				collection.Add(configurationElement);
			}
			return configurationElement;
		}

		// Token: 0x060047A1 RID: 18337 RVA: 0x002340F4 File Offset: 0x002322F4
		internal static string GetSiteName(long instanceId)
		{
			using (ServerManager serverManager = new ServerManager())
			{
				foreach (Site site in serverManager.Sites)
				{
					if (instanceId == site.Id)
					{
						return site.Name;
					}
				}
			}
			return null;
		}

		// Token: 0x04002CE6 RID: 11494
		internal const string IIS7_SHAREPOINT_14_MODULE = "SharePoint14Module";

		// Token: 0x04002CE7 RID: 11495
		internal const string IIS7_SHAREPOINT_NATIVEREQUESTMODULE = "SPNativeRequestModule";

		// Token: 0x04002CE8 RID: 11496
		internal const string OWSSVR_PATH = "isapi\\owssvr.dll";

		// Token: 0x04002CE9 RID: 11497
		internal const string AUTHOR_PATH = "isapi\\_vti_aut\\author.dll";

		// Token: 0x04002CEA RID: 11498
		internal const string ADMIN_PATH = "isapi\\_vti_adm\\admin.dll";

		// Token: 0x04002CEB RID: 11499
		internal const string SHTML_PATH = "isapi\\shtml.dll";

		// Token: 0x04002CEC RID: 11500
		internal const string NATIVEREQUESTMODULE_PATH = "isapi\\spnativerequestmodule.dll";
	}
}
