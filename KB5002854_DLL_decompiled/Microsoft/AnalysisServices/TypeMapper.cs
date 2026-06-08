using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

internal sealed class TypeMapper
{
	private XmlAttributeOverrides attributesOverrides;

	private Hashtable includedTypes;

	private DesignXmlSerializerOptions options;

	private object userSerializationOptions;

	private static Dictionary<Type, Dictionary<string, int>> typePropOrderCache = new Dictionary<Type, Dictionary<string, int>>();

	private bool IncludeDesignTimeProperties => (options & DesignXmlSerializerOptions.IgnoreDesignTimeProperties) == 0;

	private bool IncludeRuntimeProperties => (options & DesignXmlSerializerOptions.IgnoreRuntimeProperties) == 0;

	private bool UseNamespaces => (options & DesignXmlSerializerOptions.DoNotUseNamespaces) == 0;

	public TypeMapper(XmlAttributeOverrides overrides)
		: this(overrides, DesignXmlSerializerOptions.Default, null)
	{
	}

	public TypeMapper(XmlAttributeOverrides overrides, DesignXmlSerializerOptions options, object userSerializationOptions)
	{
		attributesOverrides = overrides;
		this.options = options;
		this.userSerializationOptions = userSerializationOptions;
		includedTypes = new Hashtable();
		IncludeStandardTypes();
	}

	private void IncludeStandardTypes()
	{
		includedTypes.Add("xsd:string", typeof(string));
		includedTypes.Add("xsd:boolean", typeof(bool));
		includedTypes.Add("xsd:decimal", typeof(decimal));
		includedTypes.Add("xsd:float", typeof(float));
		includedTypes.Add("xsd:double", typeof(double));
		includedTypes.Add("xsd:byte", typeof(sbyte));
		includedTypes.Add("xsd:unsignedByte", typeof(byte));
		includedTypes.Add("xsd:short", typeof(short));
		includedTypes.Add("xsd:unsignedShort", typeof(ushort));
		includedTypes.Add("xsd:int", typeof(int));
		includedTypes.Add("xsd:unsignedInt", typeof(uint));
		includedTypes.Add("xsd:long", typeof(long));
		includedTypes.Add("xsd:unsignedLong", typeof(ulong));
		includedTypes.Add("xsd:dateTime", typeof(DateTime));
	}

	private void AssignStringIfNotEmpty(ref string dest, string src)
	{
		if (src != null && src != string.Empty)
		{
			dest = src;
		}
	}

	public Type GetIncludedType(string name, XmlReader reader)
	{
		string[] array = name.Split(':');
		if (array.Length == 2)
		{
			return reader.LookupNamespace(array[0]) switch
			{
				"http://www.w3.org/2001/XMLSchema" => (Type)includedTypes["xsd:" + array[1]], 
				"http://schemas.microsoft.com/analysisservices/2010/engine/200/200" => (Type)includedTypes[array[1]], 
				_ => null, 
			};
		}
		return (Type)includedTypes[name];
	}

	private bool IsSpecialMapping(Type type)
	{
		if (!typeof(IXmlSerializable).IsAssignableFrom(type))
		{
			return typeof(XmlNode).IsAssignableFrom(type);
		}
		return true;
	}

	public static bool IsPrimitiveType(Type type)
	{
		if (Type.GetTypeCode(type) == TypeCode.Object && !type.IsEnum)
		{
			return type == typeof(TimeSpan);
		}
		return true;
	}

	public TypeMapping GetTypeModel(MemberMapping member, object obj)
	{
		Type type = obj.GetType();
		if (IsSpecialMapping(type))
		{
			return ImportSpecialMapping(member, obj);
		}
		if (IsPrimitiveType(type))
		{
			return ImportPrimitiveMapping(member, obj);
		}
		if (type.IsArray || obj is ICollection)
		{
			return ImportArrayMapping(member, obj);
		}
		return ImportStructMapping(member.MemberType, obj, isRoot: false);
	}

	public TypeMapping GetTypeModel(Type baseType, object obj)
	{
		return GetTypeModel(baseType, obj, isRoot: false);
	}

	public TypeMapping GetTypeModel(Type baseType, object obj, bool isRoot)
	{
		Type type = obj.GetType();
		if (IsSpecialMapping(type))
		{
			return ImportSpecialMapping(null, obj);
		}
		if (type.IsValueType || type == typeof(string))
		{
			return ImportPrimitiveMapping(null, obj);
		}
		if (type.IsArray || obj is ICollection)
		{
			return ImportArrayMapping(null, obj);
		}
		if (type.IsClass || type.IsInterface)
		{
			return ImportStructMapping(baseType, obj, isRoot);
		}
		return null;
	}

	private SpecialMapping ImportSpecialMapping(MemberMapping mm, object obj)
	{
		return new SpecialMapping();
	}

	private PrimitiveMapping ImportPrimitiveMapping(MemberMapping member, object obj)
	{
		PrimitiveMapping primitiveMapping = new PrimitiveMapping();
		if (member != null && member.XmlAttributes != null && member.XmlAttributes.XmlElements != null && member.XmlAttributes.XmlElements.Count > 0)
		{
			primitiveMapping.DataType = member.XmlAttributes.XmlElements[0].DataType;
		}
		if (member != null && member.MemberType != null && member.MemberType.IsEnum)
		{
			IncludeType(member.MemberType);
		}
		return primitiveMapping;
	}

	private ArrayMapping ImportArrayMapping(MemberMapping mm, object obj)
	{
		ArrayMapping arrayMapping = new ArrayMapping();
		Type type = obj.GetType();
		Type type2 = null;
		string dest = null;
		if (mm != null && mm.XmlAttributes != null && mm.XmlAttributes.XmlArrayItems.Count > 0)
		{
			XmlArrayItemAttribute xmlArrayItemAttribute = mm.XmlAttributes.XmlArrayItems[0];
			TestAndAssignString(ref dest, xmlArrayItemAttribute.ElementName);
			type2 = xmlArrayItemAttribute.Type;
			arrayMapping.IsMemberNullable = xmlArrayItemAttribute.IsNullable;
		}
		if (type2 == null)
		{
			type2 = ((!type.IsArray) ? GetCollectionElementType(type) : type.GetElementType());
		}
		if (dest == null)
		{
			dest = ((type2 != typeof(object)) ? type2.Name : "anyType");
		}
		arrayMapping.MemberType = type2;
		arrayMapping.MemberName = dest;
		if (arrayMapping.ElementName == null)
		{
			if (type2 == typeof(object))
			{
				arrayMapping.ElementName = "ArrayOfAnyType";
			}
			else
			{
				arrayMapping.ElementName = obj.GetType().Name;
			}
		}
		return arrayMapping;
	}

	private static Type GetCollectionElementType(Type type)
	{
		if (typeof(IDictionary).IsAssignableFrom(type))
		{
			throw new XmlSerializationException(SR.Serialization_IDictionaryNotSupported);
		}
		PropertyInfo propertyInfo = null;
		MemberInfo[] defaultMembers = type.GetDefaultMembers();
		if (defaultMembers != null)
		{
			Type type2 = null;
			for (int i = 0; i < defaultMembers.Length; i++)
			{
				if (!(defaultMembers[i] is PropertyInfo))
				{
					continue;
				}
				PropertyInfo propertyInfo2 = (PropertyInfo)defaultMembers[i];
				if (propertyInfo2.CanRead)
				{
					MethodInfo getMethod = propertyInfo2.GetGetMethod();
					ParameterInfo[] parameters = getMethod.GetParameters();
					if (parameters.Length == 1 && parameters[0].ParameterType == typeof(int) && (type2 == null || !propertyInfo2.DeclaringType.IsAssignableFrom(type2)))
					{
						propertyInfo = propertyInfo2;
						type2 = propertyInfo2.DeclaringType;
					}
				}
			}
		}
		if (propertyInfo == null)
		{
			throw new XmlSerializationException(SR.Serialization_NoDefaultAccessors);
		}
		MethodInfo method = type.GetMethod("Add", new Type[1] { propertyInfo.PropertyType });
		if (method == null)
		{
			throw new XmlSerializationException(SR.Serialization_NoAddMethod);
		}
		return propertyInfo.PropertyType;
	}

	private void GetMemberName(XmlAttributes attributes, ref string tagName, ref string ns)
	{
		if (attributes.XmlArray != null)
		{
			if (attributes.XmlArray.ElementName != null && attributes.XmlArray.ElementName != string.Empty)
			{
				tagName = attributes.XmlArray.ElementName;
			}
			if (UseNamespaces && attributes.XmlArray.Namespace != null && attributes.XmlArray.Namespace != string.Empty)
			{
				ns = attributes.XmlArray.Namespace;
			}
		}
		if (attributes.XmlElements.Count > 0)
		{
			if (attributes.XmlElements[0].ElementName != null && attributes.XmlElements[0].ElementName != string.Empty)
			{
				tagName = attributes.XmlElements[0].ElementName;
			}
			if (UseNamespaces && attributes.XmlElements[0].Namespace != null && attributes.XmlElements[0].Namespace != string.Empty)
			{
				ns = attributes.XmlElements[0].Namespace;
			}
		}
	}

	public bool IsKnownType(Type type)
	{
		return includedTypes.ContainsKey(type.Name);
	}

	public void IncludeType(Type type)
	{
		if (includedTypes.ContainsKey(type.Name))
		{
			return;
		}
		includedTypes.Add(type.Name, type);
		object[] customAttributes = type.GetCustomAttributes(typeof(XmlIncludeAttribute), inherit: true);
		object[] array = customAttributes;
		for (int i = 0; i < array.Length; i++)
		{
			XmlIncludeAttribute xmlIncludeAttribute = (XmlIncludeAttribute)array[i];
			if (!includedTypes.ContainsKey(xmlIncludeAttribute.Type.Name))
			{
				IncludeType(xmlIncludeAttribute.Type);
			}
		}
	}

	private MemberMapping ImportMemberMapping(MemberInfo field, ref string tagName, ref string ns)
	{
		XmlAttributes xmlAttributes = attributesOverrides[field.DeclaringType, field.Name];
		if (xmlAttributes == null)
		{
			xmlAttributes = new XmlAttributes(field);
		}
		if (xmlAttributes.XmlIgnore)
		{
			return null;
		}
		GetMemberName(xmlAttributes, ref tagName, ref ns);
		MemberMapping memberMapping = ((!(field is FieldInfo)) ? new ReflectionFieldMapping(tagName, ns, (PropertyInfo)field) : new ReflectionFieldMapping(tagName, ns, (FieldInfo)field));
		memberMapping.XmlAttributes = xmlAttributes;
		return memberMapping;
	}

	private void ImportMemberField(StructMapping mapping, MemberInfo field)
	{
		string tagName = field.Name;
		string ns = string.Empty;
		MemberMapping memberMapping = ImportMemberMapping(field, ref tagName, ref ns);
		if (memberMapping != null)
		{
			mapping.AddMember(tagName, ns, memberMapping);
		}
	}

	private void ImportTypeMembers(StructMapping mapping, Type type)
	{
		if (type.BaseType != null)
		{
			ImportTypeMembers(mapping, type.BaseType);
		}
		FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		FieldInfo[] array = fields;
		foreach (FieldInfo field in array)
		{
			ImportMemberField(mapping, field);
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(type);
		PropertyInfo[] properties2 = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
		PropertyInfo[] properties3 = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.NonPublic);
		List<PropertyInfo> list = new List<PropertyInfo>();
		SortedDictionary<int, PropertyInfo> sortedDictionary = null;
		lock (typePropOrderCache)
		{
			if (!typePropOrderCache.ContainsKey(type))
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
				PropertyInfo[] array2 = properties2;
				foreach (PropertyInfo propertyInfo in array2)
				{
					object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(PropertyOrderAttribute), inherit: false);
					PropertyOrderAttribute propertyOrderAttribute = ((customAttributes.Length > 0) ? ((PropertyOrderAttribute)customAttributes[0]) : null);
					if (propertyOrderAttribute != null)
					{
						dictionary.Add(propertyInfo.Name, propertyOrderAttribute.Order);
					}
				}
				typePropOrderCache.Add(type, dictionary);
			}
			PropertyInfo[] array3 = properties2;
			foreach (PropertyInfo propertyInfo2 in array3)
			{
				int value = 0;
				if (typePropOrderCache[type].TryGetValue(propertyInfo2.Name, out value))
				{
					if (sortedDictionary == null)
					{
						sortedDictionary = new SortedDictionary<int, PropertyInfo>();
					}
					sortedDictionary.Add(value, propertyInfo2);
				}
				else
				{
					list.Add(propertyInfo2);
				}
			}
		}
		if (sortedDictionary != null)
		{
			list.InsertRange(0, sortedDictionary.Values);
		}
		PropertyInfo[] array4 = properties3;
		foreach (PropertyInfo propertyInfo3 in array4)
		{
			if (propertyInfo3.GetCustomAttributes(typeof(XmlIgnoreOnReadAttribute), inherit: false).Length != 0)
			{
				list.Add(propertyInfo3);
			}
		}
		foreach (PropertyInfo item in list)
		{
			if (item.CanRead)
			{
				PropertyDescriptor propertyDescriptor = properties[item.Name];
				if (propertyDescriptor == null || (item.CanWrite && propertyDescriptor.IsReadOnly))
				{
					ImportMemberField(mapping, item);
				}
				else
				{
					ImportPropertyDescriptor(mapping, propertyDescriptor);
				}
			}
		}
	}

	private void ImportPropertyDescriptor(StructMapping mapping, PropertyDescriptor prop)
	{
		ImportPropertyDescriptor(mapping, prop, null);
	}

	private void ImportPropertyDescriptor(StructMapping mapping, PropertyDescriptor prop, FieldInfo realField)
	{
		Type componentType = prop.ComponentType;
		XmlAttributes xmlAttributes = attributesOverrides[componentType, prop.Name];
		if (xmlAttributes == null)
		{
			xmlAttributes = new XmlAttributes();
			AttributeCollection attributes = prop.Attributes;
			foreach (object item in attributes)
			{
				if (item.GetType() == typeof(XmlIgnoreAttribute))
				{
					xmlAttributes.XmlIgnore = true;
				}
				if (item.GetType() == typeof(DefaultValueAttribute))
				{
					xmlAttributes.XmlDefaultValue = ((DefaultValueAttribute)item).Value;
				}
				if (item.GetType() == typeof(XmlElementAttribute))
				{
					xmlAttributes.XmlElements.Add((XmlElementAttribute)item);
				}
				if (item.GetType() == typeof(XmlArrayAttribute))
				{
					xmlAttributes.XmlArray = (XmlArrayAttribute)item;
				}
				if (item.GetType() == typeof(XmlArrayItemAttribute))
				{
					XmlArrayItemAttribute xmlArrayItemAttribute = (XmlArrayItemAttribute)item;
					if (xmlArrayItemAttribute.Type != null)
					{
						IncludeType(xmlArrayItemAttribute.Type);
					}
					xmlAttributes.XmlArrayItems.Add(xmlArrayItemAttribute);
				}
			}
			if (prop.SerializationVisibility == DesignerSerializationVisibility.Hidden)
			{
				_ = xmlAttributes.XmlIgnore;
			}
		}
		if (!xmlAttributes.XmlIgnore)
		{
			string tagName = prop.Name;
			string ns = string.Empty;
			if (UseNamespaces && prop.DesignTimeOnly)
			{
				ns = "http://schemas.microsoft.com/DataWarehouse/Designer/1.0";
			}
			GetMemberName(xmlAttributes, ref tagName, ref ns);
			MemberMapping memberMapping = null;
			memberMapping = ((realField == null) ? ((MemberMapping)new PropertyMapping(tagName, ns, prop)) : ((MemberMapping)new ReflectionFieldMapping(tagName, ns, realField)));
			memberMapping.XmlAttributes = xmlAttributes;
			mapping.AddMember(tagName, ns, memberMapping);
		}
	}

	private void ImportDesignMembers(StructMapping mapping, object obj, bool includeRuntimeProperties, bool includeDesignTimeProperties)
	{
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
		foreach (PropertyDescriptor item in properties)
		{
			if (item.DesignTimeOnly)
			{
				ImportPropertyDescriptor(mapping, item);
			}
		}
	}

	private StructMapping ImportStructMapping(Type objBaseType, object obj, bool isRoot)
	{
		StructMapping structMapping = new StructMapping();
		Type type = obj.GetType();
		if (objBaseType == null)
		{
			objBaseType = type;
		}
		IncludeType(type);
		object[] customAttributes = obj.GetType().GetCustomAttributes(typeof(XmlElementAttribute), inherit: true);
		if (customAttributes.Length != 0)
		{
			AssignStringIfNotEmpty(ref structMapping.Namespace, ((XmlElementAttribute)customAttributes[0]).Namespace);
			AssignStringIfNotEmpty(ref structMapping.ElementName, ((XmlElementAttribute)customAttributes[0]).ElementName);
		}
		object[] customAttributes2 = obj.GetType().GetCustomAttributes(typeof(XmlRootAttribute), inherit: true);
		if (customAttributes2.Length != 0)
		{
			AssignStringIfNotEmpty(ref structMapping.Namespace, ((XmlRootAttribute)customAttributes2[0]).Namespace);
			AssignStringIfNotEmpty(ref structMapping.ElementName, ((XmlRootAttribute)customAttributes2[0]).ElementName);
		}
		if (structMapping.Namespace == null)
		{
			structMapping.Namespace = string.Empty;
		}
		if (structMapping.ElementName == null)
		{
			structMapping.ElementName = objBaseType.Name;
		}
		bool flag = IncludeRuntimeProperties || !isRoot;
		bool includeDesignTimeProperties = IncludeDesignTimeProperties;
		if (flag)
		{
			ImportTypeMembers(structMapping, type);
		}
		if (includeDesignTimeProperties)
		{
			ImportDesignMembers(structMapping, obj, flag, includeDesignTimeProperties);
		}
		return structMapping;
	}

	private static void TestAndAssignString(ref string dest, string src)
	{
		if (src != null && src != string.Empty)
		{
			dest = src;
		}
	}
}
