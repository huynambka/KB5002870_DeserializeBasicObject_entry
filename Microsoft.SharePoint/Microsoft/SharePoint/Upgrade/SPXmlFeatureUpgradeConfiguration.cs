using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AE RID: 12462
	internal sealed class SPXmlFeatureUpgradeConfiguration
	{
		// Token: 0x17009B44 RID: 39748
		// (get) Token: 0x0601E36F RID: 123759 RVA: 0x00A75BDF File Offset: 0x00A73DDF
		private SPLog Log
		{
			get
			{
				return this.m_log;
			}
		}

		// Token: 0x17009B45 RID: 39749
		// (get) Token: 0x0601E370 RID: 123760 RVA: 0x00A75BE8 File Offset: 0x00A73DE8
		private Dictionary<Guid, SPFeatureScope> RemoveMap
		{
			get
			{
				if (this.m_dictRemove == null)
				{
					List<SPXmlConfiguration> list = SPXmlConfigurationManager.InstanceCurrentVersion.SelectXmlConfigurations(SPXmlConfiguration.FeatureUpgradeXPath);
					Dictionary<Guid, SPFeatureScope> dictionary = new Dictionary<Guid, SPFeatureScope>();
					string text = SPXmlConfiguration.FeatureUpgradeXPath + "/u:DeprecateSimpleFeature";
					foreach (SPXmlConfiguration spxmlConfiguration in list)
					{
						XmlNodeList xmlNodeList = spxmlConfiguration.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
						if (xmlNodeList == null || xmlNodeList.Count == 0)
						{
							this.Log.DebugTag(2459297U, "Xml config file " + spxmlConfiguration.FileName + " unexpectedly has no FeatureRemove nodes");
						}
						else
						{
							foreach (object obj in xmlNodeList)
							{
								XmlNode xmlNode = (XmlNode)obj;
								Guid guid;
								SPFeatureScope spfeatureScope;
								try
								{
									guid = new Guid(xmlNode.Attributes["Id"].Value);
									spfeatureScope = (SPFeatureScope)Enum.Parse(typeof(SPFeatureScope), xmlNode.Attributes["Scope"].Value);
									this.Log.DebugTag(2459298U, string.Format(CultureInfo.InvariantCulture, "Feature [Id = {0}, Scope = {1}] is registered to be deprecated", new object[] { guid, spfeatureScope }));
								}
								catch (Exception ex)
								{
									this.Log.DebugTag(2459299U, "Skip FeatureRemove element, because error encountered: " + ex.Message);
									continue;
								}
								if (!dictionary.ContainsKey(guid))
								{
									dictionary[guid] = spfeatureScope;
								}
							}
						}
					}
					this.m_dictRemove = dictionary;
				}
				return this.m_dictRemove;
			}
		}

		// Token: 0x0601E371 RID: 123761 RVA: 0x00A75DF8 File Offset: 0x00A73FF8
		internal SPXmlFeatureUpgradeConfiguration(SPLog log)
		{
			this.m_log = log;
		}

		// Token: 0x0601E372 RID: 123762 RVA: 0x00A75E07 File Offset: 0x00A74007
		internal bool FeatureToBeDeprecated(Guid featureId)
		{
			return this.RemoveMap.ContainsKey(featureId);
		}

		// Token: 0x0601E373 RID: 123763 RVA: 0x00A75E18 File Offset: 0x00A74018
		internal List<Guid> DeprecateFeatureList(bool bContentOnly)
		{
			List<Guid> list = new List<Guid>();
			foreach (KeyValuePair<Guid, SPFeatureScope> keyValuePair in this.RemoveMap)
			{
				Guid key = keyValuePair.Key;
				SPFeatureScope value = keyValuePair.Value;
				if (!bContentOnly || value == SPFeatureScope.Site || value == SPFeatureScope.Web)
				{
					list.Add(key);
				}
			}
			return list;
		}

		// Token: 0x040192B1 RID: 103089
		private Dictionary<Guid, SPFeatureScope> m_dictRemove;

		// Token: 0x040192B2 RID: 103090
		private SPLog m_log;
	}
}
