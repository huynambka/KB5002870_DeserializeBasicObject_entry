using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class GetDataElementsRequest : RequestBase<GetDataElementsRequest.InputType, GetDataElementsRequest.OutputType>
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 68u);

		public Knowledge Knowledge { get; set; }

		public ulong DataElementQuotaInBytes { get; set; }

		public Filter TheFilter { get; set; }

		public bool AllowFragments { get; set; }

		public bool IncludeFilteredOutInKnowledge { get; set; }

		public VersionToken Version { get; set; }

		public bool UserContentEquivalentVersionOk { get; set; }

		public bool ReturnFileHash { get; set; }

		public bool CheckForFileExists { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			GetDataElementsRequest getDataElementsRequest = requestBatch.CreateRequest<GetDataElementsRequest>();
			getDataElementsRequest.Input = this;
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
			ushort num = 0;
			checked
			{
				num = (ushort)(num | (IncludeFilteredOutInKnowledge ? 2 : 0));
				num = (ushort)(num | (ReturnFileHash ? 16 : 0));
				num = (ushort)(num | (UserContentEquivalentVersionOk ? 8 : 0));
				num = (ushort)(num | (AllowFragments ? 1 : 0));
				num = (ushort)(num | (CheckForFileExists ? 32 : 0));
				ulong num2 = 0uL;
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(DataElementQuotaInBytes);
				num2 += 2;
				binarySerializationWriter.WriteBeginItemGroup(0, num2);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, DataElementQuotaInBytes);
				binarySerializationWriter.BinaryWriter.Write(num);
				if (Knowledge != null)
				{
					Knowledge.Serialize(writer, 2);
				}
				if (TheFilter != null)
				{
					TheFilter.Serialize(writer, 3);
				}
				if (Version != null)
				{
					Version.Serialize(writer, 4);
				}
				writer.Finish();
			}
		}

		public InputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)nextReader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					DataElementQuotaInBytes = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ushort num = binaryItemGroupReader.BinaryReader.ReadUInt16();
						AllowFragments = (num & 1) > 0;
						IncludeFilteredOutInKnowledge = (num & 2) > 0;
						UserContentEquivalentVersionOk = (num & 8) > 0;
						ReturnFileHash = (num & 0x10) > 0;
						CheckForFileExists = (num & 0x20) > 0;
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					Knowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					TheFilter = Filter.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 4:
					Version = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			Knowledge = ((source.Knowledge != null) ? ((Knowledge)source.Knowledge.Clone()) : null);
			DataElementQuotaInBytes = source.DataElementQuotaInBytes;
			TheFilter = ((source.TheFilter != null) ? ((Filter)source.TheFilter.Clone()) : null);
			AllowFragments = source.AllowFragments;
			IncludeFilteredOutInKnowledge = source.IncludeFilteredOutInKnowledge;
			Version = ((source.Version != null) ? ((VersionToken)source.Version.Clone()) : null);
			UserContentEquivalentVersionOk = source.UserContentEquivalentVersionOk;
			ReturnFileHash = source.ReturnFileHash;
			CheckForFileExists = source.CheckForFileExists;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 68u);

		public DataElementId StorageIndexId { get; set; }

		public Knowledge LearnedKnowledge { get; set; }

		public bool IsPartialResult { get; set; }

		public FileHash FileHash { get; set; }

		public bool UserContentEquivalentVersionReturned { get; set; }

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
				b = (byte)(b | (IsPartialResult ? 1 : 0));
				b = (byte)(b | (UserContentEquivalentVersionReturned ? 2 : 0));
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(StorageIndexId);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexId);
				binarySerializationWriter.BinaryWriter.Write(b);
				if (LearnedKnowledge != null)
				{
					LearnedKnowledge.Serialize(writer, 2);
				}
				if (FileHash != null)
				{
					FileHash.Serialize(writer, 3);
				}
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
					StorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						byte b = binaryItemGroupReader.BinaryReader.ReadByte();
						IsPartialResult = (b & 1) > 0;
						UserContentEquivalentVersionReturned = (b & 2) > 0;
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					LearnedKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					FileHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			StorageIndexId = source.StorageIndexId;
			LearnedKnowledge = ((source.LearnedKnowledge != null) ? ((Knowledge)source.LearnedKnowledge.Clone()) : null);
			IsPartialResult = source.IsPartialResult;
			FileHash = ((source.FileHash != null) ? ((FileHash)source.FileHash.Clone()) : null);
			UserContentEquivalentVersionReturned = source.UserContentEquivalentVersionReturned;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.GetDataElementsRequest;

	public override bool FailOnFileNotFound => true;

	public override bool TargetsSpecificPartition => true;
}
