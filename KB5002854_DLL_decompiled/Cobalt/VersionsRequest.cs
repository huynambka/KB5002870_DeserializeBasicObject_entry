using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Request(RequestCategory.DocMetaInfoAndVersions)]
[RequestSupportsCProtocol]
public class VersionsRequest : RequestBase<VersionsRequest.InputType, VersionsRequest.OutputType>, IDocMetaInfoAndVersionsRequest
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 59u);

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			VersionsRequest versionsRequest = requestBatch.CreateRequest<VersionsRequest>();
			versionsRequest.Input = this;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 59u);

		public string Id { get; set; }

		public bool Enabled { get; set; }

		public string Url { get; set; }

		public List<ServerVersion> Versions { get; set; }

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
			byte b = 0;
			checked
			{
				b = (byte)(b | (Enabled ? 1 : 0));
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Id);
				num += StringBinarySerializer.GetBinarySerializedSize(Url);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Id);
				StringBinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Url);
				binarySerializationWriter.BinaryWriter.Write(b);
				writer.WriteBeginElement(2);
				if (Versions != null)
				{
					foreach (ServerVersion version in Versions)
					{
						version?.Serialize(writer, 1, 0);
					}
				}
				writer.WriteEndElement();
				writer.Finish();
			}
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					Id = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						Url = StringBinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							Enabled = (b & 1) > 0;
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			Versions = new List<ServerVersion>();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId != 2)
				{
					continue;
				}
				List<ServerVersion> list = new List<ServerVersion>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						ServerVersion item = ServerVersion.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				Versions = list;
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Id = ((source.Id != null) ? ((string)source.Id.Clone()) : null);
			Enabled = source.Enabled;
			Url = ((source.Url != null) ? ((string)source.Url.Clone()) : null);
			Versions = source.Versions.ToList();
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public static class StringConstants
	{
		public const string GetVersionsResponse = "GetVersionsResponse";

		public const string GetVersionsResult = "GetVersionsResult";

		public const string Result = "result";

		public const string Results = "results";

		public const string List = "list";

		public const string Id = "id";

		public const string Versioning = "versioning";

		public const string Enabled = "enabled";

		public const string Settings = "settings";

		public const string UrlVersions = "url";

		public const string Versions = "version";

		public const string Created = "created";

		public const string CreatedBy = "createdBy";

		public const string CreatedRaw = "createdRaw";

		public const string CreatedByName = "createdByName";

		public const string Size = "size";

		public const string Comments = "comments";
	}

	public override RequestKind Kind => RequestKind.VersionsRequest;

	public override bool FailOnFileNotFound => true;

	public void SerializeOutput(XmlWriter writer)
	{
		writer.WriteStartElement("GetVersionsResponse");
		writer.WriteStartElement("GetVersionsResult");
		writer.WriteStartElement("results");
		writer.WriteStartElement("list");
		writer.WriteAttributeString("id", base.Output.Id);
		writer.WriteEndElement();
		writer.WriteStartElement("versioning");
		writer.WriteAttributeString("enabled", base.Output.Enabled ? "1" : "0");
		writer.WriteEndElement();
		writer.WriteStartElement("settings");
		writer.WriteAttributeString("url", base.Output.Url);
		writer.WriteEndElement();
		foreach (ServerVersion version in base.Output.Versions)
		{
			version.SerializeOutput(writer);
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public void DeserializeOutput(XmlReader reader)
	{
		base.Output = new OutputType();
		reader.ReadToDescendant("GetVersionsResponse");
		reader.ReadToDescendant("GetVersionsResult");
		reader.ReadToDescendant("results");
		reader.ReadToDescendant("list");
		base.Output.Id = reader.GetAttribute("id");
		reader.ReadToFollowing("versioning");
		string attribute = reader.GetAttribute("enabled");
		if (!bool.TryParse(attribute, out var result))
		{
			base.Output.Enabled = int.Parse(attribute) != 0;
		}
		else
		{
			base.Output.Enabled = result;
		}
		reader.ReadToFollowing("settings");
		base.Output.Url = reader.GetAttribute("url");
		base.Output.Versions = new List<ServerVersion>();
		while (reader.ReadToFollowing("result"))
		{
			ServerVersion serverVersion = new ServerVersion();
			serverVersion.DeserializeOutput(reader);
			base.Output.Versions.Add(serverVersion);
		}
	}
}
