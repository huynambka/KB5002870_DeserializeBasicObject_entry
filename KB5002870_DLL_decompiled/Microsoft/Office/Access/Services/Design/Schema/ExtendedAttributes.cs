using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Design.Tables;

namespace Microsoft.Office.Access.Services.Design.Schema;

[DataContract]
public class ExtendedAttributes
{
	private Dictionary<string, string> m_extendedAttributes = new Dictionary<string, string>();

	internal bool HasExtendedAttributes => m_extendedAttributes.Count > 0;

	[DataMember]
	public Dictionary<string, string> Attributes
	{
		get
		{
			return m_extendedAttributes;
		}
		set
		{
			m_extendedAttributes = value;
		}
	}

	internal void Add(string key, string value)
	{
		m_extendedAttributes.Add(key, value);
	}

	internal static bool EqualsDefinition(ExtendedAttributes extendedAttributesLhs, ExtendedAttributes extendedAttributesRhs)
	{
		if (extendedAttributesLhs == null || extendedAttributesRhs == null)
		{
			if (extendedAttributesLhs == null)
			{
				return extendedAttributesRhs == null;
			}
			return false;
		}
		foreach (string key in extendedAttributesLhs.m_extendedAttributes.Keys)
		{
			if (!extendedAttributesRhs.m_extendedAttributes.ContainsKey(key) || !string.Equals(extendedAttributesLhs.m_extendedAttributes[key], extendedAttributesRhs.m_extendedAttributes[key], StringComparison.Ordinal))
			{
				return false;
			}
		}
		return true;
	}

	internal string GetExtendedAttributesInXml()
	{
		return GetExtendedAttributesElement()?.ToString(SaveOptions.OmitDuplicateNamespaces);
	}

	internal XElement GetExtendedAttributesElement()
	{
		if (!HasExtendedAttributes)
		{
			return null;
		}
		XElement xElement = new XElement(TableDefinition.AxlExtendedAttributesElement);
		foreach (KeyValuePair<string, string> extendedAttribute in m_extendedAttributes)
		{
			xElement.Add(new XElement(TableDefinition.AxlExtendedAttributeElement, new XAttribute(TableDefinition.NameAttribute, extendedAttribute.Key), new XAttribute(TableDefinition.ValueAttribute, extendedAttribute.Value)));
		}
		return xElement;
	}

	internal bool HasAttribute(string key)
	{
		return m_extendedAttributes.ContainsKey(key);
	}

	internal void SetExtendedAttributesFromXml(XElement node)
	{
		m_extendedAttributes.Clear();
		if (node == null)
		{
			return;
		}
		foreach (XElement item in node.Elements(TableDefinition.AxlExtendedAttributeElement))
		{
			m_extendedAttributes[item.Attribute(TableDefinition.NameAttribute).Value] = item.Attribute(TableDefinition.ValueAttribute).Value;
		}
	}
}
