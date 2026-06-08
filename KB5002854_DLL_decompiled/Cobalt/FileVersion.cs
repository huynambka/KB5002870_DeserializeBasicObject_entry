using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomFromFields]
public class FileVersion : ICobaltSerializable, ICloneable
{
	public VersionToken VersionToken { get; set; }

	public bool IsCurrentVersion { get; set; }

	public DateTime LastModified { get; set; }

	public UserInfo LastModifiedBy { get; set; }

	public List<FileVersionEvent> Events { get; set; }

	public FileVersion()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		byte b = 0;
		checked
		{
			b = (byte)(b | (IsCurrentVersion ? 1 : 0));
			ulong num = 0uL;
			num += DateTimeBinarySerializer.GetBinarySerializedSize(LastModified);
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DateTimeBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, LastModified);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (VersionToken != null)
			{
				VersionToken.Serialize(writer, 2);
			}
			if (LastModifiedBy != null)
			{
				LastModifiedBy.Serialize(writer, 3, 0);
			}
			writer.WriteBeginElement(4);
			if (Events != null)
			{
				foreach (FileVersionEvent @event in Events)
				{
					@event?.Serialize(writer, 1, 0);
				}
			}
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}

	public static FileVersion Deserialize(SerializationReader reader)
	{
		return new FileVersion(reader);
	}

	private FileVersion(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				LastModified = DateTimeBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					byte b = binaryItemGroupReader.BinaryReader.ReadByte();
					IsCurrentVersion = (b & 1) > 0;
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		Events = new List<FileVersionEvent>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 2:
				VersionToken = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 3:
				LastModifiedBy = UserInfo.Deserialize((BinarySerializationReader)serializationReader);
				break;
			case 4:
			{
				List<FileVersionEvent> list = new List<FileVersionEvent>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						FileVersionEvent item = FileVersionEvent.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				Events = list;
				break;
			}
			}
		}
	}

	protected FileVersion(FileVersion source)
	{
		VersionToken = ((source.VersionToken != null) ? ((VersionToken)source.VersionToken.Clone()) : null);
		IsCurrentVersion = source.IsCurrentVersion;
		LastModified = source.LastModified;
		LastModifiedBy = ((source.LastModifiedBy != null) ? ((UserInfo)source.LastModifiedBy.Clone()) : null);
		Events = source.Events.ToList();
	}

	public virtual object Clone()
	{
		return new FileVersion(this);
	}

	public override string ToString()
	{
		return $"{{ VersionToken: {VersionToken} }}";
	}
}
