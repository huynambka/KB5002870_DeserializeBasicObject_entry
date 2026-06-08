using System.Collections.Generic;
using System.Reflection;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPUserCodeWebPartSerializer : BinaryWebPartSerializer
{
	private Dictionary<string, SPPersonalizablePropertyEntry>[] m_personalizableDictionaries;

	private string[][] m_unverifiedProperties;

	private bool m_enforcePropertiesValidated;

	internal SPUserCodeWebPartSerializer(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
		: this(manager, webPart, enforcePropertiesValidated: true)
	{
	}

	internal SPUserCodeWebPartSerializer(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart, bool enforcePropertiesValidated)
		: base(manager, webPart)
	{
		m_personalizableDictionaries = null;
		m_enforcePropertiesValidated = enforcePropertiesValidated;
	}

	protected override void OnBeginSerialize()
	{
		if (m_enforcePropertiesValidated)
		{
			SPUserCodeWebPart sPUserCodeWebPart = base.WebPart as SPUserCodeWebPart;
			sPUserCodeWebPart.EnsurePropertiesValidForDatabasePersistence(base.WebPartManager);
		}
	}

	protected internal override Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
	{
		EnsurePropertyDictionariesCreated();
		return m_personalizableDictionaries;
	}

	protected override string[][] GetUnverifiedPersonalizableProperties()
	{
		EnsurePropertyDictionariesCreated();
		return m_unverifiedProperties;
	}

	private void EnsurePropertyDictionariesCreated()
	{
		if (m_personalizableDictionaries != null)
		{
			return;
		}
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(System.Web.UI.WebControls.WebParts.WebPart));
		Dictionary<string, SPPersonalizablePropertyEntry> dictionary = null;
		if (base.WebPart is SPUserCodeWebPart sPUserCodeWebPart)
		{
			Dictionary<string, string> dictionary2 = null;
			dictionary = SPWebPartReflectionHelper.CreatePersonalizablePropertyDictionary();
			foreach (SPUserCodeProperty property in sPUserCodeWebPart.Properties)
			{
				if (property.PersonalizableAttribute != null)
				{
					AddItemToExtendedPersionalizablePropertiesDictionary(personalizableProperties, dictionary, property, property.PersonalizableAttribute.Scope);
					continue;
				}
				if (dictionary2 == null)
				{
					dictionary2 = new Dictionary<string, string>();
				}
				dictionary2.Add(property.Name, property.Value);
			}
			if (dictionary2 != null && dictionary2.Count > 0)
			{
				m_unverifiedProperties = new string[dictionary2.Count][];
				int num = 0;
				foreach (string key in dictionary2.Keys)
				{
					m_unverifiedProperties[num] = new string[2];
					m_unverifiedProperties[num][0] = key;
					m_unverifiedProperties[num][1] = dictionary2[key];
					num++;
				}
			}
		}
		m_personalizableDictionaries = new Dictionary<string, SPPersonalizablePropertyEntry>[2] { personalizableProperties, dictionary };
	}

	protected override Dictionary<string, PropertyInfo> GetNonPersonalizableProperties()
	{
		return SPWebPartReflectionHelper.GetNonPersonalizableProperties(typeof(System.Web.UI.WebControls.WebParts.WebPart));
	}

	protected override object ConvertPropertyValueToLinkFixup(object property, object value)
	{
		if (property is SPUserCodePropertyEntry && value is Pair)
		{
			value = SPUserCodePropertyPersistence.GetPopertyValueFromPersisted((Pair)value);
		}
		return value;
	}

	protected override object ConvertFromLinkFixupToPropertyValue(object property, object value)
	{
		if (property is SPUserCodePropertyEntry)
		{
			value = ((SPUserCodePropertyEntry)property).ConvertToPersisted(value);
		}
		return value;
	}

	protected override bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
	{
		if (spPersonalizablePropertyEntry.IsWebPartBaseProperty)
		{
			return base.DoesPersonalizedPropertValueMatchDefaultValue(spPersonalizablePropertyEntry, value, defaultControl);
		}
		return false;
	}

	private void AddItemToExtendedPersionalizablePropertiesDictionary(Dictionary<string, SPPersonalizablePropertyEntry> baseProperties, Dictionary<string, SPPersonalizablePropertyEntry> dictionary, SPUserCodeProperty userCodeProperty, PersonalizationScope scope)
	{
		if (!baseProperties.ContainsKey(userCodeProperty.Name))
		{
			SPUserCodePropertyEntry value = new SPUserCodePropertyEntry(userCodeProperty, scope);
			dictionary[userCodeProperty.Name] = value;
		}
	}
}
