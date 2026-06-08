using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Request(RequestCategory.DocMetaInfoAndVersions)]
[RequestSupportsCProtocol]
public class DocMetaInfoRequest : RequestBase<DocMetaInfoRequest.InputType, DocMetaInfoRequest.OutputType>, IDocMetaInfoAndVersionsRequest
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 14u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			DocMetaInfoRequest docMetaInfoRequest = requestBatch.CreateRequest<DocMetaInfoRequest>();
			docMetaInfoRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			writer.Finish();
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
		}

		protected InputType(InputType source)
			: base(source)
		{
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	[RequestOutput]
	public class OutputType : RequestOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 14u);

		public IDictionary<string, string> FileProperties { get; set; }

		public IDictionary<string, string> FolderProperties { get; set; }

		public OutputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			Request request = requestBatch.GetRequest(requestId);
			request.OutputObject = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			base.Serialize(polyWriter);
			PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
			IBinarySerializationWriter binarySerializationWriter = writer;
			if (binarySerializationWriter == null)
			{
				throw new NotSupportedException();
			}
			ulong num = 0uL;
			checked
			{
				if (FileProperties != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)FileProperties.Count);
					foreach (KeyValuePair<string, string> fileProperty in FileProperties)
					{
						num += StringBinarySerializer.GetBinarySerializedSize(fileProperty.Key);
						num += StringBinarySerializer.GetBinarySerializedSize(fileProperty.Value);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				if (FolderProperties != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)FolderProperties.Count);
					foreach (KeyValuePair<string, string> folderProperty in FolderProperties)
					{
						num += StringBinarySerializer.GetBinarySerializedSize(folderProperty.Key);
						num += StringBinarySerializer.GetBinarySerializedSize(folderProperty.Value);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				if (FileProperties != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)FileProperties.Count);
					foreach (KeyValuePair<string, string> fileProperty2 in FileProperties)
					{
						StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, fileProperty2.Key);
						StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, fileProperty2.Value);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
				if (FolderProperties != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)FolderProperties.Count);
					foreach (KeyValuePair<string, string> folderProperty2 in FolderProperties)
					{
						StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, folderProperty2.Key);
						StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, folderProperty2.Value);
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			checked
			{
				BinaryItemGroupReader binaryItemGroupReader;
				while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
				{
					int itemGroupId = binaryItemGroupReader.ItemGroupId;
					if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						FileProperties = new Dictionary<string, string>((int)num);
						for (ulong num2 = 0uL; num2 < num; num2++)
						{
							string key = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							string value = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							FileProperties.Add(key, value);
						}
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							FolderProperties = new Dictionary<string, string>((int)num3);
							for (ulong num4 = 0uL; num4 < num3; num4++)
							{
								string key2 = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								string value2 = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								FolderProperties.Add(key2, value2);
							}
						}
					}
					binaryItemGroupReader.EnsureFinished();
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			FileProperties = source.FileProperties.ToDictionary((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => kv.Value);
			FolderProperties = source.FolderProperties.ToDictionary((KeyValuePair<string, string> kv) => kv.Key, (KeyValuePair<string, string> kv) => kv.Value);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public static class StringConstants
	{
		public const string DocProps = "DocProps";

		public const string FolderProps = "FolderProps";

		public const string Property = "Property";

		public const string Key = "Key";

		public const string Value = "Value";

		public const string FileTimeCreated = "vti_timecreated";

		public const string FileTimeLastModified = "vti_timelastmodified";
	}

	public override RequestKind Kind => RequestKind.DocMetaInfoRequest;

	public override bool FailOnFileNotFound => false;

	public void SerializeOutput(XmlWriter writer)
	{
		writer.WriteStartElement("SubResponseData");
		writer.WriteStartElement("DocProps");
		ICollection<string> keys = base.Output.FileProperties.Keys;
		foreach (string item in keys)
		{
			WritePropertyElement(writer, item, base.Output.FileProperties[item]);
		}
		writer.WriteEndElement();
		writer.WriteStartElement("FolderProps");
		ICollection<string> keys2 = base.Output.FolderProperties.Keys;
		foreach (string item2 in keys2)
		{
			WritePropertyElement(writer, item2, base.Output.FolderProperties[item2]);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public void DeserializeOutput(XmlReader reader)
	{
		base.Output = new OutputType();
		reader.ReadToDescendant("SubResponseData");
		reader.ReadToDescendant("DocProps");
		base.Output.FileProperties = new Dictionary<string, string>();
		if (reader.ReadToDescendant("Property"))
		{
			DeserializePropertyElement(reader, base.Output.FileProperties);
			while (reader.ReadToNextSibling("Property"))
			{
				DeserializePropertyElement(reader, base.Output.FileProperties);
			}
		}
		reader.ReadToNextSibling("FolderProps");
		base.Output.FolderProperties = new Dictionary<string, string>();
		if (reader.ReadToDescendant("Property"))
		{
			DeserializePropertyElement(reader, base.Output.FolderProperties);
			while (reader.ReadToNextSibling("Property"))
			{
				DeserializePropertyElement(reader, base.Output.FolderProperties);
			}
		}
	}

	internal void WritePropertyElement(XmlWriter writer, string key, string value)
	{
		writer.WriteStartElement("Property");
		writer.WriteAttributeString("Key", key);
		writer.WriteAttributeString("Value", value);
		writer.WriteEndElement();
	}

	internal void DeserializePropertyElement(XmlReader reader, IDictionary<string, string> propTable)
	{
		string attribute = reader.GetAttribute("Key");
		string attribute2 = reader.GetAttribute("Value");
		propTable.Add(attribute, attribute2);
	}
}
