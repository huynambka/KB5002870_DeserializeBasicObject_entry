using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Administration;

namespace Microsoft.SharePoint.Administration;

internal class SPIisMimeMap : SPMetabaseObject
{
	protected override string SchemaClassName
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public Dictionary<string, string> MimeMap
	{
		get
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
			{
				string key = (string)item.GetAttribute("fileExtension").Value;
				string value = (string)item.GetAttribute("mimeType").Value;
				dictionary[key] = value;
			}
			return dictionary;
		}
		set
		{
			Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
			ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
			ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Clear();
			foreach (KeyValuePair<string, string> item in value)
			{
				ConfigurationElement val = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("mimeMap");
				val["fileExtension"] = item.Key;
				val["mimeType"] = item.Value;
				((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val);
			}
		}
	}

	public SPIisMimeMap()
		: base(null, SPMetabaseObject.s_MimeMap)
	{
		base.ParentIsDisposable = false;
	}

	public void Remove(string extensionName)
	{
		Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
		ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
		ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
		ConfigurationElement val = null;
		foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
		{
			string text = (string)item.GetAttribute("fileExtension").Value;
			if (text == extensionName)
			{
				val = item;
				break;
			}
		}
		if (val != null)
		{
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Remove(val);
			ULS.SendTraceTag(36832847u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Found an entry for {0}; removing it.", extensionName);
		}
	}

	public void Add(string extensionName, string mimeType)
	{
		Configuration applicationHostConfiguration = base.CurrentServerManager.GetApplicationHostConfiguration();
		ConfigurationSection section = applicationHostConfiguration.GetSection("system.webServer/staticContent");
		ConfigurationElementCollection collection = ((ConfigurationElement)section).GetCollection();
		ConfigurationElement val = null;
		foreach (ConfigurationElement item in (ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection)
		{
			string text = (string)item.GetAttribute("fileExtension").Value;
			if (text == extensionName)
			{
				val = item;
				item["mimeType"] = mimeType;
				break;
			}
		}
		if (val == null)
		{
			ConfigurationElement val2 = ((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).CreateElement("mimeMap");
			val2["fileExtension"] = extensionName;
			val2["mimeType"] = mimeType;
			((ConfigurationElementCollectionBase<ConfigurationElement>)(object)collection).Add(val2);
		}
		ULS.SendTraceTag(22070040u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Setting mimeType for {0} extension with {1} mimeType.", extensionName, mimeType);
	}
}
