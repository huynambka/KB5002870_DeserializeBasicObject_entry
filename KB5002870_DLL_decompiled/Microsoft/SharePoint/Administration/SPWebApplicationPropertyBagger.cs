using System.Collections.Specialized;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPWebApplicationPropertyBagger
{
	protected SPWebApplication m_Application;

	private SPPropertyBag m_Bag;

	private StringDictionary m_OriginalProperties;

	public SPPropertyBag PropertyBag => m_Bag;

	public SPWebApplicationPropertyBagger(SPWebApplication app)
	{
		m_Application = app;
		m_Bag = new SPPropertyBag(GetProperties, UpdateProperties);
	}

	private StringDictionary GetProperties()
	{
		StringDictionary virtualServerProperties = SPBackwardCompatibilityPropertyMapper.GetVirtualServerProperties(m_Application);
		m_OriginalProperties = new StringDictionary();
		foreach (string key in virtualServerProperties.Keys)
		{
			m_OriginalProperties[key] = virtualServerProperties[key];
		}
		return virtualServerProperties;
	}

	protected virtual void UpdateProperties(StringDictionary data)
	{
		SPBackwardCompatibilityPropertyMapper.UpdateVirtualServerProperties(m_Application, data);
		foreach (string key3 in data.Keys)
		{
			if (m_OriginalProperties.ContainsKey(key3))
			{
				m_OriginalProperties.Remove(key3);
			}
		}
		bool flag = false;
		foreach (string key4 in m_OriginalProperties.Keys)
		{
			if (m_Application.Properties.ContainsKey(key4))
			{
				m_Application.Properties.Remove(key4);
				flag = true;
			}
		}
		if (flag)
		{
			m_Application.Update();
		}
	}
}
