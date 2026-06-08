using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000913 RID: 2323
	internal class SPIisMimeMap : SPMetabaseObject
	{
		// Token: 0x06006089 RID: 24713 RVA: 0x002DC528 File Offset: 0x002DA728
		public SPIisMimeMap()
			: base(null, SPMetabaseObject.s_MimeMap)
		{
			base.ParentIsDisposable = false;
		}

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x0600608A RID: 24714 RVA: 0x002DC53D File Offset: 0x002DA73D
		protected override string SchemaClassName
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x002DC544 File Offset: 0x002DA744
		public void Remove(string extensionName)
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
			ConfigurationElementCollection collection = section.GetCollection();
			ConfigurationElement configurationElement = null;
			foreach (ConfigurationElement configurationElement2 in collection)
			{
				string text = (string)configurationElement2.GetAttribute("fileExtension").Value;
				if (text == extensionName)
				{
					configurationElement = configurationElement2;
					break;
				}
			}
			if (configurationElement != null)
			{
				collection.Remove(configurationElement);
				ULS.SendTraceTag(36832847U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found an entry for {0}; removing it.", new object[] { extensionName });
			}
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x002DC604 File Offset: 0x002DA804
		public void Add(string extensionName, string mimeType)
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
			ConfigurationElementCollection collection = section.GetCollection();
			ConfigurationElement configurationElement = null;
			foreach (ConfigurationElement configurationElement2 in collection)
			{
				string text = (string)configurationElement2.GetAttribute("fileExtension").Value;
				if (text == extensionName)
				{
					configurationElement = configurationElement2;
					configurationElement2["mimeType"] = mimeType;
					break;
				}
			}
			if (configurationElement == null)
			{
				ConfigurationElement configurationElement3 = collection.CreateElement("mimeMap");
				configurationElement3["fileExtension"] = extensionName;
				configurationElement3["mimeType"] = mimeType;
				collection.Add(configurationElement3);
			}
			ULS.SendTraceTag(22070040U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting mimeType for {0} extension with {1} mimeType.", new object[] { extensionName, mimeType });
		}

		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x0600608D RID: 24717 RVA: 0x002DC700 File Offset: 0x002DA900
		// (set) Token: 0x0600608E RID: 24718 RVA: 0x002DC7A8 File Offset: 0x002DA9A8
		public Dictionary<string, string> MimeMap
		{
			get
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
				ConfigurationElementCollection collection = section.GetCollection();
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				foreach (ConfigurationElement configurationElement in collection)
				{
					string text = (string)configurationElement.GetAttribute("fileExtension").Value;
					string text2 = (string)configurationElement.GetAttribute("mimeType").Value;
					dictionary[text] = text2;
				}
				return dictionary;
			}
			set
			{
				Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
				ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
				ConfigurationElementCollection collection = section.GetCollection();
				collection.Clear();
				foreach (KeyValuePair<string, string> keyValuePair in value)
				{
					ConfigurationElement configurationElement = collection.CreateElement("mimeMap");
					configurationElement["fileExtension"] = keyValuePair.Key;
					configurationElement["mimeType"] = keyValuePair.Value;
					collection.Add(configurationElement);
				}
			}
		}
	}
}
