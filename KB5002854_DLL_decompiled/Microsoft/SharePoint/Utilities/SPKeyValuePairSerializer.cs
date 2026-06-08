using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPKeyValuePairSerializer
{
	private static class XmlSerializationTags
	{
		public const string SchemaNamespace = "http://schemas.microsoft.com/sharepoint/";

		public const string EntriesNode = "entries";

		public const string EntryNode = "entry";

		public const string KeyAttribute = "name";

		public const string TypeAttribute = "type";

		public const string NilAttribute = "nil";

		public const string NullType = "null";

		public const string LongType = "long";

		public const string ULongType = "unsignedLong";

		public const string IntType = "int";

		public const string UIntType = "unsignedInt";

		public const string ShortType = "short";

		public const string UShortType = "unsignedShort";

		public const string ByteType = "byte";

		public const string BoolType = "boolean";

		public const string StringType = "string";

		public const string GuidType = "guid";

		public const string DateTimeType = "sp-dateTime";

		public const string DoubleType = "double";
	}

	public static void Serialize(XmlWriter writer, IEnumerable<KeyValuePair<string, object>> entries)
	{
		Serialize(writer, entries, includeNamespace: false);
	}

	public static void Serialize(XmlWriter writer, IEnumerable<KeyValuePair<string, object>> entries, bool includeNamespace)
	{
		if (writer == null)
		{
			throw new ArgumentNullException("writer");
		}
		if (entries == null)
		{
			return;
		}
		try
		{
			if (includeNamespace)
			{
				writer.WriteStartElement("entries", "http://schemas.microsoft.com/sharepoint/");
			}
			else
			{
				writer.WriteStartElement("entries");
			}
			foreach (KeyValuePair<string, object> entry in entries)
			{
				SerializeEntry(writer, entry.Key, entry.Value);
			}
			writer.WriteEndElement();
			writer.Flush();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2020435312u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unexpected exception occurred while serializing entries in '{0}'.\r\n{1}", (entries == null) ? "(null)" : entries.GetType().ToString(), ex.ToString());
			throw;
		}
	}

	public static IEnumerable<KeyValuePair<string, object>> Deserialize(XmlReader reader)
	{
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		while (reader.Read())
		{
			XmlNodeType nodeType = reader.NodeType;
			if (nodeType == XmlNodeType.Element && string.Compare(reader.Name, "entry", StringComparison.Ordinal) == 0)
			{
				string entryKey = reader.GetAttribute("name");
				string entryNil = reader.GetAttribute("nil");
				string entryType = reader.GetAttribute("type");
				if (entryNil != null)
				{
					entryType = "null";
				}
				if (entryKey != null)
				{
					yield return new KeyValuePair<string, object>(entryKey, DeserializeEntry(reader, entryType));
				}
			}
		}
	}

	private static void SerializeEntry(XmlWriter writer, string key, object value)
	{
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		writer.WriteStartElement("entry");
		writer.WriteAttributeString("name", key);
		if (value != null)
		{
			GetSerializedValueAndType(value, out var xmlType, out var xmlValue);
			writer.WriteAttributeString("type", xmlType);
			if (xmlValue != null)
			{
				writer.WriteString(xmlValue);
			}
		}
		else
		{
			writer.WriteAttributeString("nil", "true");
		}
		writer.WriteEndElement();
	}

	private static void GetSerializedValueAndType(object value, out string xmlType, out string xmlValue)
	{
		xmlType = "null";
		xmlValue = null;
		if (value == null)
		{
			return;
		}
		Type type = value.GetType();
		if (type == typeof(string))
		{
			xmlType = "string";
			xmlValue = value as string;
			return;
		}
		if (type == typeof(long))
		{
			xmlType = "long";
			xmlValue = XmlConvert.ToString((long)value);
			return;
		}
		if (type == typeof(ulong))
		{
			xmlType = "unsignedLong";
			xmlValue = XmlConvert.ToString((ulong)value);
			return;
		}
		if (type == typeof(int))
		{
			xmlType = "int";
			xmlValue = XmlConvert.ToString((int)value);
			return;
		}
		if (type == typeof(uint))
		{
			xmlType = "unsignedInt";
			xmlValue = XmlConvert.ToString((uint)value);
			return;
		}
		if (type == typeof(short))
		{
			xmlType = "short";
			xmlValue = XmlConvert.ToString((short)value);
			return;
		}
		if (type == typeof(ushort))
		{
			xmlType = "unsignedShort";
			xmlValue = XmlConvert.ToString((ushort)value);
			return;
		}
		if (type == typeof(byte))
		{
			xmlType = "byte";
			xmlValue = XmlConvert.ToString((byte)value);
			return;
		}
		if (type == typeof(Guid))
		{
			xmlType = "guid";
			xmlValue = XmlConvert.ToString((Guid)value);
			return;
		}
		if (type.IsEnum)
		{
			xmlType = "int";
			xmlValue = XmlConvert.ToString((int)value);
			return;
		}
		if (type == typeof(bool))
		{
			xmlType = "boolean";
			xmlValue = XmlConvert.ToString((bool)value);
			return;
		}
		if (type == typeof(DateTime))
		{
			xmlType = "sp-dateTime";
			xmlValue = XmlConvert.ToString(((DateTime)value).ToBinary());
			return;
		}
		if (type == typeof(double))
		{
			xmlType = "double";
			xmlValue = XmlConvert.ToString((double)value);
			return;
		}
		throw new NotSupportedException(SPResource.GetString("UnsupportedDataTypeException", type.ToString()));
	}

	private static object DeserializeEntry(XmlReader reader, string type)
	{
		return type switch
		{
			"null" => null, 
			"string" => reader.ReadString(), 
			"long" => XmlConvert.ToInt64(reader.ReadString()), 
			"unsignedLong" => XmlConvert.ToUInt64(reader.ReadString()), 
			"int" => XmlConvert.ToInt32(reader.ReadString()), 
			"unsignedInt" => XmlConvert.ToUInt32(reader.ReadString()), 
			"short" => XmlConvert.ToInt16(reader.ReadString()), 
			"unsignedShort" => XmlConvert.ToUInt16(reader.ReadString()), 
			"byte" => XmlConvert.ToByte(reader.ReadString()), 
			"guid" => XmlConvert.ToGuid(reader.ReadString()), 
			"boolean" => XmlConvert.ToBoolean(reader.ReadString()), 
			"sp-dateTime" => DateTime.FromBinary(XmlConvert.ToInt64(reader.ReadString())), 
			"double" => XmlConvert.ToDouble(reader.ReadString()), 
			_ => throw new NotSupportedException(SPResource.GetString("UnsupportedDataTypeException", type)), 
		};
	}
}
