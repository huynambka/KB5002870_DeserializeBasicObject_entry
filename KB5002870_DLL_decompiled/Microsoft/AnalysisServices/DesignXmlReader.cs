using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Serialization;
using System.Data;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

internal sealed class DesignXmlReader
{
	private const string XmlaExceptionElement = "Exception";

	private const string XmlaExceptionNamespace = "urn:schemas-microsoft-com:xml-analysis:exception";

	private XmlAttributeOverrides attributesOverrides;

	private bool dontForceSiteName;

	private TypeMapper mapper;

	private IDesignerSerializationManager manager;

	private XmlReader reader;

	private ArrayList deserializationCallbackList = new ArrayList();

	public DesignXmlReader(XmlAttributeOverrides attributesOverrides, DesignXmlSerializerOptions options, bool dontForceSiteName)
	{
		this.attributesOverrides = attributesOverrides;
		this.dontForceSiteName = dontForceSiteName;
		mapper = new TypeMapper(attributesOverrides, options, null);
	}

	public DesignXmlReader(XmlAttributeOverrides attributesOverrides, bool dontForceSiteName)
		: this(attributesOverrides, DesignXmlSerializerOptions.Default, dontForceSiteName)
	{
	}

	public object DeserializeComponent(IDesignerSerializationManager manager, XmlReader reader, Type root)
	{
		this.manager = manager;
		this.reader = reader;
		deserializationCallbackList.Clear();
		object result = ReadRoot(root);
		this.manager = null;
		CallOnDeserialization();
		return result;
	}

	private void CallOnDeserialization()
	{
		for (int num = deserializationCallbackList.Count - 1; num >= 0; num--)
		{
			object obj = deserializationCallbackList[num];
			((IDeserializationCallback)obj).OnDeserialization(null);
		}
		deserializationCallbackList.Clear();
	}

	private object ReadRoot(Type type)
	{
		CheckForXmlaException();
		object[] customAttributes = type.GetCustomAttributes(typeof(XmlRootAttribute), inherit: true);
		if (customAttributes.Length != 0)
		{
			XmlRootAttribute xmlRootAttribute = (XmlRootAttribute)customAttributes[0];
			string text = xmlRootAttribute.ElementName;
			string text2 = xmlRootAttribute.Namespace;
			if (text == null || text.Length == 0)
			{
				text = type.Name;
			}
			if ((text2 == null || text2.Length == 0) ? (!reader.IsStartElement(text)) : (!reader.IsStartElement(text, text2)))
			{
				throw CreateXmlSerializationException(SR.Deserialization_UnexpectedRoot(reader.Name, reader.NamespaceURI, type.FullName), null);
			}
		}
		try
		{
			return ReadObject(type, null);
		}
		catch (IOException)
		{
			throw;
		}
		catch (Exception innerException)
		{
			if (innerException is TargetInvocationException && innerException.InnerException != null)
			{
				innerException = innerException.InnerException;
			}
			string message;
			if (innerException is TargetInvocationException)
			{
				MethodBase targetSite = ((TargetInvocationException)innerException).TargetSite;
				string methodName = ((targetSite != null) ? (targetSite.DeclaringType.Name + "." + targetSite.Name) : null);
				message = SR.Deserialization_FailedInMethod(methodName);
			}
			else
			{
				message = SR.Deserialization_Failed(innerException.Message);
			}
			throw CreateXmlSerializationException(message, innerException);
		}
	}

	private object ReadObject(Type proposedType, MemberMapping mm)
	{
		XmlAttributes attributes = mm?.XmlAttributes;
		Type type = proposedType;
		mapper.IncludeType(proposedType);
		string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
		if (attribute == "true")
		{
			return ReadNil();
		}
		string attribute2 = reader.GetAttribute("type", "http://www.w3.org/2001/XMLSchema-instance");
		if (attribute2 != null)
		{
			Type includedType = mapper.GetIncludedType(attribute2, reader);
			if (includedType == null)
			{
				throw new XmlSerializationException(SR.Serialization_UnexpectedType(attribute2));
			}
			if (!proposedType.IsAssignableFrom(includedType))
			{
				throw new XmlSerializationException(SR.Serialization_InvalidType(attribute2));
			}
			type = includedType;
		}
		else if (type == typeof(object))
		{
			type = typeof(string);
		}
		if (IsPrimitiveType(type))
		{
			return ReadPrimitive(type, attributes);
		}
		if (typeof(XmlNode).IsAssignableFrom(type))
		{
			return ReadXmlNode();
		}
		return ReadClassObject(type, mm);
	}

	private object ReadNil()
	{
		reader.Skip();
		return null;
	}

	private object ReadObjectContent(object value, Type type)
	{
		TypeMapping typeModel = mapper.GetTypeModel(type, value);
		return ReadObjectContent(value, type, typeModel);
	}

	private object ReadObjectContent(object value, Type type, TypeMapping mapping)
	{
		CheckForXmlaException();
		if (mapping is ArrayMapping)
		{
			ReadArrayContent(value, (ArrayMapping)mapping);
		}
		else if (mapping is StructMapping)
		{
			ReadStructContent(value, (StructMapping)mapping);
		}
		else
		{
			if (!(mapping is SpecialMapping))
			{
				throw new InvalidOperationException(SR.Serialization_UnexpectedMapping);
			}
			ReadSpecialContent(value);
		}
		return value;
	}

	private object ReadObject(MemberMapping mapping)
	{
		return ReadObject(mapping.MemberType, mapping);
	}

	private object ReadPrimitive(Type type, XmlAttributes attributes)
	{
		reader.MoveToContent();
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return null;
		}
		object obj = null;
		string text = null;
		if (attributes != null && attributes.XmlElements != null && attributes.XmlElements.Count > 0)
		{
			text = attributes.XmlElements[0].DataType;
		}
		reader.ReadStartElement();
		string text2 = string.Empty;
		if (reader.MoveToContent() == XmlNodeType.Text)
		{
			text2 = reader.Value;
			reader.Skip();
		}
		CheckForXmlaException();
		reader.ReadEndElement();
		if (text == "NMTOKEN")
		{
			text2 = XmlConvert.DecodeName(text2);
		}
		else if (text == "NCName")
		{
			text2 = XmlConvert.DecodeName(text2);
		}
		if (type.IsPrimitive || type == typeof(string))
		{
			return Type.GetTypeCode(type) switch
			{
				TypeCode.String => text2, 
				TypeCode.Boolean => XmlConvert.ToBoolean(text2), 
				TypeCode.Decimal => XmlConvert.ToDecimal(text2), 
				TypeCode.Char => XmlConvert.ToChar(text2), 
				TypeCode.SByte => XmlConvert.ToSByte(text2), 
				TypeCode.Byte => XmlConvert.ToByte(text2), 
				TypeCode.Int16 => XmlConvert.ToInt16(text2), 
				TypeCode.UInt16 => XmlConvert.ToUInt16(text2), 
				TypeCode.Int32 => XmlConvert.ToInt32(text2), 
				TypeCode.UInt32 => XmlConvert.ToUInt32(text2), 
				TypeCode.Int64 => XmlConvert.ToInt64(text2), 
				TypeCode.UInt64 => XmlConvert.ToUInt64(text2), 
				TypeCode.Double => XmlConvert.ToDouble(text2), 
				TypeCode.Single => XmlConvert.ToSingle(text2), 
				_ => throw new XmlSerializationException(SR.Serialization_UnexpectedPrimitive), 
			};
		}
		if (type.IsEnum)
		{
			return Enum.Parse(type, text2, ignoreCase: true);
		}
		if (type == typeof(Guid))
		{
			return XmlConvert.ToGuid(text2);
		}
		if (type == typeof(DateTime))
		{
			return XmlConvert.ToDateTime(text2, XmlDateTimeSerializationMode.Utc).ToLocalTime();
		}
		if (type == typeof(TimeSpan))
		{
			return XmlConvert.ToTimeSpan(text2);
		}
		throw new XmlSerializationException(SR.Serialization_UnexpectedPrimitive);
	}

	private object ReadClassObject(Type type, MemberMapping mm)
	{
		object obj;
		if (typeof(IComponent).IsAssignableFrom(type))
		{
			string attribute = reader.GetAttribute("design-time-name", "http://schemas.microsoft.com/DataWarehouse/Designer/1.0");
			obj = CreateInstance(type, attribute);
		}
		else
		{
			obj = CreateInstance(type);
		}
		if (mm != null)
		{
			TypeMapping typeModel = mapper.GetTypeModel(mm, obj);
			return ReadObjectContent(obj, type, typeModel);
		}
		return ReadObjectContent(obj, type);
	}

	private object ReadSpecialContent(object obj)
	{
		IXmlSerializable xmlSerializable = (IXmlSerializable)obj;
		if (xmlSerializable != null)
		{
			DataSet dataSet = obj as DataSet;
			if (dataSet != null)
			{
				dataSet.ReadXml(reader);
			}
			else
			{
				xmlSerializable.ReadXml(reader);
			}
			if (dataSet != null && manager != null)
			{
				string text = (string)dataSet.ExtendedProperties["design-time-name"];
				string name = manager.GetName(dataSet);
				if (text != null && text != name)
				{
					manager.SetName(dataSet, text);
				}
				foreach (DataTable table in dataSet.Tables)
				{
					manager.SetName(table, (string)table.ExtendedProperties["design-time-name"]);
					foreach (DataColumn column in table.Columns)
					{
						manager.SetName(column, (string)column.ExtendedProperties["design-time-name"]);
					}
				}
			}
		}
		return obj;
	}

	private object ReadArrayContent(object array, ArrayMapping mapping)
	{
		IList list = array as IList;
		MethodInfo methodInfo = null;
		if (list == null)
		{
			methodInfo = array.GetType().GetMethod("Add", new Type[1] { mapping.MemberType });
		}
		_ = reader.Name;
		string namespaceURI = reader.NamespaceURI;
		if (reader.IsEmptyElement)
		{
			reader.Skip();
		}
		else
		{
			reader.ReadStartElement();
			CheckForXmlaException();
			string memberName = mapping.MemberName;
			string text = ((mapping.MemberNamespace != null) ? mapping.MemberNamespace : namespaceURI);
			while (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.None)
			{
				if (reader.NodeType == XmlNodeType.Element)
				{
					string localName = reader.LocalName;
					string namespaceURI2 = reader.NamespaceURI;
					if (!(localName == memberName) || !(namespaceURI2 == text))
					{
						throw CreateXmlSerializationException(SR.Serialization_UnexpectedElement(localName, namespaceURI2), null);
					}
					object obj = ReadObject(mapping.MemberType, null);
					if (list != null)
					{
						list.Add(obj);
					}
					else
					{
						methodInfo.Invoke(array, new object[1] { obj });
					}
				}
				else
				{
					reader.Skip();
				}
				reader.MoveToContent();
				CheckForXmlaException();
			}
			reader.ReadEndElement();
		}
		return array;
	}

	private object ReadStructContent(object obj, StructMapping mapping)
	{
		reader.MoveToContent();
		_ = reader.Name;
		string namespaceURI = reader.NamespaceURI;
		if (reader.IsEmptyElement)
		{
			reader.Skip();
		}
		else
		{
			reader.ReadStartElement();
			reader.MoveToContent();
			while (reader.NodeType != XmlNodeType.EndElement && reader.NodeType != XmlNodeType.None)
			{
				CheckForXmlaException();
				string localName = reader.LocalName;
				string namespaceURI2 = reader.NamespaceURI;
				MemberMapping element = mapping.GetElement(localName, (namespaceURI == namespaceURI2) ? string.Empty : namespaceURI2);
				if (element == null)
				{
					element = mapping.GetElement(localName, namespaceURI2);
				}
				if (element == null)
				{
					throw CreateXmlSerializationException(SR.Serialization_UnexpectedElement(localName, namespaceURI2), null);
				}
				if (element.IsReadOnly)
				{
					if (!IsPrimitiveType(element.MemberType))
					{
						object value = element.GetValue(obj);
						if (value != null)
						{
							TypeMapping typeModel = mapper.GetTypeModel(element, value);
							ReadObjectContent(value, element.MemberType, typeModel);
						}
						else
						{
							reader.Skip();
						}
					}
					else
					{
						reader.Skip();
					}
				}
				else
				{
					object obj2 = ReadObject(element);
					if (obj2 != null)
					{
						element.SetValue(obj, obj2);
					}
				}
				reader.MoveToContent();
			}
			reader.ReadEndElement();
		}
		return obj;
	}

	private bool IsPrimitiveType(Type type)
	{
		return TypeMapper.IsPrimitiveType(type);
	}

	private object CreateInstance(Type type)
	{
		return CreateInstance(type, null);
	}

	private object CreateInstance(Type type, string name)
	{
		object obj = null;
		if (manager != null)
		{
			if (name != null && dontForceSiteName && manager.GetInstance(name) != null)
			{
				name = null;
			}
			obj = manager.CreateInstance(type, null, name, addToContainer: true);
		}
		else
		{
			obj = Activator.CreateInstance(type);
		}
		if (obj == null)
		{
			throw new InvalidOperationException(SR.Serialization_InternalError);
		}
		ProcessSerializationCallback(obj);
		return obj;
	}

	private void ProcessSerializationCallback(object obj)
	{
		ProcessSerializationCallback2(obj);
		if (obj is IComponent { Site: { } site } component && site.GetService(typeof(IDesignerHost)) is IDesignerHost designerHost)
		{
			IDesigner designer = designerHost.GetDesigner(component);
			if (designer != null)
			{
				ProcessSerializationCallback2(designer);
			}
		}
	}

	private void ProcessSerializationCallback2(object obj)
	{
		Type type = obj.GetType().GetInterface("IDeserializationStartCallback", ignoreCase: false);
		if (type != null)
		{
			MethodInfo method = type.GetMethod("OnDeserializationBegin");
			if (method != null)
			{
				object[] parameters = new object[1];
				method.Invoke(obj, parameters);
			}
		}
		if (obj is IDeserializationCallback)
		{
			deserializationCallbackList.Add(obj);
		}
	}

	private void CheckForXmlaException()
	{
		if (reader.IsStartElement("Exception", "urn:schemas-microsoft-com:xml-analysis:exception"))
		{
			throw CreateXmlSerializationException(null, null);
		}
	}

	private XmlSerializationException CreateXmlSerializationException(string message, Exception innerException)
	{
		XmlSerializationException ex = new XmlSerializationException(message, innerException);
		if (reader is IXmlLineInfo xmlLineInfo)
		{
			ex.LineNumber = xmlLineInfo.LineNumber;
			ex.LinePosition = xmlLineInfo.LinePosition;
		}
		return ex;
	}

	private XmlNode ReadXmlNode()
	{
		reader.MoveToContent();
		if (reader.IsEmptyElement)
		{
			reader.Skip();
			return null;
		}
		reader.ReadStartElement();
		reader.MoveToContent();
		XmlNodeType nodeType = reader.NodeType;
		XmlNode result = null;
		XmlDocument xmlDocument = new XmlDocument(reader.NameTable);
		switch (nodeType)
		{
		case XmlNodeType.Text:
		{
			string value = reader.Value;
			reader.Skip();
			CheckForXmlaException();
			result = xmlDocument.CreateTextNode(value);
			break;
		}
		case XmlNodeType.Element:
			CheckForXmlaException();
			xmlDocument.LoadXml(reader.ReadOuterXml());
			CheckForXmlaException();
			result = xmlDocument.DocumentElement;
			break;
		}
		reader.ReadEndElement();
		return result;
	}
}
