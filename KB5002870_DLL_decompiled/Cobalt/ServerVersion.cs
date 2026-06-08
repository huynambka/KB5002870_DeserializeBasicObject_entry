using System;
using System.Xml;
using Cobalt.Serialization;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class ServerVersion : ICobaltSerializable, ICloneable
{
	public string Version { get; set; }

	public string Url { get; set; }

	public string Created { get; set; }

	public string CreatedRaw { get; set; }

	public string CreatedBy { get; set; }

	public string CreatedByName { get; set; }

	public ulong Size { get; set; }

	public string Comments { get; set; }

	public ServerVersion()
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
			num += StringBinarySerializer.GetBinarySerializedSize(Version);
			num += StringBinarySerializer.GetBinarySerializedSize(Url);
			num += StringBinarySerializer.GetBinarySerializedSize(Created);
			num += StringBinarySerializer.GetBinarySerializedSize(CreatedRaw);
			num += StringBinarySerializer.GetBinarySerializedSize(CreatedBy);
			num += StringBinarySerializer.GetBinarySerializedSize(CreatedByName);
			num += UInt64BinarySerializer.GetBinarySerializedSize(Size);
			num += StringBinarySerializer.GetBinarySerializedSize(Comments);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Version);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Url);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Created);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreatedRaw);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreatedBy);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CreatedByName);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Size);
			StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Comments);
			writer.WriteEndElement();
		}
	}

	public static ServerVersion Deserialize(SerializationReader reader)
	{
		return new ServerVersion(reader);
	}

	private ServerVersion(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Version = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					Url = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						Created = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							CreatedRaw = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								CreatedBy = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								if (binaryItemGroupReader.MoreItems)
								{
									CreatedByName = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									if (binaryItemGroupReader.MoreItems)
									{
										Size = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										if (binaryItemGroupReader.MoreItems)
										{
											Comments = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
										}
									}
								}
							}
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected ServerVersion(ServerVersion source)
	{
		Version = ((source.Version != null) ? ((string)source.Version.Clone()) : null);
		Url = ((source.Url != null) ? ((string)source.Url.Clone()) : null);
		Created = ((source.Created != null) ? ((string)source.Created.Clone()) : null);
		CreatedRaw = ((source.CreatedRaw != null) ? ((string)source.CreatedRaw.Clone()) : null);
		CreatedBy = ((source.CreatedBy != null) ? ((string)source.CreatedBy.Clone()) : null);
		CreatedByName = ((source.CreatedByName != null) ? ((string)source.CreatedByName.Clone()) : null);
		Size = source.Size;
		Comments = ((source.Comments != null) ? ((string)source.Comments.Clone()) : null);
	}

	public virtual object Clone()
	{
		return new ServerVersion(this);
	}

	[AutoRandomConstructor]
	public ServerVersion(string version, string url, string created, string createdRaw, string createdBy, string createdByName, ulong size, string comments)
	{
		Version = version;
		Url = url;
		Created = created;
		CreatedRaw = createdRaw;
		CreatedBy = createdBy;
		CreatedByName = createdByName;
		Size = size;
		Comments = comments;
	}

	public void SerializeOutput(XmlWriter writer)
	{
		writer.WriteStartElement("result");
		writer.WriteAttributeString("version", Version);
		writer.WriteAttributeString("url", Url);
		writer.WriteAttributeString("created", Created);
		writer.WriteAttributeString("createdRaw", CreatedRaw);
		writer.WriteAttributeString("createdBy", CreatedBy);
		writer.WriteAttributeString("createdByName", CreatedByName);
		writer.WriteAttributeString("size", Size.ToString());
		writer.WriteAttributeString("comments", Comments);
		writer.WriteEndElement();
	}

	public void DeserializeOutput(XmlReader reader)
	{
		Version = reader.GetAttribute("version");
		Url = reader.GetAttribute("url");
		Created = reader.GetAttribute("created");
		CreatedRaw = reader.GetAttribute("createdRaw");
		CreatedBy = reader.GetAttribute("createdBy");
		CreatedByName = reader.GetAttribute("createdByName");
		Size = uint.Parse(reader.GetAttribute("size"));
		Comments = reader.GetAttribute("comments");
	}
}
