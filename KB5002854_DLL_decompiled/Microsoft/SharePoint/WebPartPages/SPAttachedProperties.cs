using System;
using System.Collections;
using System.Collections.Specialized;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPAttachedProperties
{
	private HybridDictionary m_attachedProperties;

	internal IDictionary GetProperties(object hostObject)
	{
		if (hostObject == null)
		{
			throw new ArgumentNullException();
		}
		IDictionary result = null;
		if (hostObject is WebPart webPart)
		{
			result = webPart.GetAttachedProperties();
		}
		else if (m_attachedProperties != null)
		{
			result = (IDictionary)m_attachedProperties[hostObject];
		}
		return result;
	}

	internal void Set(object hostObject, string propertyName, SPAttachedProperty propertyData)
	{
		if (hostObject == null || propertyName == null)
		{
			throw new ArgumentNullException();
		}
		IDictionary dictionary = GetProperties(hostObject);
		if (dictionary == null)
		{
			dictionary = CreatePropertyDictionary(hostObject);
		}
		dictionary[propertyName] = propertyData;
	}

	internal SPAttachedProperty Get(object hostObject, string propertyName)
	{
		SPAttachedProperty result = null;
		if (hostObject == null || propertyName == null)
		{
			throw new ArgumentNullException();
		}
		IDictionary properties = GetProperties(hostObject);
		if (properties != null)
		{
			result = (SPAttachedProperty)properties[propertyName];
		}
		return result;
	}

	internal void Remove(object hostObject, string propertyName)
	{
		if (hostObject == null || propertyName == null)
		{
			throw new ArgumentNullException();
		}
		GetProperties(hostObject)?.Remove(propertyName);
	}

	internal void DeleteProperties(object hostObject)
	{
		if (hostObject != null)
		{
			if (hostObject is WebPart webPart)
			{
				webPart.DeleteAttachedPropertyDictionary();
			}
			else if (m_attachedProperties != null)
			{
				m_attachedProperties.Remove(hostObject);
			}
		}
	}

	private IDictionary CreatePropertyDictionary(object hostObject)
	{
		if (hostObject == null)
		{
			throw new ArgumentNullException();
		}
		IDictionary dictionary;
		if (hostObject is WebPart webPart)
		{
			dictionary = webPart.CreateAttachedPropertyDictionary();
		}
		else
		{
			if (m_attachedProperties == null)
			{
				m_attachedProperties = new HybridDictionary();
			}
			dictionary = (IDictionary)m_attachedProperties[hostObject];
			if (dictionary == null)
			{
				dictionary = new HybridDictionary();
				m_attachedProperties[hostObject] = dictionary;
			}
		}
		return dictionary;
	}
}
