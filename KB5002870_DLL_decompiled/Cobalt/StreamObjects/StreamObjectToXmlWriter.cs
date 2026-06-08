using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Xml;
using Cobalt.Base;
using Cobalt.Base.IO;

namespace Cobalt.StreamObjects;

internal class StreamObjectToXmlWriter
{
	private XmlWriter _xmlWriter;

	private Dictionary<ArrayGuid, int> _guidAliases;

	private int _nextAlias;

	public void Write(StreamObjectParser parser, XmlWriter xmlWriter)
	{
		_xmlWriter = xmlWriter;
		_guidAliases = new Dictionary<ArrayGuid, int>();
		_nextAlias = 1;
		RecursiveWriter(parser);
	}

	private void RecursiveWriter(StreamObjectParser parser)
	{
		while (parser.MoveNext())
		{
			WriteStreamObjectToXml(parser, closeElement: false);
			StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 0u);
			streamObjectParser.MoveNext();
			RecursiveWriter(streamObjectParser);
			_xmlWriter.WriteEndElement();
		}
	}

	private void WriteStreamObjectToXml(StreamObjectParser parser, bool closeElement)
	{
		if (parser.TryGetCurrent(out var streamObject))
		{
			WriteStreamObjectToXml(streamObject, closeElement);
			return;
		}
		_xmlWriter.WriteStartElement("Unknown");
		if (closeElement)
		{
			_xmlWriter.WriteEndElement();
		}
	}

	private void WriteStreamObjectToXml(StreamObject streamObject, bool closeElement)
	{
		_xmlWriter.WriteStartElement("StreamObject");
		_xmlWriter.WriteAttributeString("ID", string.Format(CultureInfo.InvariantCulture, "{0:X}", new object[1] { streamObject.TheTypeId }));
		_xmlWriter.WriteAttributeString("Name", streamObject.GetType().Name);
		_xmlWriter.WriteStartElement("Items");
		PropertyInfo[] properties = streamObject.GetType().GetProperties();
		foreach (PropertyInfo propertyInfo in properties)
		{
			_xmlWriter.WriteStartElement("Item");
			_xmlWriter.WriteAttributeString("Name", propertyInfo.Name);
			_xmlWriter.WriteAttributeString("Type", propertyInfo.PropertyType.Name);
			object value = propertyInfo.GetValue(streamObject, null);
			if (value is ICollection)
			{
				ICollection collection = (ICollection)value;
				foreach (object item in collection)
				{
					_xmlWriter.WriteStartElement("Element");
					WriteValue(item);
					_xmlWriter.WriteEndElement();
				}
			}
			else if (value is Bytes)
			{
				Bytes bytes = (Bytes)value;
				_xmlWriter.WriteAttributeString("Size", bytes.Length.ToString(CultureInfo.InvariantCulture));
				Utils.DumpBytesToXml(bytes, _xmlWriter, 16);
			}
			else
			{
				WriteValue(value);
			}
			_xmlWriter.WriteEndElement();
		}
		_xmlWriter.WriteEndElement();
		if (closeElement)
		{
			_xmlWriter.WriteEndElement();
		}
	}

	private void WriteValue(object value)
	{
		if (value is Guid guid)
		{
			_xmlWriter.WriteStartElement("Guid");
			_xmlWriter.WriteAttributeString("Value", guid.ToString());
			_xmlWriter.WriteAttributeString("Alias", string.Format(CultureInfo.InvariantCulture, "[G{0}]", new object[1] { GuidAlias(new ArrayGuid(guid)) }));
			_xmlWriter.WriteEndElement();
		}
		else if (value is ArrayGuid guid2)
		{
			_xmlWriter.WriteStartElement("Guid");
			_xmlWriter.WriteAttributeString("Value", guid2.ToString());
			_xmlWriter.WriteAttributeString("Alias", string.Format(CultureInfo.InvariantCulture, "[G{0}]", new object[1] { GuidAlias(guid2) }));
			_xmlWriter.WriteEndElement();
		}
		else if (value is ExtendedGuid)
		{
			WriteExtendedGuid((ExtendedGuid)value);
		}
		else if (value is DataElementId)
		{
			WriteExtendedGuid(((DataElementId)value).Value.AsExtendedGuid);
		}
		else if (value is ObjectId)
		{
			WriteExtendedGuid(((ObjectId)value).Value);
		}
		else if (value is RevisionId)
		{
			WriteExtendedGuid(((RevisionId)value).Value);
		}
		else if (value is CellId)
		{
			WriteExtendedGuid(((CellId)value).Value);
			WriteExtendedGuid(((CellId)value).Context);
		}
		else if (value is SerialNumber serialNumber)
		{
			_xmlWriter.WriteStartElement("SerialNumber");
			_xmlWriter.WriteAttributeString("Value", serialNumber.ToString());
			_xmlWriter.WriteAttributeString("Alias", string.Format(CultureInfo.InvariantCulture, "[G{0},{1}]", new object[2]
			{
				GuidAlias(serialNumber.Guid),
				serialNumber.Sequential
			}));
			_xmlWriter.WriteEndElement();
		}
		else if (value is RootId)
		{
			WriteExtendedGuid(((RootId)value).Value);
		}
		else
		{
			_xmlWriter.WriteValue(value.ToString());
		}
	}

	private void WriteExtendedGuid(ExtendedGuid extendedGuid)
	{
		_xmlWriter.WriteStartElement("ExtendedGuid");
		_xmlWriter.WriteAttributeString("Value", extendedGuid.ToString());
		if (!extendedGuid.IsNil)
		{
			_xmlWriter.WriteAttributeString("Alias", string.Format(CultureInfo.InvariantCulture, "[G{0},{1}]", new object[2]
			{
				GuidAlias(extendedGuid.Guid),
				extendedGuid.Integer
			}));
		}
		else
		{
			_xmlWriter.WriteAttributeString("Alias", "[Null]");
		}
		_xmlWriter.WriteEndElement();
	}

	private int GuidAlias(ArrayGuid guid)
	{
		if (!_guidAliases.TryGetValue(guid, out var value))
		{
			value = checked(_nextAlias++);
			_guidAliases.Add(guid, value);
		}
		return value;
	}
}
