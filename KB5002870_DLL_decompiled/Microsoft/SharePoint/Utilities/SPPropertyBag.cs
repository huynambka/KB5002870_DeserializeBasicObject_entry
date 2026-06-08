using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPPropertyBag : StringDictionary
{
	internal delegate StringDictionary GetProperties();

	internal delegate void UpdateProperties(StringDictionary data);

	private GetProperties m_GetProperties;

	private UpdateProperties m_UpdateProperties;

	internal SPPropertyBag(GetProperties getProperties, UpdateProperties updateProperties)
	{
		m_GetProperties = getProperties;
		m_UpdateProperties = updateProperties;
		StringDictionary stringDictionary = m_GetProperties();
		IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)stringDictionary.GetEnumerator();
		while (dictionaryEnumerator.MoveNext())
		{
			base.Add(dictionaryEnumerator.Key.ToString(), dictionaryEnumerator.Value.ToString());
		}
	}

	public void Update()
	{
		m_UpdateProperties(this);
	}
}
