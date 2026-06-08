using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt;

public class CellRequestBatchOption : RequestBatchOptionBase<CellRequestBatchOption.InputType, CellRequestBatchOption.OutputType>
{
	[AutoRandomFromFields]
	public class InputType : RequestBatchOptionInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public DataElementCollection RequestDataElementCollection { get; set; }

		public ExtendedGuidRange ReservedExtendedGuidRangeUsed { get; set; }

		public ArrayGuid TransferredExtendedGuidRangeGuidComponent { get; set; }

		public uint TransferredExtendedGuidRangeIntegerRangeStart { get; set; }

		public bool ReturnUploadedDataElementSerialNumbers { get; set; }

		public HashingScheme HashingScheme { get; set; }

		public bool RequestHashesInsteadOfData { get; set; }

		public bool ReturnUploadedDataElementHashes { get; set; }

		public bool ReturnDataElementHashes { get; set; }

		public bool ReturnVersionIdKnowledge { get; set; }

		public bool NonGenericSchema { get; set; }

		public CollabVectorClock CollabVectorClockUpdates { get; set; }

		public InputType()
		{
			RequestDataElementCollection = new DataElementCollection();
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<CellRequestBatchOption>().Input = this;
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
				b = (byte)(b | (RequestHashesInsteadOfData ? 2 : 0));
				b = (byte)(b | (ReturnUploadedDataElementSerialNumbers ? 1 : 0));
				b = (byte)(b | (ReturnDataElementHashes ? 8 : 0));
				b = (byte)(b | (ReturnVersionIdKnowledge ? 16 : 0));
				b = (byte)(b | (NonGenericSchema ? 32 : 0));
				b = (byte)(b | (ReturnUploadedDataElementHashes ? 4 : 0));
				ulong num = 0uL;
				num += ExtendedGuidRange.GetBinarySerializedSize(ReservedExtendedGuidRangeUsed);
				num += ArrayGuid.GetBinarySerializedSize(TransferredExtendedGuidRangeGuidComponent);
				num += UInt32BinarySerializer.GetBinarySerializedSize(TransferredExtendedGuidRangeIntegerRangeStart);
				num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)HashingScheme));
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ExtendedGuidRange.WriteToBinary(binarySerializationWriter.BinaryWriter, ReservedExtendedGuidRangeUsed);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, TransferredExtendedGuidRangeGuidComponent);
				UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, TransferredExtendedGuidRangeIntegerRangeStart);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)HashingScheme);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (RequestDataElementCollection != null)
			{
				RequestDataElementCollection.Serialize(writer, 2);
			}
			if (CollabVectorClockUpdates != null)
			{
				CollabVectorClockUpdates.Serialize(writer, 3);
			}
			writer.Finish();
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
					ReservedExtendedGuidRangeUsed = ExtendedGuidRange.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						TransferredExtendedGuidRangeGuidComponent = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							TransferredExtendedGuidRangeIntegerRangeStart = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								HashingScheme = (HashingScheme)checked((uint)num);
								if (binaryItemGroupReader.MoreItems)
								{
									byte b = binaryItemGroupReader.BinaryReader.ReadByte();
									ReturnUploadedDataElementSerialNumbers = (b & 1) > 0;
									RequestHashesInsteadOfData = (b & 2) > 0;
									ReturnUploadedDataElementHashes = (b & 4) > 0;
									ReturnDataElementHashes = (b & 8) > 0;
									ReturnVersionIdKnowledge = (b & 0x10) > 0;
									NonGenericSchema = (b & 0x20) > 0;
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			RequestDataElementCollection = new DataElementCollection();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					RequestDataElementCollection = DataElementCollection.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					CollabVectorClockUpdates = CollabVectorClock.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			RequestDataElementCollection = ((source.RequestDataElementCollection != null) ? ((DataElementCollection)source.RequestDataElementCollection.Clone()) : null);
			ReservedExtendedGuidRangeUsed = source.ReservedExtendedGuidRangeUsed;
			TransferredExtendedGuidRangeGuidComponent = source.TransferredExtendedGuidRangeGuidComponent;
			TransferredExtendedGuidRangeIntegerRangeStart = source.TransferredExtendedGuidRangeIntegerRangeStart;
			ReturnUploadedDataElementSerialNumbers = source.ReturnUploadedDataElementSerialNumbers;
			HashingScheme = source.HashingScheme;
			RequestHashesInsteadOfData = source.RequestHashesInsteadOfData;
			ReturnUploadedDataElementHashes = source.ReturnUploadedDataElementHashes;
			ReturnDataElementHashes = source.ReturnDataElementHashes;
			ReturnVersionIdKnowledge = source.ReturnVersionIdKnowledge;
			NonGenericSchema = source.NonGenericSchema;
			CollabVectorClockUpdates = ((source.CollabVectorClockUpdates != null) ? ((CollabVectorClock)source.CollabVectorClockUpdates.Clone()) : null);
		}

		public override object Clone()
		{
			return new InputType(this);
		}
	}

	[AutoRandomFromFields]
	public class OutputType : RequestBatchOptionOutputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 1u);

		public DataElementCollection ResponseDataElementCollection { get; set; }

		public OutputType()
		{
			ResponseDataElementCollection = new DataElementCollection();
		}

		public override void AddToOptionCollection(RequestBatchOptionCollection optionCollection)
		{
			optionCollection.Option<CellRequestBatchOption>().Output = this;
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
			if (ResponseDataElementCollection != null)
			{
				ResponseDataElementCollection.Serialize(writer, 2);
			}
			writer.Finish();
		}

		public OutputType(PolymorphicTypeSerializationReader polyReader)
			: base(polyReader)
		{
			SerializationReader nextReader = polyReader.GetNextReader();
			nextReader.SkipRemainingItemGroups();
			ResponseDataElementCollection = new DataElementCollection();
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					ResponseDataElementCollection = DataElementCollection.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ResponseDataElementCollection = ((source.ResponseDataElementCollection != null) ? ((DataElementCollection)source.ResponseDataElementCollection.Clone()) : null);
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestBatchOptionKind Kind => RequestBatchOptionKind.CellRequestBatchOption;

	public CellRequestBatchOption()
	{
	}

	protected CellRequestBatchOption(CellRequestBatchOption source)
		: base((RequestBatchOptionBase<InputType, OutputType>)source)
	{
	}

	public override object Clone()
	{
		return new CellRequestBatchOption(this);
	}
}
