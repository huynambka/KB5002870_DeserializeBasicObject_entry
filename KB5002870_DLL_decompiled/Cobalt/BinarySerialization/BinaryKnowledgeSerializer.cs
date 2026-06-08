using System;
using System.Collections.Generic;
using System.Text;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinarySerialization.BinaryKnowledgeSerializer;

namespace Cobalt.BinarySerialization;

public static class BinaryKnowledgeSerializer
{
	public const uint StreamObjectType = 16u;

	private static readonly ArrayGuid SerialNumberKnowledgeType = new ArrayGuid(new Guid("{ 0x327a35f6, 0x761, 0x4414, { 0x96, 0x86, 0x51, 0xe9, 0x0, 0x66, 0x7a, 0x4d } }"));

	private static readonly ArrayGuid WaterlineKnowledgeType = new ArrayGuid(new Guid("{ 0x3a76e90e, 0x8032, 0x4d0c, { 0xb9, 0xdd, 0xf3, 0xc6, 0x50, 0x29, 0x43, 0x3e } }"));

	private static readonly ArrayGuid FragmentKnowledgeType = new ArrayGuid(new Guid("{ 0xabe4f35, 0x1df, 0x4134, { 0xa2, 0x4a, 0x7c, 0x79, 0xf0, 0x85, 0x98, 0x44 } }"));

	private static readonly ArrayGuid OpaqueKnowledgeType = new ArrayGuid(new Guid("{ 0x10091f13, 0xc882, 0x40fb, { 0x98, 0x86, 0x65, 0x33, 0xf9, 0x34, 0xc2, 0x1d } }"));

	private static readonly ArrayGuid VersionTokenKnowledgeType = new ArrayGuid(new Guid("{BF12E2C1-E64F-4959-8282-73B9A24A7C44}"));

	public static void Serialize(Knowledge knowledge, StreamObjectWriter streamObjectWriter)
	{
		KnowledgeSO streamObject = new KnowledgeSO();
		streamObjectWriter.Write(streamObject);
		if (knowledge != null)
		{
			foreach (ContainedKnowledge item in knowledge.ContainedKnowledge)
			{
				ContainedKnowledgeSO containedKnowledgeSO = new ContainedKnowledgeSO();
				if (item is SerialNumberKnowledge)
				{
					containedKnowledgeSO.ContainedKnowledgeType = SerialNumberKnowledgeType;
					streamObjectWriter.Write(containedKnowledgeSO);
					SerialNumberKnowledgeSO streamObject2 = new SerialNumberKnowledgeSO();
					streamObjectWriter.Write(streamObject2);
					SerialNumberKnowledge serialNumberKnowledge = (SerialNumberKnowledge)item;
					foreach (SerialNumberRange serialNumberRange in serialNumberKnowledge.SerialNumberRanges)
					{
						if (serialNumberRange.IsSingleSerialNumber)
						{
							SerialNumberKnowledgeEntrySO serialNumberKnowledgeEntrySO = new SerialNumberKnowledgeEntrySO();
							serialNumberKnowledgeEntrySO.SerialNumber = serialNumberRange.SingleSerialNumber;
							SerialNumberKnowledgeEntrySO streamObject3 = serialNumberKnowledgeEntrySO;
							streamObjectWriter.WriteSingle(streamObject3);
							continue;
						}
						foreach (Range range in serialNumberRange.RangeSet.Ranges)
						{
							SerialNumberKnowledgeRangeEntrySO serialNumberKnowledgeRangeEntrySO = new SerialNumberKnowledgeRangeEntrySO();
							serialNumberKnowledgeRangeEntrySO.SerialNumberGuidComponent = serialNumberRange.Guid;
							serialNumberKnowledgeRangeEntrySO.IntegerFirst = range.First;
							serialNumberKnowledgeRangeEntrySO.IntegerLast = range.Last;
							SerialNumberKnowledgeRangeEntrySO streamObject4 = serialNumberKnowledgeRangeEntrySO;
							streamObjectWriter.WriteSingle(streamObject4);
						}
					}
					streamObjectWriter.WriteEnd(streamObject2);
				}
				else if (item is WaterlineKnowledge)
				{
					containedKnowledgeSO.ContainedKnowledgeType = WaterlineKnowledgeType;
					streamObjectWriter.Write(containedKnowledgeSO);
					WaterlineKnowledgeSO streamObject5 = new WaterlineKnowledgeSO();
					streamObjectWriter.Write(streamObject5);
					WaterlineKnowledge waterlineKnowledge = (WaterlineKnowledge)item;
					foreach (KeyValuePair<ExtendedGuid, ulong> waterline in waterlineKnowledge.Waterlines)
					{
						WaterlineKnowledgeEntrySO waterlineKnowledgeEntrySO = new WaterlineKnowledgeEntrySO();
						waterlineKnowledgeEntrySO.WaterlineId = waterline.Key;
						waterlineKnowledgeEntrySO.WaterlineValue = waterline.Value;
						WaterlineKnowledgeEntrySO streamObject6 = waterlineKnowledgeEntrySO;
						streamObjectWriter.WriteSingle(streamObject6);
					}
					streamObjectWriter.WriteEnd(streamObject5);
				}
				else if (item is FragmentKnowledge)
				{
					containedKnowledgeSO.ContainedKnowledgeType = FragmentKnowledgeType;
					streamObjectWriter.Write(containedKnowledgeSO);
					FragmentKnowledgeSO streamObject7 = new FragmentKnowledgeSO();
					streamObjectWriter.Write(streamObject7);
					FragmentKnowledge fragmentKnowledge = (FragmentKnowledge)item;
					foreach (Tuple<DataElementId, FragmentDescriptor> fragment in fragmentKnowledge.Fragments)
					{
						FragmentKnowledgeEntrySO fragmentKnowledgeEntrySO = new FragmentKnowledgeEntrySO();
						fragmentKnowledgeEntrySO.DataElementIdFragmentOf = fragment.Item1;
						fragmentKnowledgeEntrySO.DataElementSize = fragment.Item2.DataElementSize;
						fragmentKnowledgeEntrySO.FragmentRange = fragment.Item2.FragmentRange;
						FragmentKnowledgeEntrySO streamObject8 = fragmentKnowledgeEntrySO;
						streamObjectWriter.WriteSingle(streamObject8);
					}
					streamObjectWriter.WriteEnd(streamObject7);
				}
				else if (item is OpaqueKnowledge)
				{
					containedKnowledgeSO.ContainedKnowledgeType = OpaqueKnowledgeType;
					streamObjectWriter.Write(containedKnowledgeSO);
					OpaqueKnowledgeSO streamObject9 = new OpaqueKnowledgeSO();
					streamObjectWriter.Write(streamObject9);
					OpaqueKnowledge opaqueKnowledge = (OpaqueKnowledge)item;
					foreach (KeyValuePair<ExtendedGuid, Atom> item2 in opaqueKnowledge.Dictionary)
					{
						OpaqueKnowledgeEntrySO opaqueKnowledgeEntrySO = new OpaqueKnowledgeEntrySO();
						opaqueKnowledgeEntrySO.Key = item2.Key;
						opaqueKnowledgeEntrySO.Value = EncodeOpaqueDataForOffice14(item2.Value);
						OpaqueKnowledgeEntrySO streamObject10 = opaqueKnowledgeEntrySO;
						streamObjectWriter.WriteSingle(streamObject10);
					}
					streamObjectWriter.WriteEnd(streamObject9);
				}
				else
				{
					if (!(item is VersionTokenKnowledge))
					{
						throw new ArgumentException("Unknown contained knowledge type, cannot serialize");
					}
					containedKnowledgeSO.ContainedKnowledgeType = VersionTokenKnowledgeType;
					streamObjectWriter.Write(containedKnowledgeSO);
					streamObjectWriter.WriteSingle(new VersionTokenKnowledgeSO
					{
						TokenData = ((VersionTokenKnowledge)item).VersionToken.Serialize()
					});
				}
				streamObjectWriter.WriteEnd(containedKnowledgeSO);
			}
		}
		streamObjectWriter.WriteEnd(streamObject);
	}

	public static Knowledge Deserialize(StreamObjectParser parser)
	{
		StreamObjectParser streamObjectParser = new StreamObjectParser(parser, 16u);
		streamObjectParser.SeekNext<KnowledgeSO>(16u);
		Knowledge.Builder builder = new Knowledge.Builder();
		while (streamObjectParser.MoveNext())
		{
			uint typeIdOfCurrent = streamObjectParser.TypeIdOfCurrent;
			if (typeIdOfCurrent != 68)
			{
				continue;
			}
			StreamObjectParser streamObjectParser2 = new StreamObjectParser(streamObjectParser, 68u);
			ContainedKnowledgeSO containedKnowledgeSO = streamObjectParser2.SeekNext<ContainedKnowledgeSO>(68u);
			if (containedKnowledgeSO.ContainedKnowledgeType == SerialNumberKnowledgeType)
			{
				SerialNumberKnowledge.Builder builder2 = new SerialNumberKnowledge.Builder();
				streamObjectParser2.SeekNext<SerialNumberKnowledgeSO>(20u);
				StreamObjectParser streamObjectParser3 = new StreamObjectParser(streamObjectParser2, 20u);
				while (streamObjectParser3.MoveNext())
				{
					switch (streamObjectParser3.TypeIdOfCurrent)
					{
					case 23u:
					{
						SerialNumberKnowledgeEntrySO serialNumberKnowledgeEntrySO = streamObjectParser3.Current<SerialNumberKnowledgeEntrySO>();
						builder2.AddSerialNumber(serialNumberKnowledgeEntrySO.SerialNumber);
						break;
					}
					case 15u:
					{
						SerialNumberKnowledgeRangeEntrySO serialNumberKnowledgeRangeEntrySO = streamObjectParser3.Current<SerialNumberKnowledgeRangeEntrySO>();
						builder2.AddSerialNumberRange(new SerialNumberRange(serialNumberKnowledgeRangeEntrySO.SerialNumberGuidComponent, RangeSet.CreateFromFirstLast(serialNumberKnowledgeRangeEntrySO.IntegerFirst, serialNumberKnowledgeRangeEntrySO.IntegerLast)));
						break;
					}
					}
				}
				builder.AddContainedKnowledge(builder2.FinishBuild());
			}
			else if (containedKnowledgeSO.ContainedKnowledgeType == WaterlineKnowledgeType)
			{
				WaterlineKnowledge.Builder builder3 = new WaterlineKnowledge.Builder();
				streamObjectParser2.SeekNext<WaterlineKnowledgeSO>(41u);
				StreamObjectParser streamObjectParser4 = new StreamObjectParser(streamObjectParser2, 41u);
				while (streamObjectParser4.MoveNext())
				{
					switch (streamObjectParser4.TypeIdOfCurrent)
					{
					case 4u:
					{
						WaterlineKnowledgeEntrySO waterlineKnowledgeEntrySO = streamObjectParser4.Current<WaterlineKnowledgeEntrySO>();
						builder3.SetWaterline(waterlineKnowledgeEntrySO.WaterlineId, waterlineKnowledgeEntrySO.WaterlineValue);
						break;
					}
					}
				}
				builder.AddContainedKnowledge(builder3.FinishBuild());
			}
			else if (containedKnowledgeSO.ContainedKnowledgeType == FragmentKnowledgeType)
			{
				FragmentKnowledge.Builder builder4 = new FragmentKnowledge.Builder();
				streamObjectParser2.SeekNext<FragmentKnowledgeSO>(107u);
				StreamObjectParser streamObjectParser5 = new StreamObjectParser(streamObjectParser2, 107u);
				while (streamObjectParser5.MoveNext())
				{
					switch (streamObjectParser5.TypeIdOfCurrent)
					{
					case 108u:
					{
						FragmentKnowledgeEntrySO fragmentKnowledgeEntrySO = streamObjectParser5.Current<FragmentKnowledgeEntrySO>();
						builder4.AddFragment(fragmentKnowledgeEntrySO.DataElementIdFragmentOf, new FragmentDescriptor(fragmentKnowledgeEntrySO.DataElementSize, fragmentKnowledgeEntrySO.FragmentRange));
						break;
					}
					}
				}
				builder.AddContainedKnowledge(builder4.FinishBuild());
			}
			else if (containedKnowledgeSO.ContainedKnowledgeType == OpaqueKnowledgeType)
			{
				OpaqueKnowledge.Builder builder5 = new OpaqueKnowledge.Builder();
				streamObjectParser2.SeekNext<OpaqueKnowledgeSO>(45u);
				StreamObjectParser streamObjectParser6 = new StreamObjectParser(streamObjectParser2, 45u);
				while (streamObjectParser6.MoveNext())
				{
					switch (streamObjectParser6.TypeIdOfCurrent)
					{
					case 46u:
					{
						OpaqueKnowledgeEntrySO opaqueKnowledgeEntrySO = streamObjectParser6.Current<OpaqueKnowledgeEntrySO>();
						builder5.SetData(opaqueKnowledgeEntrySO.Key, DecodeOpaqueDataFromOffice14(opaqueKnowledgeEntrySO.Value));
						break;
					}
					}
				}
				builder.AddContainedKnowledge(builder5.FinishBuild());
			}
			else if (containedKnowledgeSO.ContainedKnowledgeType == VersionTokenKnowledgeType)
			{
				VersionTokenKnowledge.Builder builder6 = new VersionTokenKnowledge.Builder();
				streamObjectParser2.SeekNext<VersionTokenKnowledgeSO>(140u);
				StreamObjectParser streamObjectParser7 = new StreamObjectParser(streamObjectParser2, 140u);
				while (streamObjectParser7.MoveNext())
				{
					uint typeIdOfCurrent2 = streamObjectParser7.TypeIdOfCurrent;
					if (typeIdOfCurrent2 == 140)
					{
						VersionTokenKnowledgeSO versionTokenKnowledgeSO = streamObjectParser7.Current<VersionTokenKnowledgeSO>();
						builder6.VersionToken = VersionToken.Deserialize(versionTokenKnowledgeSO.TokenData);
					}
				}
				builder.AddContainedKnowledge(builder6.FinishBuild());
			}
			streamObjectParser2.MoveToEnd();
		}
		return builder.FinishBuild();
	}

	public static Atom EncodeOpaqueDataForOffice14(Atom opaqueData)
	{
		if (opaqueData == null)
		{
			opaqueData = Atom.Empty;
		}
		byte[] bytes = new UnicodeEncoding().GetBytes("1" + BufferToBase16kString(new CobaltBinaryReader(opaqueData).ReadBytes(checked((int)opaqueData.Length))));
		AtomBuilder atomBuilder = new AtomBuilder();
		atomBuilder.WriteBytes(bytes, 0, bytes.Length);
		atomBuilder.WriteByte(0);
		atomBuilder.WriteByte(0);
		return atomBuilder.FinishBuild();
	}

	public static Atom DecodeOpaqueDataFromOffice14(Atom encodedData)
	{
		if (encodedData == null)
		{
			return null;
		}
		if (encodedData.Length <= 2)
		{
			return null;
		}
		try
		{
			string text = new UnicodeEncoding().GetString(new CobaltBinaryReader(encodedData).ReadBytes(checked((int)encodedData.Length - 2)));
			byte[] array = ((text[0] == '0') ? Convert.FromBase64String(text.Substring(2)) : Base16kStringToBuffer(text.Substring(1)));
			AtomBuilder atomBuilder = new AtomBuilder();
			atomBuilder.WriteBytes(array, 0, array.Length);
			return atomBuilder.FinishBuild();
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			return null;
		}
	}

	public static string BufferToBase16kString(byte[] buffer)
	{
		if (buffer.Length > 16383)
		{
			throw new ArgumentException("Base16k Encoder buffer too large");
		}
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		checked
		{
			ushort num2 = (ushort)buffer.Length;
			foreach (byte b in buffer)
			{
				ushort num3 = b;
				int num4 = 8;
				while (num4 > 0)
				{
					if (num == 0)
					{
						stringBuilder.Append(Convert.ToChar(num2 + 20480));
						num = 14;
						num2 = 0;
					}
					int num5 = ((num >= num4) ? num4 : num);
					num2 += (ushort)((num3 << 14 - num) & 0x3FFF);
					num4 -= num5;
					num -= num5;
					num3 = (ushort)(num3 >> num5);
				}
			}
			if (num < 14)
			{
				stringBuilder.Append(Convert.ToChar(num2 + 20480));
			}
			return stringBuilder.ToString();
		}
	}

	public static byte[] Base16kStringToBuffer(string input)
	{
		int length = input.Length;
		if (length == 0)
		{
			return ByteArrayUtils.EmptyByteArray;
		}
		ushort num = input[0];
		if (num < 20480 || num > 36863)
		{
			throw new ArgumentException("Invalid Base16k length encoding");
		}
		checked
		{
			num -= 20480;
			if (num * 8 > (length - 1) * 14)
			{
				throw new ArgumentException("Invalid Base16k encoding, string too short for length");
			}
			byte[] array = new byte[num];
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			ushort num5 = 0;
			while (num3 < num)
			{
				int num6 = 8;
				ushort num7 = 0;
				while (num6 > 0)
				{
					if (num4 == 0)
					{
						num5 = input[++num2];
						if (num5 < 20480 || num5 > 36863)
						{
							throw new ArgumentException("Invalid Base16k Encoding");
						}
						num5 -= 20480;
						num4 = 14;
					}
					int num8 = ((num4 > num6) ? num6 : num4);
					num7 += (ushort)((num5 << 8 - num6) & 0xFF);
					num4 -= num8;
					num6 -= num8;
					num5 = (ushort)(num5 >> num8);
				}
				array[num3++] = (byte)num7;
			}
			return array;
		}
	}
}
