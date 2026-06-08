using System;
using System.Collections.Generic;
using Cobalt.Serialization;

namespace Cobalt.Base.Graphing;

public class DiagnosticGraphDumpNode : ICobaltSerializable
{
	public ulong Id { get; set; }

	public string Text { get; set; }

	public List<ulong> Children { get; set; }

	public DiagnosticGraphDumpNode()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += UInt64BinarySerializer.GetBinarySerializedSize(Id);
			num += StringBinarySerializer.GetBinarySerializedSize(Text);
			if (Children != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)Children.Count);
				foreach (ulong child in Children)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(child);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Text);
			if (Children != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)Children.Count);
				foreach (ulong child2 in Children)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, child2);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			writer.WriteEndElement();
		}
	}

	public static DiagnosticGraphDumpNode Deserialize(SerializationReader reader)
	{
		return new DiagnosticGraphDumpNode(reader);
	}

	private DiagnosticGraphDumpNode(SerializationReader reader)
	{
		checked
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					Id = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						Text = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							Children = new List<ulong>((int)num);
							for (ulong num2 = 0uL; num2 < num; num2++)
							{
								ulong item = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								Children.Add(item);
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}
}
