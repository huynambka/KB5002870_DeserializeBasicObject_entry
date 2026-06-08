using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.QueryChangesRequest;
using Cobalt.StreamObjects.QueryDiagnosticStorageDumpRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class QueryDiagnosticStorageDumpRequest : RequestBase<QueryDiagnosticStorageDumpRequest.InputType, QueryDiagnosticStorageDumpRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 38u);

		public ArrayGuid DumpFormatId { get; set; }

		public ulong CoherencyId { get; set; }

		public ulong StartPoint { get; set; }

		public ulong Quota { get; set; }

		public VersionToken Version { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			QueryDiagnosticStorageDumpRequest queryDiagnosticStorageDumpRequest = requestBatch.CreateRequest<QueryDiagnosticStorageDumpRequest>();
			queryDiagnosticStorageDumpRequest.Input = this;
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
				num += ArrayGuid.GetBinarySerializedSize(DumpFormatId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CoherencyId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(StartPoint);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Quota);
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				ArrayGuid.WriteToBinary(binarySerializationWriter.BinaryWriter, DumpFormatId);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyId);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, StartPoint);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Quota);
				if (Version != null)
				{
					Version.Serialize(writer, 2);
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
					DumpFormatId = ArrayGuid.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CoherencyId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							StartPoint = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								Quota = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				int elementId = serializationReader.ElementId;
				if (elementId == 2)
				{
					Version = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			DumpFormatId = source.DumpFormatId;
			CoherencyId = source.CoherencyId;
			StartPoint = source.StartPoint;
			Quota = source.Quota;
			Version = ((source.Version != null) ? ((VersionToken)source.Version.Clone()) : null);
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 38u);

		public Atom Dump { get; set; }

		public ulong CoherencyId { get; set; }

		public ulong NextStartPoint { get; set; }

		public bool IsPartialResult { get; set; }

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
				ulong num = 0uL;
				num += Atom.GetBinarySerializedSize(Dump);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CoherencyId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(NextStartPoint);
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Dump);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, CoherencyId);
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, NextStartPoint);
				binarySerializationWriter.BinaryWriter.Write(b);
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
					Dump = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						CoherencyId = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							NextStartPoint = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							if (binaryItemGroupReader.MoreItems)
							{
								byte b = binaryItemGroupReader.BinaryReader.ReadByte();
								IsPartialResult = (b & 1) > 0;
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			Dump = ((source.Dump != null) ? ((Atom)source.Dump.Clone()) : null);
			CoherencyId = source.CoherencyId;
			NextStartPoint = source.NextStartPoint;
			IsPartialResult = source.IsPartialResult;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public static readonly ArrayGuid HostBlobStoreFormatId = new ArrayGuid("9668A16E-F036-4B5B-9C6B-3E1266BDFBE2");

	public static readonly ArrayGuid HostBlobStoreWithMultiSessionFormatId = new ArrayGuid("07E7BE3B-0D1A-43AF-801D-D671C288A5D5");

	public override RequestKind Kind => RequestKind.QueryDiagnosticStorageDumpRequest;

	public override bool FailOnFileNotFound => true;

	public override bool TargetsSpecificPartition => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.QueryDiagnosticStorageDump;

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new QueryDiagnosticStorageDumpRequestSO
		{
			DumpFormat = base.Input.DumpFormatId,
			CoherencyId = base.Input.CoherencyId,
			Quota = base.Input.Quota,
			StartPoint = base.Input.StartPoint
		});
		if (base.Input.Version != null)
		{
			VersionToken version = base.Input.Version;
			MajorMinorVersionToken majorMinorVersionToken = version as MajorMinorVersionToken;
			if (majorMinorVersionToken != null)
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO = new QueryChangesRequestVersioningSO();
				queryChangesRequestVersioningSO.MajorVersion = majorMinorVersionToken.Major;
				queryChangesRequestVersioningSO.MinorVersion = majorMinorVersionToken.Minor;
				QueryChangesRequestVersioningSO streamObject = queryChangesRequestVersioningSO;
				streamObjectWriter.WriteSingle(streamObject);
			}
			else
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO2 = new QueryChangesRequestVersioningSO();
				queryChangesRequestVersioningSO2.VersionToken = base.Input.Version.Serialize();
				QueryChangesRequestVersioningSO streamObject2 = queryChangesRequestVersioningSO2;
				streamObjectWriter.WriteSingle(streamObject2);
			}
		}
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		streamObjectWriter.WriteSingle(new QueryDiagnosticStorageDumpResponseSO
		{
			Dump = base.Output.Dump,
			CoherencyId = base.Output.CoherencyId,
			IsPartialResult = base.Output.IsPartialResult,
			NextStartPoint = base.Output.NextStartPoint,
			ReservedMustBeZero = 0uL
		});
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 114u:
			{
				QueryDiagnosticStorageDumpRequestSO queryDiagnosticStorageDumpRequestSO = parser.Current<QueryDiagnosticStorageDumpRequestSO>();
				inputType.DumpFormatId = queryDiagnosticStorageDumpRequestSO.DumpFormat;
				inputType.CoherencyId = queryDiagnosticStorageDumpRequestSO.CoherencyId;
				inputType.StartPoint = queryDiagnosticStorageDumpRequestSO.StartPoint;
				inputType.Quota = queryDiagnosticStorageDumpRequestSO.Quota;
				break;
			}
			case 131u:
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
				break;
			}
			case 48u:
			{
				QueryChangesRequestVersioningSO queryChangesRequestVersioningSO = parser.Current<QueryChangesRequestVersioningSO>();
				if (queryChangesRequestVersioningSO.VersionToken != null && queryChangesRequestVersioningSO.VersionToken.Length > 0)
				{
					inputType.Version = VersionToken.Deserialize(queryChangesRequestVersioningSO.VersionToken);
				}
				else if (queryChangesRequestVersioningSO.MajorVersion != 0 || queryChangesRequestVersioningSO.MinorVersion != 0)
				{
					inputType.Version = new MajorMinorVersionToken(queryChangesRequestVersioningSO.MajorVersion, queryChangesRequestVersioningSO.MinorVersion);
				}
				break;
			}
			}
		}
		base.Input = inputType;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			uint typeIdOfCurrent = parser.TypeIdOfCurrent;
			if (typeIdOfCurrent == 115)
			{
				QueryDiagnosticStorageDumpResponseSO queryDiagnosticStorageDumpResponseSO = parser.Current<QueryDiagnosticStorageDumpResponseSO>();
				outputType.Dump = queryDiagnosticStorageDumpResponseSO.Dump;
				outputType.CoherencyId = queryDiagnosticStorageDumpResponseSO.CoherencyId;
				outputType.NextStartPoint = queryDiagnosticStorageDumpResponseSO.NextStartPoint;
				outputType.IsPartialResult = queryDiagnosticStorageDumpResponseSO.IsPartialResult;
			}
		}
		base.Output = outputType;
	}
}
