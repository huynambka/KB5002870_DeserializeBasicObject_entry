using System.Collections.Specialized;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPClusterPropertyBagger
{
	protected SPAdministrationWebApplication m_Application;

	private SPPropertyBag m_Bag;

	private StringDictionary m_OriginalProperties;

	public SPPropertyBag PropertyBag => m_Bag;

	public SPClusterPropertyBagger(SPAdministrationWebApplication app)
	{
		m_Application = app;
		m_Bag = new SPPropertyBag(GetProperties, UpdateProperties);
	}

	private StringDictionary GetProperties()
	{
		StringDictionary clusterProperties = SPBackwardCompatibilityPropertyMapper.GetClusterProperties(m_Application);
		m_OriginalProperties = new StringDictionary();
		foreach (string key in clusterProperties.Keys)
		{
			m_OriginalProperties[key] = clusterProperties[key];
		}
		return clusterProperties;
	}

	protected virtual void UpdateProperties(StringDictionary data)
	{
		SPBackwardCompatibilityPropertyMapper.UpdateClusterProperties(m_Application, data);
		foreach (string key3 in data.Keys)
		{
			if (m_OriginalProperties.ContainsKey(key3))
			{
				m_OriginalProperties.Remove(key3);
			}
		}
		bool flag = false;
		SPFarm farm = m_Application.Farm;
		foreach (string key4 in m_OriginalProperties.Keys)
		{
			if (farm.Properties.ContainsKey(key4))
			{
				farm.Properties.Remove(key4);
				flag = true;
			}
		}
		if (flag)
		{
			farm.Update();
		}
	}
}
