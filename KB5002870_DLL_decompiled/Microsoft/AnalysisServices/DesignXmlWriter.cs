using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Reflection;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

internal sealed class DesignXmlWriter
{
	private XmlAttributeOverrides attributesOverrides;

	private DesignXmlSerializerOptions serializationOptions;

	private bool includeForeignComponents;

	private bool includeDesignTimeProperties;

	private bool includeSiteName;

	private bool noStartDoc;

	private bool useNamespaces;

	private TypeMapper mapper;

	private XmlWriter writer;

	private IContainer ourContainer;

	private bool isRootWritten;

	private int tempNamespacePrefix;

	private object userSerializationOptions;

	public DesignXmlWriter(XmlAttributeOverrides attributesOverrides, DesignXmlSerializerOptions options, object userSerializationOptions)
	{
		this.attributesOverrides = attributesOverrides;
		serializationOptions = options;
		mapper = new TypeMapper(attributesOverrides, options, userSerializationOptions);
		this.userSerializationOptions = userSerializationOptions;
		noStartDoc = (options & DesignXmlSerializerOptions.DontWriteStartDocument) == DesignXmlSerializerOptions.DontWriteStartDocument;
		includeForeignComponents = (options & DesignXmlSerializerOptions.IncludeForeignComponent) == DesignXmlSerializerOptions.IncludeForeignComponent;
		includeDesignTimeProperties = (serializationOptions & DesignXmlSerializerOptions.IgnoreDesignTimeProperties) == 0;
		includeSiteName = includeDesignTimeProperties && (serializationOptions & DesignXmlSerializerOptions.DontWriteSiteName) == 0;
		useNamespaces = (options & DesignXmlSerializerOptions.DoNotUseNamespaces) == 0;
	}

	public string GetRealNamespace(string ns)
	{
		if (!useNamespaces)
		{
			return null;
		}
		return ns;
	}

	public void SerializeComponent(XmlWriter writer, Type rootType, object root)
	{
		this.writer = writer;
		isRootWritten = false;
		tempNamespacePrefix = 1;
		if (root is IComponent component)
		{
			ourContainer = ((component.Site != null) ? component.Site.Container : null);
		}
		if (!noStartDoc)
		{
			writer.WriteStartDocument();
		}
		WriteObject(rootType, root, null, null, isRoot: true);
		if (!noStartDoc)
		{
			writer.WriteEndDocument();
		}
		if (!noStartDoc)
		{
			writer.Close();
		}
		else
		{
			writer.Flush();
		}
		ourContainer = null;
	}

	private void WriteNilElement(string name, string ns)
	{
		WriteStartElement(name, ns);
		writer.WriteAttributeString("nil", GetRealNamespace("http://www.w3.org/2001/XMLSchema-instance"), "true");
		writer.WriteEndElement();
	}

	private string GetQualifiedName(string name, string ns)
	{
		if (string.IsNullOrEmpty(ns))
		{
			return name;
		}
		string text = writer.LookupPrefix(ns);
		if (text == null)
		{
			text = "q" + (++tempNamespacePrefix).ToString(CultureInfo.InvariantCulture);
			if (useNamespaces)
			{
				writer.WriteAttributeString("xmlns", text, null, ns);
			}
		}
		else if (text.Length == 0)
		{
			return name;
		}
		return text + ":" + name;
	}

	private void WriteXsiType(string name, string ns)
	{
		writer.WriteAttributeString("type", GetRealNamespace("http://www.w3.org/2001/XMLSchema-instance"), GetQualifiedName(name, ns));
	}

	private void WriteXsdType(Type type)
	{
		if (type.IsPrimitive || type == typeof(string) || type == typeof(DateTime))
		{
			string text = null;
			switch (Type.GetTypeCode(type))
			{
			case TypeCode.String:
				text = "string";
				break;
			case TypeCode.Boolean:
				text = "boolean";
				break;
			case TypeCode.Decimal:
				text = "decimal";
				break;
			case TypeCode.Byte:
				text = "byte";
				break;
			case TypeCode.Int16:
				text = "short";
				break;
			case TypeCode.UInt16:
				text = "unsignedShort";
				break;
			case TypeCode.Int32:
				text = "int";
				break;
			case TypeCode.UInt32:
				text = "unsignedInt";
				break;
			case TypeCode.Int64:
				text = "long";
				break;
			case TypeCode.UInt64:
				text = "unsignedLong";
				break;
			case TypeCode.Double:
				text = "double";
				break;
			case TypeCode.Single:
				text = "float";
				break;
			case TypeCode.DateTime:
				text = "dateTime";
				break;
			}
			if (text != null)
			{
				WriteXsiType(text, "http://www.w3.org/2001/XMLSchema");
			}
		}
		else if (type.IsEnum && !mapper.IsKnownType(type))
		{
			WriteXsiType("int", "http://www.w3.org/2001/XMLSchema");
		}
		else
		{
			XmlTypeAttribute[] array = (XmlTypeAttribute[])type.GetCustomAttributes(typeof(XmlTypeAttribute), inherit: false);
			string ns = ((array.Length > 0) ? array[0].Namespace : null);
			writer.WriteAttributeString("type", GetRealNamespace("http://www.w3.org/2001/XMLSchema-instance"), GetQualifiedName(type.Name, ns));
		}
	}

	private bool ShouldBeSerialized(object obj)
	{
		if (!isRootWritten)
		{
			return true;
		}
		if (obj == null)
		{
			return false;
		}
		return true;
	}

	private void WriteObject(Type objType, object obj, string name, string ns, bool isRoot)
	{
		if ((!includeForeignComponents && obj is IComponent { Site: not null } component && component.Site.Container != ourContainer) || obj == null)
		{
			return;
		}
		CallBeginSerializationCallback(obj);
		if (ShouldBeSerialized(obj))
		{
			bool needTypeSpecs = objType != obj.GetType();
			TypeMapping typeModel = mapper.GetTypeModel(objType, obj, isRoot);
			if (name == null)
			{
				name = typeModel.ElementName;
			}
			if (ns == null)
			{
				ns = typeModel.Namespace;
			}
			if (typeModel is PrimitiveMapping)
			{
				WritePrimitive(typeModel, obj, name, ns, needTypeSpecs);
			}
			else if (typeModel is ArrayMapping)
			{
				WriteArray(obj, name, ns, (ArrayMapping)typeModel);
			}
			else if (typeModel is SpecialMapping)
			{
				WriteSpecialMapping(obj, name, ns);
			}
			else if (typeModel is StructMapping)
			{
				WriteStructure(obj, name, ns, (StructMapping)typeModel, needTypeSpecs);
			}
		}
	}

	private void SetDataSetObjectName(IContainer container, IComponent comp, PropertyCollection props)
	{
		ISite site = comp.Site;
		if (site == null && container != null)
		{
			container.Add(comp);
			site = comp.Site;
		}
		string text = site?.Name;
		if (text != null && text.Length != 0)
		{
			props["design-time-name"] = text;
		}
		else
		{
			props.Remove("design-time-name");
		}
	}

	private void WriteSpecialContent(object obj)
	{
		if (obj is IXmlSerializable xmlSerializable)
		{
			if (obj is DataSet dataSet)
			{
				SetDataSetObjectName(ourContainer, dataSet, dataSet.ExtendedProperties);
				foreach (DataTable table in dataSet.Tables)
				{
					SetDataSetObjectName(ourContainer, table, table.ExtendedProperties);
					foreach (DataColumn column in table.Columns)
					{
						SetDataSetObjectName(ourContainer, column, column.ExtendedProperties);
					}
				}
				dataSet.WriteXmlSchema(writer);
				dataSet.WriteXml(writer, XmlWriteMode.IgnoreSchema);
			}
			else
			{
				xmlSerializable.WriteXml(writer);
			}
		}
		else if (obj is XmlNode xmlNode)
		{
			xmlNode.WriteTo(writer);
		}
	}

	private void WriteSpecialMapping(object obj, string name, string ns)
	{
		WriteStartElement(name, ns);
		WriteSpecialContent(obj);
		writer.WriteEndElement();
	}

	private void WritePrimitiveContent(TypeMapping mapping, object obj)
	{
		Type type = obj.GetType();
		string text = null;
		if (!type.IsEnum)
		{
			text = Type.GetTypeCode(type) switch
			{
				TypeCode.String => (string)obj, 
				TypeCode.DateTime => XmlConvert.ToString((DateTime)obj, XmlDateTimeSerializationMode.Utc), 
				TypeCode.Boolean => XmlConvert.ToString((bool)obj), 
				TypeCode.Decimal => XmlConvert.ToString((decimal)obj), 
				TypeCode.Char => XmlConvert.ToString((char)obj), 
				TypeCode.SByte => XmlConvert.ToString((sbyte)obj), 
				TypeCode.Byte => XmlConvert.ToString((byte)obj), 
				TypeCode.Int16 => XmlConvert.ToString((short)obj), 
				TypeCode.UInt16 => XmlConvert.ToString((ushort)obj), 
				TypeCode.Int32 => XmlConvert.ToString((int)obj), 
				TypeCode.UInt32 => XmlConvert.ToString((uint)obj), 
				TypeCode.Int64 => XmlConvert.ToString((long)obj), 
				TypeCode.UInt64 => XmlConvert.ToString((ulong)obj), 
				TypeCode.Double => XmlConvert.ToString((double)obj), 
				TypeCode.Single => XmlConvert.ToString((float)obj), 
				TypeCode.Object => (type != typeof(TimeSpan)) ? obj.ToString() : XmlConvert.ToString((TimeSpan)obj), 
				_ => obj.ToString(), 
			};
		}
		else
		{
			text = ((!mapper.IsKnownType(type)) ? XmlConvert.ToString((int)obj) : obj.ToString());
			string namespaceFromEnumValue = GetNamespaceFromEnumValue(type, text);
			if (!string.IsNullOrEmpty(namespaceFromEnumValue))
			{
				string text2 = writer.LookupPrefix(namespaceFromEnumValue);
				writer.WriteAttributeString("valuens", string.IsNullOrEmpty(text2) ? namespaceFromEnumValue : text2);
			}
		}
		if (mapping.DataType == "NMTOKEN")
		{
			text = XmlConvert.EncodeNmToken(text);
		}
		else if (mapping.DataType == "NCName")
		{
			text = XmlConvert.EncodeLocalName(text);
		}
		writer.WriteString(text);
	}

	private void WritePrimitive(TypeMapping mapping, object obj, string name, string ns, bool needTypeSpecs)
	{
		WriteStartElement(name, ns);
		if (needTypeSpecs)
		{
			WriteXsdType(obj.GetType());
		}
		WritePrimitiveContent(mapping, obj);
		writer.WriteEndElement();
	}

	private void WriteArrayContent(object array, ArrayMapping mapping, string ns)
	{
		foreach (object item in (IEnumerable)array)
		{
			if (item != null)
			{
				WriteObject(mapping.MemberType, item, mapping.MemberName, ns, isRoot: false);
			}
			else if (mapping.IsMemberNullable)
			{
				WriteNilElement(mapping.MemberName, mapping.MemberNamespace);
			}
		}
	}

	private bool HasSerializableArrayContent(ArrayMapping mapping, object array)
	{
		if (array is ICollection && ((ICollection)array).Count == 0)
		{
			return false;
		}
		foreach (object item in (IEnumerable)array)
		{
			if ((mapping.IsMemberNullable && item == null) || ShouldBeSerialized(item))
			{
				return true;
			}
		}
		return false;
	}

	private void WriteArray(object array, string name, string ns, ArrayMapping mapping)
	{
		if (!isRootWritten || (HasSerializableArrayContent(mapping, array) && ShouldBeSerialized(array)))
		{
			WriteStartElement(name, ns);
			WriteArrayContent(array, mapping, ns);
			writer.WriteEndElement();
		}
	}

	private void WriteMember(object obj, MemberMapping memberMapping, string name, string ns)
	{
		object xmlDefaultValue = memberMapping.XmlAttributes.XmlDefaultValue;
		if ((xmlDefaultValue == null && obj == null) || (xmlDefaultValue != null && xmlDefaultValue.Equals(obj)))
		{
			return;
		}
		if (name == null)
		{
			name = obj.GetType().Name;
		}
		if (ns == null)
		{
			ns = string.Empty;
		}
		if (obj == null)
		{
			if (memberMapping.XmlAttributes.XmlArray != null)
			{
				if (memberMapping.XmlAttributes.XmlArray.IsNullable)
				{
					WriteNilElement(name, ns);
				}
			}
			else if (memberMapping.XmlAttributes.XmlElements.Count > 0)
			{
				if (memberMapping.XmlAttributes.XmlElements[0].IsNullable)
				{
					WriteNilElement(name, ns);
				}
			}
			else
			{
				WriteNilElement(name, ns);
			}
			return;
		}
		CallBeginSerializationCallback(obj);
		TypeMapping typeModel = mapper.GetTypeModel(memberMapping, obj);
		if ((!(typeModel is ArrayMapping) || HasSerializableArrayContent((ArrayMapping)typeModel, obj)) && ShouldBeSerialized(obj))
		{
			WriteStartElement(name, ns);
			Type type = obj.GetType();
			if (type != memberMapping.MemberType && typeof(XmlNode) != memberMapping.MemberType)
			{
				WriteXsdType(type);
			}
			if (typeModel is PrimitiveMapping)
			{
				WritePrimitiveContent(typeModel, obj);
			}
			else if (typeModel is ArrayMapping)
			{
				WriteArrayContent(obj, (ArrayMapping)typeModel, ns);
			}
			else if (typeModel is SpecialMapping)
			{
				WriteSpecialContent(obj);
			}
			else if (typeModel is StructMapping)
			{
				WriteStructureContent(obj, (StructMapping)typeModel, ns);
			}
			writer.WriteEndElement();
		}
	}

	private void WriteStructureContent(object obj, StructMapping mapping, string ns)
	{
		if (obj is IComponent component && includeSiteName && ourContainer != null)
		{
			ISite site = component.Site;
			if (component.Site == null)
			{
				ourContainer.Add(component);
				site = component.Site;
			}
			string name = site.Name;
			if (name != null && name.Length != 0)
			{
				writer.WriteAttributeString("design-time-name", GetRealNamespace("http://schemas.microsoft.com/DataWarehouse/Designer/1.0"), name);
			}
		}
		foreach (MemberMapping member in mapping.Members)
		{
			WriteMember(member.GetValue(obj), member, member.MemberName, GetRealNamespace((member.MemberNamespace != string.Empty) ? member.MemberNamespace : ns));
		}
	}

	private void WriteStartElement(string name, string ns)
	{
		if (!isRootWritten)
		{
			writer.WriteStartElement(name, GetRealNamespace(ns));
			if (useNamespaces)
			{
				writer.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
				writer.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
				writer.WriteAttributeString("xmlns", "ddl2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2");
				writer.WriteAttributeString("xmlns", "ddl2_2", null, "http://schemas.microsoft.com/analysisservices/2003/engine/2/2");
				writer.WriteAttributeString("xmlns", "ddl100_100", null, "http://schemas.microsoft.com/analysisservices/2008/engine/100/100");
				writer.WriteAttributeString("xmlns", "ddl200", null, "http://schemas.microsoft.com/analysisservices/2010/engine/200");
				writer.WriteAttributeString("xmlns", "ddl200_200", null, "http://schemas.microsoft.com/analysisservices/2010/engine/200/200");
				writer.WriteAttributeString("xmlns", "ddl300", null, "http://schemas.microsoft.com/analysisservices/2011/engine/300");
				writer.WriteAttributeString("xmlns", "ddl300_300", null, "http://schemas.microsoft.com/analysisservices/2011/engine/300/300");
				writer.WriteAttributeString("xmlns", "ddl400", null, "http://schemas.microsoft.com/analysisservices/2012/engine/400");
				writer.WriteAttributeString("xmlns", "ddl400_400", null, "http://schemas.microsoft.com/analysisservices/2012/engine/400/400");
				writer.WriteAttributeString("xmlns", "ddl500", null, "http://schemas.microsoft.com/analysisservices/2013/engine/500");
				writer.WriteAttributeString("xmlns", "ddl500_500", null, "http://schemas.microsoft.com/analysisservices/2013/engine/500/500");
				if (includeDesignTimeProperties)
				{
					writer.WriteAttributeString("xmlns", "dwd", null, "http://schemas.microsoft.com/DataWarehouse/Designer/1.0");
				}
			}
			isRootWritten = true;
		}
		else
		{
			writer.WriteStartElement(name, GetRealNamespace(ns));
		}
	}

	private void WriteStructure(object obj, string name, string ns, StructMapping mapping, bool needTypeSpecs)
	{
		if (obj != null)
		{
			if (mapping.Namespace != null && mapping.Namespace.Length > 0)
			{
				ns = mapping.Namespace;
			}
			WriteStartElement(name, ns);
			if (needTypeSpecs)
			{
				WriteXsdType(obj.GetType());
			}
			WriteStructureContent(obj, mapping, ns);
			writer.WriteEndElement();
		}
	}

	private string GetNamespaceFromEnumValue(Type t, string value)
	{
		FieldInfo field = t.GetField(value);
		if (field != null)
		{
			XmlElementAttribute[] array = (XmlElementAttribute[])field.GetCustomAttributes(typeof(XmlElementAttribute), inherit: false);
			if (array != null && array.Length > 0)
			{
				return array[0].Namespace;
			}
		}
		return null;
	}

	private void CallBeginSerializationCallback(object obj)
	{
	}
}
