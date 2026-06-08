using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Cobalt.OneNotePropertiesX;

public class PropertySetTransform
{
	private const float EncodedNaN = -1E+10f;

	private const float EncodedPositiveInfinity = -2E+20f;

	private const float EncodedNegativeInfinity = -3E+30f;

	private const long _ticksPerSecond = 10000000L;

	public static Dictionary<uint, string> BinaryToDictionary(Stream propertySetData, IList<ObjectId> objectRefs, IList<CellId> cellRefs)
	{
		OneNoteObjectReader reader = new OneNoteObjectReader(propertySetData);
		return LoadPropertySet(reader, objectRefs, cellRefs);
	}

	private static Dictionary<uint, string> LoadPropertySet(OneNoteObjectReader reader, IList<ObjectId> objectRefs, IList<CellId> cellRefs)
	{
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		ushort num = reader.ReadUInt16();
		int num2 = num;
		List<uint> list = new List<uint>();
		for (int i = 0; i < num2; i = checked(i + 1))
		{
			list.Add(reader.ReadUInt32());
		}
		foreach (uint item in list)
		{
			uint propertyIDFromFilePropertyID = GetPropertyIDFromFilePropertyID(item);
			uint propertyTypeFromPropertyId = GetPropertyTypeFromPropertyId(propertyIDFromFilePropertyID);
			string value = null;
			if (propertyTypeFromPropertyId != PropertyType.NoData)
			{
				value = LoadProperty(reader, item, propertyTypeFromPropertyId, objectRefs, cellRefs);
			}
			dictionary[propertyIDFromFilePropertyID] = value;
		}
		return dictionary;
	}

	public static uint GetPropertyTypeFromPropertyId(uint propertyId)
	{
		PropertyStorageType storageTypeFromPropertyID = GetStorageTypeFromPropertyID(propertyId);
		uint propertyIndexFromPropertyId = GetPropertyIndexFromPropertyId(propertyId);
		PropertySpaceId propertySpaceIdFromPropertyId = GetPropertySpaceIdFromPropertyId(propertyId);
		return PropertyTypesDictionary.GetPropertyType(propertyIndexFromPropertyId, propertySpaceIdFromPropertyId, storageTypeFromPropertyID);
	}

	private static int SignDecode(byte[] buffer, int start, out int result)
	{
		ulong num = 0uL;
		int num2 = 0;
		byte b = 0;
		int num3 = 0;
		int num4 = start;
		checked
		{
			do
			{
				b = buffer[num4];
				num3++;
				num4++;
				ulong num5 = (byte)(b & 0x7F);
				num |= num5 << num2;
				num2 += 7;
			}
			while ((b & 0x80) != 0 && num2 < 57);
			bool flag = false;
			if ((num & 1) != 0)
			{
				flag = true;
			}
			num >>= 1;
			int num6 = (int)num;
			result = (flag ? (-num6) : num6);
			return num3;
		}
	}

	private static string UncompressInkPacketData(byte[] packetData)
	{
		int result;
		int num = SignDecode(packetData, 0, out result);
		int[] array = new int[result];
		checked
		{
			for (int i = 0; i < result; i++)
			{
				num += SignDecode(packetData, num, out array[i]);
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("[");
			for (int j = 0; j < result; j++)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}", new object[1] { array[j] });
				if (j != result - 1)
				{
					stringBuilder.Append(",");
				}
			}
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}
	}

	private static void SignEncode(List<byte> output, int val)
	{
		ulong num;
		if (val == int.MinValue)
		{
			num = 4294967297uL;
		}
		else
		{
			num = checked((ulong)Math.Abs(val));
			num <<= 1;
			if (val < 0)
			{
				num |= 1;
			}
		}
		EncodeLarge(output, num);
	}

	private static void EncodeLarge(List<byte> output, ulong val)
	{
		checked
		{
			for (int i = 0; i < 6; i++)
			{
				if (val < 128)
				{
					output.Add((byte)val);
					break;
				}
				output.Add((byte)(0x80 | (val & 0x7F)));
				val >>= 7;
			}
		}
	}

	private static string LoadProperty(OneNoteObjectReader binReader, uint filePropertyID, uint propertyType, IList<ObjectId> objectRefs, IList<CellId> cellRefs)
	{
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = string.Empty;
		checked
		{
			if (propertyType == PropertyType.Bool)
			{
				text = (GetBoolDataFromFilePropertyID(filePropertyID) ? "true" : "false");
			}
			else if (propertyType == PropertyType.UInt_8 || propertyType == PropertyType.OneByte)
			{
				text = binReader.ReadByte().ToString(CultureInfo.InvariantCulture);
			}
			else if (propertyType == PropertyType.UInt_16 || propertyType == PropertyType.TwoBytes)
			{
				text = binReader.ReadUInt16().ToString(CultureInfo.InvariantCulture);
			}
			else if (propertyType == PropertyType.Int_32)
			{
				text = binReader.ReadInt32().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.DateTime_32)
			{
				int secondsSince = binReader.ReadInt32();
				text = BrowserTimeFromStoreTime(secondsSince);
			}
			else if (propertyType == PropertyType.DateTime_64)
			{
				long ticksSince = binReader.ReadInt64();
				text = BrowserTimeFromStoreTime(ticksSince);
			}
			else if (propertyType == PropertyType.UInt_32 || propertyType == PropertyType.FourBytes)
			{
				text = binReader.ReadUInt32().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.Int_8)
			{
				text = binReader.ReadInt8().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.Int_16)
			{
				text = binReader.ReadInt16().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.Float_32)
			{
				text = binReader.ReadFloat().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.Float_64 || propertyType == PropertyType.EightBytes)
			{
				text = binReader.ReadDouble().ToString(invariantCulture);
			}
			else if (propertyType == PropertyType.String)
			{
				int count = (int)binReader.ReadUInt32();
				byte[] bytes = binReader.ReadBytes(count);
				UnicodeEncoding unicodeEncoding = new UnicodeEncoding();
				text = unicodeEncoding.GetString(bytes);
				if (text.Length > 0)
				{
					text = text.Remove(text.Length - 1);
				}
			}
			else if (propertyType == PropertyType.ArrayOfCharCodesWithLength)
			{
				int num = (int)unchecked(binReader.ReadUInt32() / 2);
				binReader.ReadUInt16();
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 1; i < num - 1; i++)
				{
					stringBuilder.Append(binReader.ReadUInt16().ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(",");
				}
				if (num > 0)
				{
					stringBuilder.Append(binReader.ReadUInt16().ToString(CultureInfo.InvariantCulture));
				}
				text = stringBuilder.ToString();
			}
			else if (propertyType == PropertyType.Guid)
			{
				int count2 = (int)binReader.ReadUInt32();
				byte[] array = binReader.ReadBytes(count2);
				if (array.Length > 0)
				{
					text = new Guid(array).ToString();
				}
			}
			else if (propertyType == PropertyType.ArrayOfUINT32s)
			{
				int num2 = (int)unchecked(binReader.ReadUInt32() / 4);
				StringBuilder stringBuilder2 = new StringBuilder();
				for (int j = 0; j < num2 - 1; j++)
				{
					stringBuilder2.Append(binReader.ReadUInt32().ToString(CultureInfo.InvariantCulture));
					stringBuilder2.Append(",");
				}
				if (num2 > 0)
				{
					stringBuilder2.Append(binReader.ReadUInt32().ToString(CultureInfo.InvariantCulture));
				}
				text = stringBuilder2.ToString();
			}
			else if (propertyType == PropertyType.ArrayOfFloat32s)
			{
				if (filePropertyID == OneNoteProperties.PersistedProperties.RgOutlineIndentDistance)
				{
					int num3 = (int)(unchecked(binReader.ReadUInt32() / 4) - 1);
					binReader.ReadByte();
					for (int k = 0; k < 3; k++)
					{
						binReader.ReadByte();
					}
					StringBuilder stringBuilder3 = new StringBuilder();
					for (int l = 0; l < num3 - 1; l++)
					{
						stringBuilder3.Append(binReader.ReadFloat().ToString(CultureInfo.InvariantCulture));
						stringBuilder3.Append(",");
					}
					if (num3 > 0)
					{
						stringBuilder3.Append(binReader.ReadFloat().ToString(CultureInfo.InvariantCulture));
					}
					text = stringBuilder3.ToString();
				}
				else
				{
					int num4 = (int)unchecked(binReader.ReadUInt32() / 4);
					StringBuilder stringBuilder4 = new StringBuilder();
					for (int m = 0; m < num4 - 1; m++)
					{
						stringBuilder4.Append(binReader.ReadFloat().ToString(CultureInfo.InvariantCulture));
						stringBuilder4.Append(",");
					}
					if (num4 > 0)
					{
						stringBuilder4.Append(binReader.ReadFloat().ToString(CultureInfo.InvariantCulture));
					}
					text = stringBuilder4.ToString();
				}
			}
			else if (propertyType == PropertyType.ByteArray)
			{
				uint num5 = binReader.ReadUInt32();
				if (num5 == 0)
				{
					text = string.Empty;
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties.TableColumnWidths)
				{
					uint num6;
					string[] array2;
					unchecked
					{
						num6 = checked(num5 - 1) / 4;
						array2 = new string[num6];
					}
					for (int n = 0; n < num6; n++)
					{
						array2[n] = binReader.ReadFloat().ToString(CultureInfo.InvariantCulture);
					}
					text = string.Join(",", array2);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties.TableLockedColumns)
				{
					byte b = binReader.ReadByte();
					char[] array3 = new char[b];
					for (int num7 = 0; num7 < b; num7 += 8)
					{
						byte b2 = binReader.ReadByte();
						for (int num8 = 0; num8 < 8 && num7 + num8 < b; num8++)
						{
							array3[num7 + num8] = (((b2 & (1 << num8)) != 0) ? '1' : '0');
						}
					}
					text = new string(array3);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.TextExtendedAscii)
				{
					byte[] array4 = binReader.ReadBytes((int)num5);
					char[] array5 = new char[array4.Length];
					for (int num9 = 0; num9 < array4.Length; num9++)
					{
						array5[num9] = Convert.ToChar(array4[num9]);
					}
					text = new string(array5);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.InkExtendedProp_WordAlts)
				{
					byte[] bytes2 = binReader.ReadBytes((int)num5);
					UnicodeEncoding unicodeEncoding2 = new UnicodeEncoding();
					text = unicodeEncoding2.GetString(bytes2);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.InkPacketDescription)
				{
					byte[] inArray = binReader.ReadBytes((int)num5);
					text = Convert.ToBase64String(inArray);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.InkPacketDataCompressed)
				{
					byte[] packetData = binReader.ReadBytes((int)num5);
					text = UncompressInkPacketData(packetData);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.InkExtendedProp_BodyRect)
				{
					byte[] inArray2 = binReader.ReadBytes((int)num5);
					text = Convert.ToBase64String(inArray2);
				}
				else if (filePropertyID == OneNoteProperties.PersistedProperties14.InkExtendedProp_StrokeGUID)
				{
					text = new Guid(binReader.ReadBytes((int)num5)).ToString();
				}
				else
				{
					byte[] inArray3 = binReader.ReadBytes((int)num5);
					text = Convert.ToBase64String(inArray3);
				}
			}
			else if (propertyType == PropertyType.ObjectId)
			{
				uint[] array6 = binReader.ReadObjectIds(1u);
				if (array6[0] == 0)
				{
					text = ExtendedGuid.Nil.ToString();
				}
				else
				{
					text = objectRefs[0].ToString();
					objectRefs.RemoveAt(0);
				}
			}
			else if (propertyType == PropertyType.ArrayOfObjectIds)
			{
				uint count3 = binReader.ReadUInt32();
				uint[] array7 = binReader.ReadObjectIds(count3);
				StringBuilder stringBuilder5 = new StringBuilder();
				if (array7.Length > 0)
				{
					for (int num10 = 0; num10 < array7.Length; num10++)
					{
						if (array7[num10] == 0)
						{
							stringBuilder5.Append(ExtendedGuid.Nil.ToString());
						}
						else
						{
							stringBuilder5.Append(objectRefs[0].ToString());
							objectRefs.RemoveAt(0);
						}
						stringBuilder5.Append(",");
					}
					stringBuilder5.Remove(stringBuilder5.Length - 1, 1);
				}
				text = stringBuilder5.ToString();
			}
			else if (propertyType == PropertyType.ObjectSpaceId)
			{
				binReader.ReadSubspaceIds(1u);
				if (cellRefs.Count > 0)
				{
					text = cellRefs[0].ToString();
					cellRefs.RemoveAt(0);
				}
			}
			else if (propertyType == PropertyType.ArrayOfObjectSpaceIds)
			{
				uint count4 = binReader.ReadUInt32();
				uint[] array8 = binReader.ReadSubspaceIds(count4);
				StringBuilder stringBuilder6 = new StringBuilder();
				if (array8.Length > 0)
				{
					for (int num11 = 0; num11 < array8.Length - 1; num11++)
					{
						if (cellRefs.Count > 0)
						{
							stringBuilder6.Append(cellRefs[0].ToString());
							stringBuilder6.Append(",");
							cellRefs.RemoveAt(0);
						}
					}
					if (cellRefs.Count > 0)
					{
						stringBuilder6.Append(cellRefs[0].ToString());
						cellRefs.RemoveAt(0);
					}
				}
				text = stringBuilder6.ToString();
			}
			else if (propertyType == PropertyType.ContextId)
			{
				binReader.ReadContextIds(1u);
				if (cellRefs.Count > 0)
				{
					text = cellRefs[0].ToString();
					cellRefs.RemoveAt(0);
				}
			}
			else if (propertyType == PropertyType.ArrayOfContextIds)
			{
				uint count5 = binReader.ReadUInt32();
				uint[] array9 = binReader.ReadContextIds(count5);
				StringBuilder stringBuilder7 = new StringBuilder();
				if (array9.Length > 0)
				{
					for (int num12 = 0; num12 < array9.Length - 1; num12++)
					{
						if (cellRefs.Count > 0)
						{
							stringBuilder7.Append(cellRefs[0].ToString());
							stringBuilder7.Append(",");
							cellRefs.RemoveAt(0);
						}
					}
					if (cellRefs.Count > 0)
					{
						stringBuilder7.Append(cellRefs[0].ToString());
						cellRefs.RemoveAt(0);
					}
				}
				text = stringBuilder7.ToString();
			}
			else if (propertyType == PropertyType.ArrayOfPropertySets)
			{
				uint num13 = binReader.ReadUInt32();
				long position = binReader.Position;
				List<Dictionary<uint, string>> list = new List<Dictionary<uint, string>>();
				OneNoteObjectReader containedBinaryLoader = binReader.GetContainedBinaryLoader();
				while (binReader.Position < position + num13)
				{
					Dictionary<uint, string> item = LoadPropertySet(containedBinaryLoader, objectRefs, cellRefs);
					list.Add(item);
				}
				text = WireSerializer.Serialize(list);
			}
			else if (propertyType == PropertyType.ArrayOfPropertyValues)
			{
				uint num14 = binReader.ReadUInt32();
				uint filePropertyID2 = binReader.ReadUInt32();
				uint propertyIDFromFilePropertyID = GetPropertyIDFromFilePropertyID(filePropertyID2);
				string[] array10 = new string[num14];
				for (int num15 = 0; num15 < array10.Length; num15++)
				{
					array10[num15] = LoadProperty(binReader, filePropertyID2, GetPropertyTypeFromPropertyId(propertyIDFromFilePropertyID), objectRefs, cellRefs);
				}
				text = WireSerializer.Serialize(new SerializedPropertyValueArray(propertyIDFromFilePropertyID, array10));
			}
			else
			{
				if (propertyType == PropertyType.PropertySet)
				{
					return WireSerializer.Serialize(LoadPropertySet(binReader, objectRefs, cellRefs));
				}
				if (propertyType != PropertyType.Nil)
				{
					_ = PropertyType.NoData;
				}
			}
			return text;
		}
	}

	private static byte[] ConvertUTF16ToExtendedAsciiIfPossible(string textUnicode)
	{
		byte[] array = new byte[textUnicode.Length];
		for (int i = 0; i < array.Length; i = checked(i + 1))
		{
			array[i] = Convert.ToByte(textUnicode[i]);
		}
		return array;
	}

	public static string BrowserTimeFromDateTime(DateTime dateTime)
	{
		checked
		{
			return (unchecked(dateTime.Subtract(new DateTime(1970, 1, 1)).Ticks / 10000000) * 1000).ToString(CultureInfo.InvariantCulture);
		}
	}

	private static string BrowserTimeFromStoreTime(int secondsSince1980)
	{
		checked
		{
			long num = unchecked((long)secondsSince1980) * 10000000L;
			DateTime dateTime = new DateTime(num + new DateTime(1980, 1, 1).Ticks);
			return BrowserTimeFromDateTime(dateTime);
		}
	}

	private static string BrowserTimeFromStoreTime(long ticksSince1601)
	{
		DateTime dateTime = new DateTime(checked(ticksSince1601 + new DateTime(1601, 1, 1).Ticks));
		return BrowserTimeFromDateTime(dateTime);
	}

	public static DateTime DateTimeFromBrowserTime(string millisecondsSince1970)
	{
		checked
		{
			try
			{
				return new DateTime(1970, 1, 1).Add(new TimeSpan(unchecked(long.Parse(millisecondsSince1970, CultureInfo.InvariantCulture) / 1000) * 10000000));
			}
			catch (FormatException)
			{
				throw;
			}
		}
	}

	public static PropertyStorageType GetStorageTypeFromPropertyID(uint propertyID)
	{
		return (PropertyStorageType)checked((int)((propertyID >> 26) & 0x1F));
	}

	private static uint GetPropertyIndexFromPropertyId(uint propertyId)
	{
		return propertyId & 0x3FF;
	}

	private static PropertySpaceId GetPropertySpaceIdFromPropertyId(uint propertyId)
	{
		return (PropertySpaceId)checked((int)((propertyId >> 10) & 0xFFFF));
	}

	private static uint GetPropertyIDFromFilePropertyID(uint filePropertyID)
	{
		return filePropertyID & 0x7FFFFFFF;
	}

	private static bool GetBoolDataFromFilePropertyID(uint filePropertyID)
	{
		if (((filePropertyID >> 31) & 1) == 0)
		{
			return false;
		}
		return true;
	}

	private static uint SetBoolDataInFilePropertyID(uint filePropertyID, bool boolValue)
	{
		if (boolValue)
		{
			return filePropertyID | 0x80000000u;
		}
		return filePropertyID & 0x7FFFFFFF;
	}
}
