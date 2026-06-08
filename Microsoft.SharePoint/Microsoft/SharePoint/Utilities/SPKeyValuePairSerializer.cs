using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002068 RID: 8296
	internal static class SPKeyValuePairSerializer
	{
		// Token: 0x06014659 RID: 83545 RVA: 0x007E3CBF File Offset: 0x007E1EBF
		public static void Serialize(XmlWriter writer, IEnumerable<KeyValuePair<string, object>> entries)
		{
			SPKeyValuePairSerializer.Serialize(writer, entries, false);
		}

		// Token: 0x0601465A RID: 83546 RVA: 0x007E3CCC File Offset: 0x007E1ECC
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
				foreach (KeyValuePair<string, object> keyValuePair in entries)
				{
					SPKeyValuePairSerializer.SerializeEntry(writer, keyValuePair.Key, keyValuePair.Value);
				}
				writer.WriteEndElement();
				writer.Flush();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2020435312U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "An unexpected exception occurred while serializing entries in '{0}'.\r\n{1}", new object[]
				{
					(entries == null) ? "(null)" : entries.GetType().ToString(),
					ex.ToString()
				});
				throw;
			}
		}

		// Token: 0x0601465B RID: 83547 RVA: 0x007E3F60 File Offset: 0x007E2160
		public static IEnumerable<KeyValuePair<string, object>> Deserialize(XmlReader reader)
		{
			if (reader == null)
			{
				throw new ArgumentNullException("reader");
			}
			string entryKey = null;
			string entryType = null;
			string entryNil = null;
			while (reader.Read())
			{
				XmlNodeType nodeType = reader.NodeType;
				if (nodeType == XmlNodeType.Element && string.Compare(reader.Name, "entry", StringComparison.Ordinal) == 0)
				{
					entryKey = reader.GetAttribute("name");
					entryNil = reader.GetAttribute("nil");
					entryType = reader.GetAttribute("type");
					if (entryNil != null)
					{
						entryType = "null";
					}
					if (entryKey != null)
					{
						yield return new KeyValuePair<string, object>(entryKey, SPKeyValuePairSerializer.DeserializeEntry(reader, entryType));
					}
				}
			}
			yield break;
		}

		// Token: 0x0601465C RID: 83548 RVA: 0x007E3F80 File Offset: 0x007E2180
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
				string text;
				string text2;
				SPKeyValuePairSerializer.GetSerializedValueAndType(value, out text, out text2);
				writer.WriteAttributeString("type", text);
				if (text2 != null)
				{
					writer.WriteString(text2);
				}
			}
			else
			{
				writer.WriteAttributeString("nil", "true");
			}
			writer.WriteEndElement();
		}

		// Token: 0x0601465D RID: 83549 RVA: 0x007E3FF0 File Offset: 0x007E21F0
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
			throw new NotSupportedException(SPResource.GetString("UnsupportedDataTypeException", new object[] { type.ToString() }));
		}

		// Token: 0x0601465E RID: 83550 RVA: 0x007E422C File Offset: 0x007E242C
		private static object DeserializeEntry(XmlReader reader, string type)
		{
			if (type != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601401e-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601401e-1 = new Dictionary<string, int>(13)
					{
						{ "null", 0 },
						{ "string", 1 },
						{ "long", 2 },
						{ "unsignedLong", 3 },
						{ "int", 4 },
						{ "unsignedInt", 5 },
						{ "short", 6 },
						{ "unsignedShort", 7 },
						{ "byte", 8 },
						{ "guid", 9 },
						{ "boolean", 10 },
						{ "sp-dateTime", 11 },
						{ "double", 12 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601401e-1.TryGetValue(type, out num))
				{
					object obj;
					switch (num)
					{
					case 0:
						obj = null;
						break;
					case 1:
						obj = reader.ReadString();
						break;
					case 2:
						obj = XmlConvert.ToInt64(reader.ReadString());
						break;
					case 3:
						obj = XmlConvert.ToUInt64(reader.ReadString());
						break;
					case 4:
						obj = XmlConvert.ToInt32(reader.ReadString());
						break;
					case 5:
						obj = XmlConvert.ToUInt32(reader.ReadString());
						break;
					case 6:
						obj = XmlConvert.ToInt16(reader.ReadString());
						break;
					case 7:
						obj = XmlConvert.ToUInt16(reader.ReadString());
						break;
					case 8:
						obj = XmlConvert.ToByte(reader.ReadString());
						break;
					case 9:
						obj = XmlConvert.ToGuid(reader.ReadString());
						break;
					case 10:
						obj = XmlConvert.ToBoolean(reader.ReadString());
						break;
					case 11:
						obj = DateTime.FromBinary(XmlConvert.ToInt64(reader.ReadString()));
						break;
					case 12:
						obj = XmlConvert.ToDouble(reader.ReadString());
						break;
					default:
						goto IL_0210;
					}
					return obj;
				}
			}
			IL_0210:
			throw new NotSupportedException(SPResource.GetString("UnsupportedDataTypeException", new object[] { type }));
		}

		// Token: 0x02002069 RID: 8297
		private static class XmlSerializationTags
		{
			// Token: 0x0400D568 RID: 54632
			public const string SchemaNamespace = "http://schemas.microsoft.com/sharepoint/";

			// Token: 0x0400D569 RID: 54633
			public const string EntriesNode = "entries";

			// Token: 0x0400D56A RID: 54634
			public const string EntryNode = "entry";

			// Token: 0x0400D56B RID: 54635
			public const string KeyAttribute = "name";

			// Token: 0x0400D56C RID: 54636
			public const string TypeAttribute = "type";

			// Token: 0x0400D56D RID: 54637
			public const string NilAttribute = "nil";

			// Token: 0x0400D56E RID: 54638
			public const string NullType = "null";

			// Token: 0x0400D56F RID: 54639
			public const string LongType = "long";

			// Token: 0x0400D570 RID: 54640
			public const string ULongType = "unsignedLong";

			// Token: 0x0400D571 RID: 54641
			public const string IntType = "int";

			// Token: 0x0400D572 RID: 54642
			public const string UIntType = "unsignedInt";

			// Token: 0x0400D573 RID: 54643
			public const string ShortType = "short";

			// Token: 0x0400D574 RID: 54644
			public const string UShortType = "unsignedShort";

			// Token: 0x0400D575 RID: 54645
			public const string ByteType = "byte";

			// Token: 0x0400D576 RID: 54646
			public const string BoolType = "boolean";

			// Token: 0x0400D577 RID: 54647
			public const string StringType = "string";

			// Token: 0x0400D578 RID: 54648
			public const string GuidType = "guid";

			// Token: 0x0400D579 RID: 54649
			public const string DateTimeType = "sp-dateTime";

			// Token: 0x0400D57A RID: 54650
			public const string DoubleType = "double";
		}
	}
}
