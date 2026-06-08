using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages;

internal class ClientWebPartSerializer : BinaryWebPartSerializer
{
	private Dictionary<string, SPPersonalizablePropertyEntry>[] m_personalizableDictionaries;

	internal ClientWebPartSerializer(SPWebPartManager manager, System.Web.UI.WebControls.WebParts.WebPart webPart)
		: base(manager, webPart)
	{
		m_personalizableDictionaries = null;
		ClientWebPart clientWebPart = webPart as ClientWebPart;
		if (clientWebPart.Web == null && manager != null && manager.Web != null)
		{
			clientWebPart.Web = manager.Web;
		}
		if (clientWebPart.ClientWebPartElement == null)
		{
			throw new WebPartPageUserException(clientWebPart.GetClientWebPartElementStatusString());
		}
	}

	protected internal override Dictionary<string, SPPersonalizablePropertyEntry>[] GetPersonalizableProperties()
	{
		EnsurePropertyDictionariesCreated();
		return m_personalizableDictionaries;
	}

	private void EnsurePropertyDictionariesCreated()
	{
		if (m_personalizableDictionaries != null)
		{
			return;
		}
		Dictionary<string, SPPersonalizablePropertyEntry> personalizableProperties = SPWebPartReflectionHelper.GetPersonalizableProperties(typeof(ClientWebPart));
		Dictionary<string, SPPersonalizablePropertyEntry> dictionary = null;
		if (base.WebPart is ClientWebPart clientWebPart)
		{
			dictionary = SPWebPartReflectionHelper.CreatePersonalizablePropertyDictionary();
			foreach (ClientWebPartProperty item in (IEnumerable<ClientWebPartProperty>)clientWebPart.Properties)
			{
				AddItemToExtendedPersionalizablePropertiesDictionary(personalizableProperties, dictionary, item);
			}
		}
		m_personalizableDictionaries = new Dictionary<string, SPPersonalizablePropertyEntry>[2] { personalizableProperties, dictionary };
	}

	protected override bool DoesPersonalizedPropertValueMatchDefaultValue(SPPersonalizablePropertyEntry spPersonalizablePropertyEntry, object value, Control defaultControl)
	{
		if (spPersonalizablePropertyEntry is ClientWebPartPropertyEntry clientWebPartPropertyEntry)
		{
			return clientWebPartPropertyEntry.DoesPropertValueMatchDefaultValue;
		}
		return base.DoesPersonalizedPropertValueMatchDefaultValue(spPersonalizablePropertyEntry, value, defaultControl);
	}

	private void AddItemToExtendedPersionalizablePropertiesDictionary(Dictionary<string, SPPersonalizablePropertyEntry> baseProperties, Dictionary<string, SPPersonalizablePropertyEntry> dictionary, ClientWebPartProperty clientWebPartProperty)
	{
		if (!baseProperties.ContainsKey(clientWebPartProperty.Name))
		{
			ClientWebPart clientWebPart = base.WebPart as ClientWebPart;
			if (!clientWebPart.ClientWebPartElement.PropertiesMetadata.TryGetValue(clientWebPartProperty.Name, out var value))
			{
				value = null;
			}
			clientWebPartProperty.SetPropertyMetadata(clientWebPart, value);
			if (clientWebPartProperty.PropertyMetadata == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("ClientWebPart_PropertyDoesNotExist", clientWebPartProperty.Name, clientWebPart.WebPartName));
			}
			clientWebPartProperty.TestIfCurrentValueValid();
			ClientWebPartPropertyEntry value2 = new ClientWebPartPropertyEntry(clientWebPartProperty);
			dictionary[clientWebPartProperty.Name] = value2;
		}
	}
}
