using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.WebPartPages;

internal class TypeCacheBuilder
{
	internal class CustomAttributeProvider : ICustomAttributeProvider
	{
		private PropertyInfo _pi;

		public CustomAttributeProvider(PropertyInfo pi)
		{
			_pi = pi;
		}

		public object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			object[] customAttributes = _pi.GetCustomAttributes(attributeType, inherit);
			if (customAttributes == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			object[] array = customAttributes;
			foreach (object obj in array)
			{
				if (!(obj is ObsoleteAttribute))
				{
					arrayList.Add(obj);
				}
			}
			return arrayList.ToArray();
		}

		public object[] GetCustomAttributes(bool inherit)
		{
			object[] customAttributes = _pi.GetCustomAttributes(inherit);
			if (customAttributes == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			object[] array = customAttributes;
			foreach (object obj in array)
			{
				if (!(obj is ObsoleteAttribute))
				{
					arrayList.Add(obj);
				}
			}
			return arrayList.ToArray();
		}

		public bool IsDefined(Type attributeType, bool inherit)
		{
			return _pi.IsDefined(attributeType, inherit);
		}
	}

	private static XmlAttributes _xmlAttributesIgnore;

	private Type _type;

	private CultureInfo _assemblyCulture;

	static TypeCacheBuilder()
	{
		_xmlAttributesIgnore = new XmlAttributes();
		_xmlAttributesIgnore.XmlIgnore = true;
	}

	internal TypeCacheBuilder(Type type, CultureInfo AssemblyCulture)
	{
		_type = type;
		_assemblyCulture = AssemblyCulture;
	}

	private void CheckNamespace(string ns, PropertyInfo pi)
	{
		if (ns == null || ns.Length == 0 || (ns == "http://schemas.microsoft.com/WebPart/v2" && pi.DeclaringType.Assembly != typeof(WebPart).Assembly))
		{
			throw new WebPartPageUserException(WebPartPageResource.GetString("BadXmlNamespace"));
		}
	}

	private string GetNamespaceFromRootAttribute(PropertyInfo pi)
	{
		string text = null;
		Type declaringType = pi.DeclaringType;
		object[] customAttributes = declaringType.GetCustomAttributes(typeof(XmlRootAttribute), inherit: true);
		if (customAttributes != null && customAttributes.Length > 0)
		{
			XmlRootAttribute xmlRootAttribute = (XmlRootAttribute)customAttributes[0];
			text = xmlRootAttribute.Namespace;
		}
		if (text == null)
		{
			customAttributes = declaringType.GetCustomAttributes(typeof(XmlTypeAttribute), inherit: true);
			if (customAttributes != null && customAttributes.Length > 0)
			{
				XmlTypeAttribute xmlTypeAttribute = (XmlTypeAttribute)customAttributes[0];
				text = xmlTypeAttribute.Namespace;
			}
		}
		return text;
	}

	private string EnsureNamespace(PropertyInfo pi, XmlAttributes xmlAttrs)
	{
		string text = null;
		if (xmlAttrs.XmlElements.Count > 0)
		{
			XmlElementAttribute xmlElementAttribute = xmlAttrs.XmlElements[0];
			if (xmlElementAttribute.Namespace == null)
			{
				xmlElementAttribute.Namespace = GetNamespaceFromRootAttribute(pi);
			}
			text = xmlElementAttribute.Namespace;
		}
		else if (xmlAttrs.XmlAnyElements.Count > 0)
		{
			XmlAnyElementAttribute xmlAnyElementAttribute = xmlAttrs.XmlAnyElements[0];
			if (xmlAnyElementAttribute.Namespace == null || xmlAnyElementAttribute.Namespace.Length == 0)
			{
				xmlAnyElementAttribute.Namespace = GetNamespaceFromRootAttribute(pi);
			}
			text = xmlAnyElementAttribute.Namespace;
		}
		else if (IsArrayProp(pi))
		{
			XmlArrayAttribute xmlArrayAttribute = xmlAttrs.XmlArray;
			if (xmlArrayAttribute == null)
			{
				xmlArrayAttribute = (xmlAttrs.XmlArray = new XmlArrayAttribute());
			}
			if (xmlArrayAttribute.Namespace == null)
			{
				xmlArrayAttribute.Namespace = GetNamespaceFromRootAttribute(pi);
			}
			text = xmlArrayAttribute.Namespace;
		}
		else
		{
			XmlElementAttribute xmlElementAttribute2 = new XmlElementAttribute(pi.Name);
			xmlElementAttribute2.Namespace = GetNamespaceFromRootAttribute(pi);
			xmlAttrs.XmlElements.Insert(0, xmlElementAttribute2);
			text = xmlElementAttribute2.Namespace;
		}
		CheckNamespace(text, pi);
		return text;
	}

	private void AddIgnore(XmlAttributeOverrides attrs, MemberInfo mi, bool includeDeclaringType)
	{
		XmlAttributes xmlAttributes = attrs[mi.DeclaringType, mi.Name];
		if (xmlAttributes == null)
		{
			if (includeDeclaringType)
			{
				attrs.Add(mi.DeclaringType, mi.Name, _xmlAttributesIgnore);
			}
			Type type = mi.DeclaringType;
			while (type != typeof(Control) && type != null)
			{
				type = type.BaseType;
				attrs.Add(type, mi.Name, _xmlAttributesIgnore);
			}
		}
	}

	private bool IsArrayProp(PropertyInfo pi)
	{
		if (pi.PropertyType != typeof(string))
		{
			return typeof(IEnumerable).IsAssignableFrom(pi.PropertyType);
		}
		return false;
	}

	private bool HasEmptyXmlAnyElement(XmlAnyElementAttributes attrs)
	{
		foreach (XmlAnyElementAttribute attr in attrs)
		{
			if (attr.Name == null || attr.Name.Length == 0)
			{
				return true;
			}
		}
		return false;
	}

	private void AddPersistedName(string name, string ns, ref Hashtable persistedNames, PropertyInfo pi)
	{
		string text = ((name != null && name.Length != 0) ? (ns + ":" + name) : (ns + ":" + pi.Name));
		if (persistedNames == null)
		{
			persistedNames = new Hashtable();
		}
		persistedNames.Add(text.ToLower(_assemblyCulture), pi.Name);
	}

	internal XmlSerializer CreateXmlSerializer(Storage storage, bool buildPersistedNames, bool shouldExcludeSpecialProperties, ref Hashtable persistedNames, ref Hashtable namespaces, ref Hashtable dwpNamespaces)
	{
		XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
		FieldInfo[] fields = _type.GetFields();
		foreach (FieldInfo mi in fields)
		{
			AddIgnore(xmlAttributeOverrides, mi, includeDeclaringType: true);
		}
		PropertyInfo[] properties = _type.GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(_type, propertyInfo);
			bool flag = false;
			if (webPartStorageAttributeForXmlDeserialization.Storage == Storage.None || (storage != Storage.None && webPartStorageAttributeForXmlDeserialization.Storage != storage) || (webPartStorageAttributeForXmlDeserialization.ControlledExport && shouldExcludeSpecialProperties))
			{
				AddIgnore(xmlAttributeOverrides, propertyInfo, includeDeclaringType: true);
				continue;
			}
			AddIgnore(xmlAttributeOverrides, propertyInfo, includeDeclaringType: false);
			XmlAttributes xmlAttributes = new XmlAttributes(new CustomAttributeProvider(propertyInfo));
			if (xmlAttributes.XmlAnyAttribute != null || (xmlAttributes.XmlAnyElements.Count > 0 && HasEmptyXmlAnyElement(xmlAttributes.XmlAnyElements)) || xmlAttributes.XmlAttribute != null || xmlAttributes.XmlIgnore || xmlAttributes.XmlRoot != null)
			{
				if (propertyInfo.DeclaringType != typeof(WebPart) && propertyInfo.Name != "UnknownXmlElements")
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("ConflictingAttributes"));
				}
				if (storage == Storage.Personal)
				{
					xmlAttributeOverrides.Add(propertyInfo.DeclaringType, propertyInfo.Name, _xmlAttributesIgnore);
					continue;
				}
				flag = true;
			}
			if (!propertyInfo.CanRead)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MissingGetMethod"));
			}
			if (!propertyInfo.CanWrite)
			{
				if (!Attribute.IsDefined(propertyInfo, typeof(WebPartStorageAttribute)))
				{
					continue;
				}
				if (!IsArrayProp(propertyInfo))
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("MissingSetMethod"));
				}
			}
			if (!flag)
			{
				string ns = EnsureNamespace(propertyInfo, xmlAttributes);
				string text = propertyInfo.Name;
				if (namespaces == null)
				{
					namespaces = new Hashtable();
				}
				if (dwpNamespaces == null)
				{
					dwpNamespaces = new Hashtable();
				}
				if (xmlAttributes.XmlElements.Count > 0)
				{
					ns = xmlAttributes.XmlElements[0].Namespace;
					if (xmlAttributes.XmlElements[0].ElementName != null && xmlAttributes.XmlElements[0].ElementName.Length > 0)
					{
						text = xmlAttributes.XmlElements[0].ElementName;
					}
				}
				else if (xmlAttributes.XmlAnyElements.Count > 0)
				{
					ns = xmlAttributes.XmlAnyElements[0].Namespace;
					if (xmlAttributes.XmlAnyElements[0].Name != null && xmlAttributes.XmlAnyElements[0].Name.Length > 0)
					{
						text = xmlAttributes.XmlAnyElements[0].Name;
					}
				}
				string key = propertyInfo.Name.ToLower(CultureInfo.InvariantCulture);
				if (!namespaces.Contains(key))
				{
					namespaces.Add(key, new TypeCacheEntry.PropertyMapping(ns, text));
				}
				string key2 = text.ToLower(CultureInfo.InvariantCulture);
				if (!dwpNamespaces.Contains(key2))
				{
					dwpNamespaces.Add(key2, new TypeCacheEntry.PropertyMapping(ns, text));
				}
			}
			if (xmlAttributes.XmlDefaultValue == DBNull.Value && propertyInfo.DeclaringType.GetMethod("ShouldSerialize" + propertyInfo.Name, new Type[0]) == null)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("MissingShouldSerializeMethod", propertyInfo.Name));
			}
			xmlAttributeOverrides.Add(propertyInfo.DeclaringType, propertyInfo.Name, xmlAttributes);
			if (buildPersistedNames)
			{
				if (xmlAttributes.XmlElements.Count > 0)
				{
					XmlElementAttribute xmlElementAttribute = xmlAttributes.XmlElements[0];
					AddPersistedName(xmlElementAttribute.ElementName, xmlElementAttribute.Namespace, ref persistedNames, propertyInfo);
				}
				else if (xmlAttributes.XmlAnyElements.Count > 0 && !flag)
				{
					XmlAnyElementAttribute xmlAnyElementAttribute = xmlAttributes.XmlAnyElements[0];
					AddPersistedName(xmlAnyElementAttribute.Name, xmlAnyElementAttribute.Namespace, ref persistedNames, propertyInfo);
				}
			}
		}
		XmlAttributes xmlAttributes2 = new XmlAttributes();
		xmlAttributes2.XmlRoot = new XmlRootAttribute("WebPart");
		xmlAttributes2.XmlRoot.Namespace = "http://schemas.microsoft.com/WebPart/v2";
		xmlAttributeOverrides.Add(_type, xmlAttributes2);
		new PermissionSet(PermissionState.Unrestricted).Assert();
		try
		{
			return new XmlSerializer(_type, xmlAttributeOverrides);
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}
}
