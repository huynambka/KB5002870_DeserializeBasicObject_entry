using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPXmlFeatureUpgradeConfiguration
{
	private Dictionary<Guid, SPFeatureScope> m_dictRemove;

	private SPLog m_log;

	private SPLog Log => m_log;

	private Dictionary<Guid, SPFeatureScope> RemoveMap
	{
		get
		{
			if (m_dictRemove == null)
			{
				List<SPXmlConfiguration> list = SPXmlConfigurationManager.InstanceCurrentVersion.SelectXmlConfigurations(SPXmlConfiguration.FeatureUpgradeXPath);
				Dictionary<Guid, SPFeatureScope> dictionary = new Dictionary<Guid, SPFeatureScope>();
				string xpath = SPXmlConfiguration.FeatureUpgradeXPath + "/u:DeprecateSimpleFeature";
				foreach (SPXmlConfiguration item in list)
				{
					XmlNodeList xmlNodeList = item.SelectNodes(xpath, SPXmlConfiguration.XmlNamespaceManager);
					if (xmlNodeList == null || xmlNodeList.Count == 0)
					{
						Log.DebugTag(2459297u, "Xml config file " + item.FileName + " unexpectedly has no FeatureRemove nodes");
						continue;
					}
					foreach (XmlNode item2 in xmlNodeList)
					{
						Guid guid;
						SPFeatureScope sPFeatureScope;
						try
						{
							guid = new Guid(item2.Attributes["Id"].Value);
							sPFeatureScope = (SPFeatureScope)Enum.Parse(typeof(SPFeatureScope), item2.Attributes["Scope"].Value);
							Log.DebugTag(2459298u, string.Format(CultureInfo.InvariantCulture, "Feature [Id = {0}, Scope = {1}] is registered to be deprecated", new object[2] { guid, sPFeatureScope }));
						}
						catch (Exception ex)
						{
							Log.DebugTag(2459299u, "Skip FeatureRemove element, because error encountered: " + ex.Message);
							continue;
						}
						if (!dictionary.ContainsKey(guid))
						{
							dictionary[guid] = sPFeatureScope;
						}
					}
				}
				m_dictRemove = dictionary;
			}
			return m_dictRemove;
		}
	}

	internal SPXmlFeatureUpgradeConfiguration(SPLog log)
	{
		m_log = log;
	}

	internal bool FeatureToBeDeprecated(Guid featureId)
	{
		return RemoveMap.ContainsKey(featureId);
	}

	internal List<Guid> DeprecateFeatureList(bool bContentOnly)
	{
		List<Guid> list = new List<Guid>();
		foreach (KeyValuePair<Guid, SPFeatureScope> item in RemoveMap)
		{
			Guid key = item.Key;
			SPFeatureScope value = item.Value;
			if (!bContentOnly || value == SPFeatureScope.Site || value == SPFeatureScope.Web)
			{
				list.Add(key);
			}
		}
		return list;
	}
}
