using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web.UI;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FA9 RID: 12201
	internal class TypeCacheBuilder
	{
		// Token: 0x0601D8DA RID: 121050 RVA: 0x00A2C6E4 File Offset: 0x00A2A8E4
		static TypeCacheBuilder()
		{
			TypeCacheBuilder._xmlAttributesIgnore.XmlIgnore = true;
		}

		// Token: 0x0601D8DB RID: 121051 RVA: 0x00A2C6FB File Offset: 0x00A2A8FB
		internal TypeCacheBuilder(Type type, CultureInfo AssemblyCulture)
		{
			this._type = type;
			this._assemblyCulture = AssemblyCulture;
		}

		// Token: 0x0601D8DC RID: 121052 RVA: 0x00A2C714 File Offset: 0x00A2A914
		private void CheckNamespace(string ns, PropertyInfo pi)
		{
			if (ns == null || ns.Length == 0 || (ns == "http://schemas.microsoft.com/WebPart/v2" && pi.DeclaringType.Assembly != typeof(WebPart).Assembly))
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("BadXmlNamespace"));
			}
		}

		// Token: 0x0601D8DD RID: 121053 RVA: 0x00A2C76C File Offset: 0x00A2A96C
		private string GetNamespaceFromRootAttribute(PropertyInfo pi)
		{
			string text = null;
			Type declaringType = pi.DeclaringType;
			object[] array = declaringType.GetCustomAttributes(typeof(XmlRootAttribute), true);
			if (array != null && array.Length > 0)
			{
				XmlRootAttribute xmlRootAttribute = (XmlRootAttribute)array[0];
				text = xmlRootAttribute.Namespace;
			}
			if (text == null)
			{
				array = declaringType.GetCustomAttributes(typeof(XmlTypeAttribute), true);
				if (array != null && array.Length > 0)
				{
					XmlTypeAttribute xmlTypeAttribute = (XmlTypeAttribute)array[0];
					text = xmlTypeAttribute.Namespace;
				}
			}
			return text;
		}

		// Token: 0x0601D8DE RID: 121054 RVA: 0x00A2C7E0 File Offset: 0x00A2A9E0
		private string EnsureNamespace(PropertyInfo pi, XmlAttributes xmlAttrs)
		{
			string text;
			if (xmlAttrs.XmlElements.Count > 0)
			{
				XmlElementAttribute xmlElementAttribute = xmlAttrs.XmlElements[0];
				if (xmlElementAttribute.Namespace == null)
				{
					xmlElementAttribute.Namespace = this.GetNamespaceFromRootAttribute(pi);
				}
				text = xmlElementAttribute.Namespace;
			}
			else if (xmlAttrs.XmlAnyElements.Count > 0)
			{
				XmlAnyElementAttribute xmlAnyElementAttribute = xmlAttrs.XmlAnyElements[0];
				if (xmlAnyElementAttribute.Namespace == null || xmlAnyElementAttribute.Namespace.Length == 0)
				{
					xmlAnyElementAttribute.Namespace = this.GetNamespaceFromRootAttribute(pi);
				}
				text = xmlAnyElementAttribute.Namespace;
			}
			else if (this.IsArrayProp(pi))
			{
				XmlArrayAttribute xmlArrayAttribute = xmlAttrs.XmlArray;
				if (xmlArrayAttribute == null)
				{
					xmlArrayAttribute = new XmlArrayAttribute();
					xmlAttrs.XmlArray = xmlArrayAttribute;
				}
				if (xmlArrayAttribute.Namespace == null)
				{
					xmlArrayAttribute.Namespace = this.GetNamespaceFromRootAttribute(pi);
				}
				text = xmlArrayAttribute.Namespace;
			}
			else
			{
				XmlElementAttribute xmlElementAttribute2 = new XmlElementAttribute(pi.Name);
				xmlElementAttribute2.Namespace = this.GetNamespaceFromRootAttribute(pi);
				xmlAttrs.XmlElements.Insert(0, xmlElementAttribute2);
				text = xmlElementAttribute2.Namespace;
			}
			this.CheckNamespace(text, pi);
			return text;
		}

		// Token: 0x0601D8DF RID: 121055 RVA: 0x00A2C8EC File Offset: 0x00A2AAEC
		private void AddIgnore(XmlAttributeOverrides attrs, MemberInfo mi, bool includeDeclaringType)
		{
			XmlAttributes xmlAttributes = attrs[mi.DeclaringType, mi.Name];
			if (xmlAttributes != null)
			{
				return;
			}
			if (includeDeclaringType)
			{
				attrs.Add(mi.DeclaringType, mi.Name, TypeCacheBuilder._xmlAttributesIgnore);
			}
			Type type = mi.DeclaringType;
			while (type != typeof(Control) && type != null)
			{
				type = type.BaseType;
				attrs.Add(type, mi.Name, TypeCacheBuilder._xmlAttributesIgnore);
			}
		}

		// Token: 0x0601D8E0 RID: 121056 RVA: 0x00A2C967 File Offset: 0x00A2AB67
		private bool IsArrayProp(PropertyInfo pi)
		{
			return pi.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(pi.PropertyType);
		}

		// Token: 0x0601D8E1 RID: 121057 RVA: 0x00A2C998 File Offset: 0x00A2AB98
		private bool HasEmptyXmlAnyElement(XmlAnyElementAttributes attrs)
		{
			foreach (object obj in attrs)
			{
				XmlAnyElementAttribute xmlAnyElementAttribute = (XmlAnyElementAttribute)obj;
				if (xmlAnyElementAttribute.Name == null || xmlAnyElementAttribute.Name.Length == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601D8E2 RID: 121058 RVA: 0x00A2CA04 File Offset: 0x00A2AC04
		private void AddPersistedName(string name, string ns, ref Hashtable persistedNames, PropertyInfo pi)
		{
			string text;
			if (name == null || name.Length == 0)
			{
				text = ns + ":" + pi.Name;
			}
			else
			{
				text = ns + ":" + name;
			}
			if (persistedNames == null)
			{
				persistedNames = new Hashtable();
			}
			persistedNames.Add(text.ToLower(this._assemblyCulture), pi.Name);
		}

		// Token: 0x0601D8E3 RID: 121059 RVA: 0x00A2CA64 File Offset: 0x00A2AC64
		internal XmlSerializer CreateXmlSerializer(Storage storage, bool buildPersistedNames, bool shouldExcludeSpecialProperties, ref Hashtable persistedNames, ref Hashtable namespaces, ref Hashtable dwpNamespaces)
		{
			XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
			foreach (FieldInfo fieldInfo in this._type.GetFields())
			{
				this.AddIgnore(xmlAttributeOverrides, fieldInfo, true);
			}
			foreach (PropertyInfo propertyInfo in this._type.GetProperties())
			{
				WebPartStorageAttribute webPartStorageAttributeForXmlDeserialization = WebPartStorageAttribute.GetWebPartStorageAttributeForXmlDeserialization(this._type, propertyInfo);
				bool flag = false;
				if (webPartStorageAttributeForXmlDeserialization.Storage == Storage.None || (storage != Storage.None && webPartStorageAttributeForXmlDeserialization.Storage != storage) || (webPartStorageAttributeForXmlDeserialization.ControlledExport && shouldExcludeSpecialProperties))
				{
					this.AddIgnore(xmlAttributeOverrides, propertyInfo, true);
				}
				else
				{
					this.AddIgnore(xmlAttributeOverrides, propertyInfo, false);
					XmlAttributes xmlAttributes = new XmlAttributes(new TypeCacheBuilder.CustomAttributeProvider(propertyInfo));
					if (xmlAttributes.XmlAnyAttribute != null || (xmlAttributes.XmlAnyElements.Count > 0 && this.HasEmptyXmlAnyElement(xmlAttributes.XmlAnyElements)) || xmlAttributes.XmlAttribute != null || xmlAttributes.XmlIgnore || xmlAttributes.XmlRoot != null)
					{
						if (propertyInfo.DeclaringType != typeof(WebPart) && propertyInfo.Name != "UnknownXmlElements")
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("ConflictingAttributes"));
						}
						if (storage == Storage.Personal)
						{
							xmlAttributeOverrides.Add(propertyInfo.DeclaringType, propertyInfo.Name, TypeCacheBuilder._xmlAttributesIgnore);
							goto IL_03D2;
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
							goto IL_03D2;
						}
						if (!this.IsArrayProp(propertyInfo))
						{
							throw new WebPartPageUserException(WebPartPageResource.GetString("MissingSetMethod"));
						}
					}
					if (!flag)
					{
						string text = this.EnsureNamespace(propertyInfo, xmlAttributes);
						string text2 = propertyInfo.Name;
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
							text = xmlAttributes.XmlElements[0].Namespace;
							if (xmlAttributes.XmlElements[0].ElementName != null && xmlAttributes.XmlElements[0].ElementName.Length > 0)
							{
								text2 = xmlAttributes.XmlElements[0].ElementName;
							}
						}
						else if (xmlAttributes.XmlAnyElements.Count > 0)
						{
							text = xmlAttributes.XmlAnyElements[0].Namespace;
							if (xmlAttributes.XmlAnyElements[0].Name != null && xmlAttributes.XmlAnyElements[0].Name.Length > 0)
							{
								text2 = xmlAttributes.XmlAnyElements[0].Name;
							}
						}
						string text3 = propertyInfo.Name.ToLower(CultureInfo.InvariantCulture);
						if (!namespaces.Contains(text3))
						{
							namespaces.Add(text3, new TypeCacheEntry.PropertyMapping(text, text2));
						}
						string text4 = text2.ToLower(CultureInfo.InvariantCulture);
						if (!dwpNamespaces.Contains(text4))
						{
							dwpNamespaces.Add(text4, new TypeCacheEntry.PropertyMapping(text, text2));
						}
					}
					if (xmlAttributes.XmlDefaultValue == DBNull.Value && propertyInfo.DeclaringType.GetMethod("ShouldSerialize" + propertyInfo.Name, new Type[0]) == null)
					{
						throw new WebPartPageUserException(WebPartPageResource.GetString("MissingShouldSerializeMethod", new object[] { propertyInfo.Name }));
					}
					xmlAttributeOverrides.Add(propertyInfo.DeclaringType, propertyInfo.Name, xmlAttributes);
					if (buildPersistedNames)
					{
						if (xmlAttributes.XmlElements.Count > 0)
						{
							XmlElementAttribute xmlElementAttribute = xmlAttributes.XmlElements[0];
							this.AddPersistedName(xmlElementAttribute.ElementName, xmlElementAttribute.Namespace, ref persistedNames, propertyInfo);
						}
						else if (xmlAttributes.XmlAnyElements.Count > 0 && !flag)
						{
							XmlAnyElementAttribute xmlAnyElementAttribute = xmlAttributes.XmlAnyElements[0];
							this.AddPersistedName(xmlAnyElementAttribute.Name, xmlAnyElementAttribute.Namespace, ref persistedNames, propertyInfo);
						}
					}
				}
				IL_03D2:;
			}
			XmlAttributes xmlAttributes2 = new XmlAttributes();
			xmlAttributes2.XmlRoot = new XmlRootAttribute("WebPart");
			xmlAttributes2.XmlRoot.Namespace = "http://schemas.microsoft.com/WebPart/v2";
			xmlAttributeOverrides.Add(this._type, xmlAttributes2);
			new PermissionSet(PermissionState.Unrestricted).Assert();
			XmlSerializer xmlSerializer;
			try
			{
				xmlSerializer = new XmlSerializer(this._type, xmlAttributeOverrides);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return xmlSerializer;
		}

		// Token: 0x04018BA4 RID: 101284
		private static XmlAttributes _xmlAttributesIgnore = new XmlAttributes();

		// Token: 0x04018BA5 RID: 101285
		private Type _type;

		// Token: 0x04018BA6 RID: 101286
		private CultureInfo _assemblyCulture;

		// Token: 0x02002FAA RID: 12202
		internal class CustomAttributeProvider : ICustomAttributeProvider
		{
			// Token: 0x0601D8E4 RID: 121060 RVA: 0x00A2CEC0 File Offset: 0x00A2B0C0
			public CustomAttributeProvider(PropertyInfo pi)
			{
				this._pi = pi;
			}

			// Token: 0x0601D8E5 RID: 121061 RVA: 0x00A2CED0 File Offset: 0x00A2B0D0
			public object[] GetCustomAttributes(Type attributeType, bool inherit)
			{
				object[] customAttributes = this._pi.GetCustomAttributes(attributeType, inherit);
				if (customAttributes == null)
				{
					return null;
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in customAttributes)
				{
					if (!(obj is ObsoleteAttribute))
					{
						arrayList.Add(obj);
					}
				}
				return arrayList.ToArray();
			}

			// Token: 0x0601D8E6 RID: 121062 RVA: 0x00A2CF28 File Offset: 0x00A2B128
			public object[] GetCustomAttributes(bool inherit)
			{
				object[] customAttributes = this._pi.GetCustomAttributes(inherit);
				if (customAttributes == null)
				{
					return null;
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in customAttributes)
				{
					if (!(obj is ObsoleteAttribute))
					{
						arrayList.Add(obj);
					}
				}
				return arrayList.ToArray();
			}

			// Token: 0x0601D8E7 RID: 121063 RVA: 0x00A2CF7C File Offset: 0x00A2B17C
			public bool IsDefined(Type attributeType, bool inherit)
			{
				return this._pi.IsDefined(attributeType, inherit);
			}

			// Token: 0x04018BA7 RID: 101287
			private PropertyInfo _pi;
		}
	}
}
