using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamObjects;
using Cobalt.StreamObjects.BinaryProtocol;
using Cobalt.StreamObjects.PutChangesRequest;

namespace Cobalt;

[Request(RequestCategory.Cell)]
[RequestSupportsCProtocol]
public class PutChangesRequest : RequestBase<PutChangesRequest.InputType, PutChangesRequest.OutputType>, BinaryProtocol.IRequestStreamObjectSerialization
{
	[AutoRandomEnum]
	public enum Type : uint
	{
		Single,
		Partial,
		LastPartial
	}

	public class Telemetry : RequestSpecificTelemetry
	{
		public bool NoChanges { get; private set; }

		public bool IsPartialUpload { get; private set; }

		public bool NewMrtSupported { get; private set; }

		public bool IsPartialMrt { get; private set; }

		public bool IsLastPartialMrt { get; private set; }

		public bool ImplyNullExpectedIfNoMapping { get; private set; }

		public bool RequireStorageMappingsRooted { get; private set; }

		public bool FavorCoherencyFailureOverNotFound { get; private set; }

		public bool ExtendedCoherencyUpdate { get; private set; }

		public bool ReturnAppliedStorageIndexIdEntries { get; private set; }

		public bool ReturnDataElementsAdded { get; private set; }

		public bool CheckForIdReuse { get; private set; }

		public bool CoherencyCheckOnlyAppliedIndexEntries { get; private set; }

		public bool FullFileReplacePut { get; private set; }

		public VersioningBehavior RequestedVersioningBehavior { get; private set; }

		public ulong OldFileSize { get; private set; }

		public ulong NewFileSize { get; private set; }

		public ulong MrtId { get; private set; }

		public ulong MrtSequenceNumber { get; private set; }

		public ulong RequestStreamSize { get; set; }

		public ulong TotalBlobsRead { get; private set; }

		public ulong TotalBytesRead { get; private set; }

		public ulong TotalBlobsWritten { get; private set; }

		public ulong TotalBytesWritten { get; private set; }

		public ulong TotalBlobsDeleted { get; private set; }

		public Telemetry(PutChangesRequest request)
		{
			IsPartialMrt = request.Input.PutChangesType != Type.Single;
			IsLastPartialMrt = request.Input.PutChangesType == Type.LastPartial;
			ImplyNullExpectedIfNoMapping = request.Input.ImplyNullExpectedIfNoMapping;
			RequireStorageMappingsRooted = request.Input.RequireStorageMappingsRooted;
			FavorCoherencyFailureOverNotFound = request.Input.FavorCoherencyFailureOverNotFound;
			ExtendedCoherencyUpdate = request.Input.ExtendedCoherencyUpdate;
			ReturnAppliedStorageIndexIdEntries = request.Input.ReturnAppliedStorageIndexIdEntries;
			ReturnDataElementsAdded = request.Input.ReturnDataElementsAdded;
			CheckForIdReuse = request.Input.CheckForIdReuse;
			CoherencyCheckOnlyAppliedIndexEntries = request.Input.CoherencyCheckOnlyAppliedIndexEntries;
			FullFileReplacePut = request.Input.FullFileReplacePut;
			RequestedVersioningBehavior = request.Input.RequestedVersioningBehavior;
			CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
			checked
			{
				if (metrics != null)
				{
					OldFileSize = (metrics.OldFileSize.HasValue ? ((ulong)metrics.OldFileSize.Value) : 0);
					NewFileSize = (metrics.NewFileSize.HasValue ? ((ulong)metrics.NewFileSize.Value) : 0);
					IsPartialUpload = metrics.WasPartialRequest;
					MrtId = metrics.MrtId;
					MrtSequenceNumber = metrics.MrtSequenceNumber;
					NoChanges = metrics.NoChanges;
					NewMrtSupported = metrics.WasMultiSessionTransactionSupported;
					RequestStreamSize = (ulong)metrics.RequestStreamSize;
				}
				HostBlobStoreMetrics metrics2 = request.GetMetrics<HostBlobStoreMetrics>();
				if (metrics2 != null)
				{
					TotalBlobsRead = (ulong)(metrics2.ReadBlobsFound + metrics2.ChangeQueriedBlobs);
					TotalBytesRead = metrics2.ReadBlobBytes + metrics2.ChangeQueriedBlobBytes;
					TotalBlobsWritten = (ulong)metrics2.WrittenBlobs;
					TotalBytesWritten = metrics2.WrittenBlobBytes;
					TotalBlobsDeleted = (ulong)metrics2.DeletedBlobs;
				}
			}
		}

		public static Telemetry Deserialize(SerializationReader reader)
		{
			PutChangesRequestTelemetryElement element = PutChangesRequestTelemetryElement.Deserialize(reader);
			return new Telemetry(element);
		}

		public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
		{
			writer.Write(new PutChangesRequestTelemetryElement
			{
				NoChanges = NoChanges,
				IsPartialUpload = IsPartialUpload,
				NewMrtSupported = NewMrtSupported,
				IsPartialMrt = IsPartialMrt,
				IsLastPartialMrt = IsLastPartialMrt,
				ImplyNullExpectedIfNoMapping = ImplyNullExpectedIfNoMapping,
				RequireStorageMappingsRooted = RequireStorageMappingsRooted,
				FavorCoherencyFailureOverNotFound = FavorCoherencyFailureOverNotFound,
				ExtendedCoherencyUpdate = ExtendedCoherencyUpdate,
				ReturnAppliedStorageIndexIdEntries = ReturnAppliedStorageIndexIdEntries,
				ReturnDataElementsAdded = ReturnDataElementsAdded,
				CheckForIdReuse = CheckForIdReuse,
				CoherencyCheckOnlyAppliedIndexEntries = CoherencyCheckOnlyAppliedIndexEntries,
				FullFileReplacePut = FullFileReplacePut,
				OldFileSize = OldFileSize,
				NewFileSize = NewFileSize,
				MrtId = MrtId,
				MrtSequenceNumber = MrtSequenceNumber,
				TotalBlobsRead = TotalBlobsRead,
				TotalBytesRead = TotalBytesRead,
				TotalBlobsWritten = TotalBlobsWritten,
				TotalBytesWritten = TotalBytesWritten,
				TotalBlobsDeleted = TotalBlobsDeleted,
				RequestStreamSize = RequestStreamSize,
				RequestedVersioningBehavior = RequestedVersioningBehavior
			}, idOfRootElement);
		}

		protected Telemetry(PutChangesRequestTelemetryElement element)
		{
			NoChanges = element.NoChanges;
			IsPartialUpload = element.IsPartialUpload;
			NewMrtSupported = element.NewMrtSupported;
			IsPartialMrt = element.IsPartialMrt;
			IsLastPartialMrt = element.IsLastPartialMrt;
			ImplyNullExpectedIfNoMapping = element.ImplyNullExpectedIfNoMapping;
			RequireStorageMappingsRooted = element.RequireStorageMappingsRooted;
			FavorCoherencyFailureOverNotFound = element.FavorCoherencyFailureOverNotFound;
			ExtendedCoherencyUpdate = element.ExtendedCoherencyUpdate;
			ReturnAppliedStorageIndexIdEntries = element.ReturnAppliedStorageIndexIdEntries;
			ReturnDataElementsAdded = element.ReturnDataElementsAdded;
			CheckForIdReuse = element.CheckForIdReuse;
			CoherencyCheckOnlyAppliedIndexEntries = element.CoherencyCheckOnlyAppliedIndexEntries;
			FullFileReplacePut = element.FullFileReplacePut;
			OldFileSize = element.OldFileSize;
			NewFileSize = element.NewFileSize;
			MrtId = element.MrtId;
			MrtSequenceNumber = element.MrtSequenceNumber;
			TotalBlobsRead = element.TotalBlobsRead;
			TotalBytesRead = element.TotalBytesRead;
			TotalBlobsWritten = element.TotalBlobsWritten;
			TotalBytesWritten = element.TotalBytesWritten;
			TotalBlobsDeleted = element.TotalBlobsDeleted;
			RequestStreamSize = element.RequestStreamSize;
			RequestedVersioningBehavior = element.RequestedVersioningBehavior;
		}

		public override object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("NoChanges", NoChanges);
			diagnosticDumpTable.AddRow("IsPartialUpload", IsPartialUpload);
			diagnosticDumpTable.AddRow("NewMrtSupported", NewMrtSupported);
			diagnosticDumpTable.AddRow("IsPartialMrt", IsPartialMrt);
			diagnosticDumpTable.AddRow("IsLastPartialMrt", IsLastPartialMrt);
			diagnosticDumpTable.AddRow("ImplyNullExpectedIfNoMapping", ImplyNullExpectedIfNoMapping);
			diagnosticDumpTable.AddRow("RequireStorageMappingsRooted", RequireStorageMappingsRooted);
			diagnosticDumpTable.AddRow("FavorCoherencyFailureOverNotFound", FavorCoherencyFailureOverNotFound);
			diagnosticDumpTable.AddRow("ExtendedCoherencyUpdate", ExtendedCoherencyUpdate);
			diagnosticDumpTable.AddRow("ReturnAppliedStorageIndexIdEntries", ReturnAppliedStorageIndexIdEntries);
			diagnosticDumpTable.AddRow("ReturnDataElementsAdded", ReturnDataElementsAdded);
			diagnosticDumpTable.AddRow("CheckForIdReuse", CheckForIdReuse);
			diagnosticDumpTable.AddRow("CoherencyCheckOnlyAppliedIndexEntries", CoherencyCheckOnlyAppliedIndexEntries);
			diagnosticDumpTable.AddRow("FullFileReplacePut", FullFileReplacePut);
			diagnosticDumpTable.AddRow("OldFileSize", OldFileSize);
			diagnosticDumpTable.AddRow("NewFileSize", NewFileSize);
			diagnosticDumpTable.AddRow("MrtId", MrtId);
			diagnosticDumpTable.AddRow("MrtSequenceNumber", MrtSequenceNumber);
			diagnosticDumpTable.AddRow("TotalBlobsRead", TotalBlobsRead);
			diagnosticDumpTable.AddRow("TotalBytesRead", TotalBytesRead);
			diagnosticDumpTable.AddRow("TotalBlobsWritten", TotalBlobsWritten);
			diagnosticDumpTable.AddRow("TotalBytesWritten", TotalBytesWritten);
			diagnosticDumpTable.AddRow("TotalBlobsDeleted", TotalBlobsDeleted);
			diagnosticDumpTable.AddRow("RequestStreamSize", RequestStreamSize);
			return diagnosticDumpTable;
		}
	}

	[AutoRandomFromFields]
	[RequestInput]
	public class InputType : RequestInputData
	{
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 34u);

		public DataElementId StorageIndexId { get; set; }

		public DataElementId StorageIndexIdExpected { get; set; }

		public bool ImplyNullExpectedIfNoMapping { get; set; }

		public bool RequireStorageMappingsRooted { get; set; }

		public bool FavorCoherencyFailureOverNotFound { get; set; }

		public bool ExtendedCoherencyUpdate { get; set; }

		public Knowledge ClientKnowledge { get; set; }

		public Type PutChangesType { get; set; }

		public LockId? LockId { get; set; }

		public bool ReturnAppliedStorageIndexIdEntries { get; set; }

		public bool ReturnDataElementsAdded { get; set; }

		public bool CheckForIdReuse { get; set; }

		public bool CoherencyCheckOnlyAppliedIndexEntries { get; set; }

		public bool FullFileReplacePut { get; set; }

		public FileHash ExpectedFinalDataHash { get; set; }

		public VersioningBehavior RequestedVersioningBehavior { get; set; }

		public ImmutableList<ContentProperty> ContentPropertiesToUpdate { get; set; }

		public InputType()
		{
		}

		public override void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId)
		{
			PutChangesRequest putChangesRequest = requestBatch.CreateRequest<PutChangesRequest>();
			putChangesRequest.Input = this;
		}

		protected override void Serialize(PolymorphicTypeSerializationWriter polyWriter)
		{
			//IL_0205: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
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
				num = (ushort)(num | (CoherencyCheckOnlyAppliedIndexEntries ? 128 : 0));
				num = (ushort)(num | (ImplyNullExpectedIfNoMapping ? 1 : 0));
				num = (ushort)(num | (ReturnDataElementsAdded ? 32 : 0));
				num = (ushort)(num | (RequireStorageMappingsRooted ? 2 : 0));
				num = (ushort)(num | (FullFileReplacePut ? 256 : 0));
				num = (ushort)(num | (ReturnAppliedStorageIndexIdEntries ? 16 : 0));
				num = (ushort)(num | (CheckForIdReuse ? 64 : 0));
				num = (ushort)(num | (ExtendedCoherencyUpdate ? 8 : 0));
				num = (ushort)(num | (FavorCoherencyFailureOverNotFound ? 4 : 0));
				ulong num2 = 0uL;
				num2 += DataElementId.GetBinarySerializedSize(StorageIndexId);
				num2 += DataElementId.GetBinarySerializedSize(StorageIndexIdExpected);
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)PutChangesType));
				num2++;
				if (LockId.HasValue)
				{
					num2 += Cobalt.Base.LockId.GetBinarySerializedSize(LockId.Value);
				}
				num2 += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)RequestedVersioningBehavior));
				num2 += 2;
				binarySerializationWriter.WriteBeginItemGroup(0, num2);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexId);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, StorageIndexIdExpected);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)PutChangesType);
			if (LockId.HasValue)
			{
				binarySerializationWriter.BinaryWriter.Write((byte)1);
				Cobalt.Base.LockId.WriteToBinary(binarySerializationWriter.BinaryWriter, LockId.Value);
			}
			else
			{
				binarySerializationWriter.BinaryWriter.Write((byte)0);
			}
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)RequestedVersioningBehavior);
			binarySerializationWriter.BinaryWriter.Write(num);
			if (ClientKnowledge != null)
			{
				ClientKnowledge.Serialize(writer, 2);
			}
			if (ExpectedFinalDataHash != null)
			{
				ExpectedFinalDataHash.Serialize(writer, 3);
			}
			writer.WriteBeginElement(4);
			if (ContentPropertiesToUpdate != null)
			{
				Enumerator<ContentProperty> enumerator = ContentPropertiesToUpdate.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current?.Serialize(writer, 1, 0);
					}
				}
				finally
				{
					((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
				}
			}
			writer.WriteEndElement();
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
					StorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						StorageIndexIdExpected = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							PutChangesType = (Type)checked((uint)num);
							if (binaryItemGroupReader.MoreItems)
							{
								if (binaryItemGroupReader.BinaryReader.ReadByte() > 0)
								{
									LockId = Cobalt.Base.LockId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
								}
								if (binaryItemGroupReader.MoreItems)
								{
									ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
									RequestedVersioningBehavior = (VersioningBehavior)checked((uint)num2);
									if (binaryItemGroupReader.MoreItems)
									{
										ushort num3 = binaryItemGroupReader.BinaryReader.ReadUInt16();
										ImplyNullExpectedIfNoMapping = (num3 & 1) > 0;
										RequireStorageMappingsRooted = (num3 & 2) > 0;
										FavorCoherencyFailureOverNotFound = (num3 & 4) > 0;
										ExtendedCoherencyUpdate = (num3 & 8) > 0;
										ReturnAppliedStorageIndexIdEntries = (num3 & 0x10) > 0;
										ReturnDataElementsAdded = (num3 & 0x20) > 0;
										CheckForIdReuse = (num3 & 0x40) > 0;
										CoherencyCheckOnlyAppliedIndexEntries = (num3 & 0x80) > 0;
										FullFileReplacePut = (num3 & 0x100) > 0;
									}
								}
							}
						}
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
			ContentPropertiesToUpdate = ImmutableList<ContentProperty>.Empty;
			SerializationReader serializationReader;
			while ((serializationReader = nextReader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 2:
					ClientKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					ExpectedFinalDataHash = FileHash.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 4:
				{
					Builder<ContentProperty> val = ImmutableList.CreateBuilder<ContentProperty>();
					serializationReader.SkipRemainingItemGroups();
					SerializationReader serializationReader2;
					while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
					{
						if (serializationReader2.ElementId == 1)
						{
							ContentProperty contentProperty = ContentProperty.Deserialize((BinarySerializationReader)serializationReader2);
							val.Add(contentProperty);
						}
					}
					ContentPropertiesToUpdate = val.ToImmutable();
					break;
				}
				}
			}
		}

		protected InputType(InputType source)
			: base(source)
		{
			StorageIndexId = source.StorageIndexId;
			StorageIndexIdExpected = source.StorageIndexIdExpected;
			ImplyNullExpectedIfNoMapping = source.ImplyNullExpectedIfNoMapping;
			RequireStorageMappingsRooted = source.RequireStorageMappingsRooted;
			FavorCoherencyFailureOverNotFound = source.FavorCoherencyFailureOverNotFound;
			ExtendedCoherencyUpdate = source.ExtendedCoherencyUpdate;
			ClientKnowledge = ((source.ClientKnowledge != null) ? ((Knowledge)source.ClientKnowledge.Clone()) : null);
			PutChangesType = source.PutChangesType;
			LockId = source.LockId;
			ReturnAppliedStorageIndexIdEntries = source.ReturnAppliedStorageIndexIdEntries;
			ReturnDataElementsAdded = source.ReturnDataElementsAdded;
			CheckForIdReuse = source.CheckForIdReuse;
			CoherencyCheckOnlyAppliedIndexEntries = source.CoherencyCheckOnlyAppliedIndexEntries;
			FullFileReplacePut = source.FullFileReplacePut;
			ExpectedFinalDataHash = ((source.ExpectedFinalDataHash != null) ? ((FileHash)source.ExpectedFinalDataHash.Clone()) : null);
			RequestedVersioningBehavior = source.RequestedVersioningBehavior;
			ContentPropertiesToUpdate = source.ContentPropertiesToUpdate;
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
		public override uint TypeId => IdSpaceUtils.CombineWithInteger32(IdSpace.Core, 34u);

		public Knowledge ResultantKnowledge { get; set; }

		public DataElementId AppliedStorageIndexId { get; set; }

		public ImmutableList<DataElementId> DataElementsAdd { get; set; }

		public VersionToken PreChangeVersionToken { get; set; }

		public bool PreChangeVersionTokenIsRestorable { get; set; }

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
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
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
				b = (byte)(b | (PreChangeVersionTokenIsRestorable ? 1 : 0));
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(AppliedStorageIndexId);
				if (DataElementsAdd != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((uint)DataElementsAdd.Count);
					Enumerator<DataElementId> enumerator = DataElementsAdd.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							DataElementId current = enumerator.Current;
							num += DataElementId.GetBinarySerializedSize(current);
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				num++;
				binarySerializationWriter.WriteBeginItemGroup(0, num);
				DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, AppliedStorageIndexId);
				if (DataElementsAdd != null)
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)DataElementsAdd.Count);
					Enumerator<DataElementId> enumerator2 = DataElementsAdd.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							DataElementId current2 = enumerator2.Current;
							DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, current2);
						}
					}
					finally
					{
						((IDisposable)enumerator2/*cast due to .constrained prefix*/).Dispose();
					}
				}
				else
				{
					UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
				}
				binarySerializationWriter.BinaryWriter.Write(b);
				if (ResultantKnowledge != null)
				{
					ResultantKnowledge.Serialize(writer, 2);
				}
				if (PreChangeVersionToken != null)
				{
					PreChangeVersionToken.Serialize(writer, 3);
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
					AppliedStorageIndexId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Builder<DataElementId> val = ImmutableList.CreateBuilder<DataElementId>();
						for (ulong num2 = 0uL; num2 < num; num2 = checked(num2 + 1))
						{
							DataElementId dataElementId = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							val.Add(dataElementId);
						}
						DataElementsAdd = val.ToImmutable();
						if (binaryItemGroupReader.MoreItems)
						{
							byte b = binaryItemGroupReader.BinaryReader.ReadByte();
							PreChangeVersionTokenIsRestorable = (b & 1) > 0;
						}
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
					ResultantKnowledge = Knowledge.Deserialize((BinarySerializationReader)serializationReader);
					break;
				case 3:
					PreChangeVersionToken = VersionToken.Deserialize((BinarySerializationReader)serializationReader);
					break;
				}
			}
		}

		protected OutputType(OutputType source)
			: base(source)
		{
			ResultantKnowledge = ((source.ResultantKnowledge != null) ? ((Knowledge)source.ResultantKnowledge.Clone()) : null);
			AppliedStorageIndexId = source.AppliedStorageIndexId;
			DataElementsAdd = source.DataElementsAdd;
			PreChangeVersionToken = ((source.PreChangeVersionToken != null) ? ((VersionToken)source.PreChangeVersionToken.Clone()) : null);
			PreChangeVersionTokenIsRestorable = source.PreChangeVersionTokenIsRestorable;
		}

		public override object Clone()
		{
			return new OutputType(this);
		}
	}

	public override RequestKind Kind => RequestKind.PutChangesRequest;

	public override bool FailOnFileNotFound => false;

	public override bool TargetsSpecificPartition => true;

	public override bool HasSideEffects => true;

	public BinaryProtocol.BinaryRequestType BinaryRequestType => BinaryProtocol.BinaryRequestType.PutChanges;

	public override RequestSpecificTelemetry GetRequestSpecificTelemetry()
	{
		return new Telemetry(this);
	}

	public void SerializeRequestToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		PutChangesRequestSO putChangesRequestSO = new PutChangesRequestSO();
		putChangesRequestSO.StorageIndexId = base.Input.StorageIndexId;
		putChangesRequestSO.StorageIndexIdExpected = base.Input.StorageIndexIdExpected;
		putChangesRequestSO.ImplyNullExpectedIfNoMapping = base.Input.ImplyNullExpectedIfNoMapping;
		putChangesRequestSO.Partial = base.Input.PutChangesType == Type.Partial;
		putChangesRequestSO.PartialLast = base.Input.PutChangesType == Type.LastPartial;
		putChangesRequestSO.FavorCoherencyFailureOverNotFound = base.Input.FavorCoherencyFailureOverNotFound;
		putChangesRequestSO.ExecuteSequentiallyAndAbortOnFailure = false;
		putChangesRequestSO.MultiRequestPutHint = false;
		putChangesRequestSO.ExtendedCoherencyUpdate = base.Input.ExtendedCoherencyUpdate;
		PutChangesRequestSO streamObject = putChangesRequestSO;
		streamObjectWriter.WriteSingle(streamObject);
		if (base.Input.ReturnAppliedStorageIndexIdEntries || base.Input.ReturnDataElementsAdded || base.Input.CheckForIdReuse || base.Input.CoherencyCheckOnlyAppliedIndexEntries || base.Input.FullFileReplacePut || base.Input.RequireStorageMappingsRooted || base.Input.RequestedVersioningBehavior != VersioningBehavior.Default)
		{
			streamObjectWriter.WriteSingle(new PutChangesRequestAdditionalFlagsSO
			{
				ReturnAppliedStorageIndexIdEntries = base.Input.ReturnAppliedStorageIndexIdEntries,
				ReturnDataElementsAdded = base.Input.ReturnDataElementsAdded,
				CheckForIdReuse = base.Input.CheckForIdReuse,
				CoherencyCheckOnlyAppliedIndexEntries = base.Input.CoherencyCheckOnlyAppliedIndexEntries,
				FullFileReplacePut = base.Input.FullFileReplacePut,
				RequireStorageMappingsRooted = base.Input.RequireStorageMappingsRooted,
				ReservedMustBeZero = 0uL,
				RequestedVersioningBehavior = (uint)base.Input.RequestedVersioningBehavior
			});
		}
		if (base.Input.LockId.HasValue)
		{
			PutChangesLockIdSO putChangesLockIdSO = new PutChangesLockIdSO();
			putChangesLockIdSO.LockId = base.Input.LockId.Value;
			PutChangesLockIdSO putChangesLockIdSO2 = putChangesLockIdSO;
			Guid? guid = base.Input.LockId.Value.ToGuid();
			if (guid.HasValue)
			{
				putChangesLockIdSO2.LockIdGuid = new ArrayGuid(guid.Value);
			}
			streamObjectWriter.WriteSingle(putChangesLockIdSO2);
		}
		if (base.Input.ClientKnowledge != null)
		{
			BinaryKnowledgeSerializer.Serialize(base.Input.ClientKnowledge, streamObjectWriter);
		}
		if (base.Input.ExpectedFinalDataHash != null)
		{
			streamObjectWriter.WriteSingle(new FileHashSO
			{
				Type = checked((ulong)base.Input.ExpectedFinalDataHash.Type),
				Hash = base.Input.ExpectedFinalDataHash.DataHash
			});
		}
		if (base.Input.ContentPropertiesToUpdate != null)
		{
			Enumerator<ContentProperty> enumerator = base.Input.ContentPropertiesToUpdate.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					ContentProperty current = enumerator.Current;
					BinaryContentPropertySerializer.Serialize(current, streamObjectWriter);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to .constrained prefix*/).Dispose();
			}
		}
		if (base.RequestOptions.HasOption<DiagnosticRequestOption>())
		{
			DiagnosticRequestOptionInputSO diagnosticRequestOptionInputSO = new DiagnosticRequestOptionInputSO();
			diagnosticRequestOptionInputSO.ForceChainOptimization = base.RequestOptions.Option<DiagnosticRequestOption>().Input.ForceRevisionChainOptimization ?? false;
			DiagnosticRequestOptionInputSO streamObject2 = diagnosticRequestOptionInputSO;
			streamObjectWriter.WriteSingle(streamObject2);
		}
	}

	public void SerializeResponseToStreamObjects(StreamObjectWriter streamObjectWriter)
	{
		if (!base.Output.AppliedStorageIndexId.IsNil || base.Output.DataElementsAdd != null || base.Output.PreChangeVersionToken != null)
		{
			streamObjectWriter.WriteSingle(new PutChangesResponseSO
			{
				AppliedStorageIndexId = base.Output.AppliedStorageIndexId,
				DataElementsAdded = base.Output.DataElementsAdd,
				PreChangeVersionToken = ((base.Output.PreChangeVersionToken == null) ? null : base.Output.PreChangeVersionToken.Serialize()),
				PreChangeVersionTokenIsRestorable = base.Output.PreChangeVersionTokenIsRestorable,
				ReservedMustBeZero = 0uL
			});
		}
		BinaryKnowledgeSerializer.Serialize(base.Output.ResultantKnowledge, streamObjectWriter);
		if (base.RequestOptions.HasOption<DiagnosticRequestOption>())
		{
			DiagnosticRequestOptionOutputSO diagnosticRequestOptionOutputSO = new DiagnosticRequestOptionOutputSO();
			diagnosticRequestOptionOutputSO.ForcedChainOptimizationOccured = base.RequestOptions.Option<DiagnosticRequestOption>().Output.ForcedOptimizationOccurred;
			DiagnosticRequestOptionOutputSO streamObject = diagnosticRequestOptionOutputSO;
			streamObjectWriter.WriteSingle(streamObject);
		}
	}

	public void DeserializeRequestFromStreamObjects(StreamObjectParser parser, BinaryProtocol.BinaryRequestType binaryRequestType, uint dataElementQuotaMaxInBytes)
	{
		InputType inputType = new InputType();
		Builder<ContentProperty> val = ImmutableList.CreateBuilder<ContentProperty>();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 90u:
			{
				PutChangesRequestSO putChangesRequestSO = parser.Current<PutChangesRequestSO>();
				inputType.StorageIndexId = putChangesRequestSO.StorageIndexId;
				inputType.StorageIndexIdExpected = putChangesRequestSO.StorageIndexIdExpected;
				inputType.ImplyNullExpectedIfNoMapping = putChangesRequestSO.ImplyNullExpectedIfNoMapping;
				inputType.FavorCoherencyFailureOverNotFound = putChangesRequestSO.FavorCoherencyFailureOverNotFound;
				inputType.ExtendedCoherencyUpdate = putChangesRequestSO.ExtendedCoherencyUpdate;
				bool partial = putChangesRequestSO.Partial;
				bool partialLast = putChangesRequestSO.PartialLast;
				if (!partial && !partialLast)
				{
					inputType.PutChangesType = Type.Single;
					break;
				}
				if (partial && !partialLast)
				{
					inputType.PutChangesType = Type.Partial;
					break;
				}
				if (!partial && partialLast)
				{
					inputType.PutChangesType = Type.LastPartial;
					break;
				}
				throw new IOException("Invalid serialization");
			}
			case 134u:
			{
				PutChangesRequestAdditionalFlagsSO putChangesRequestAdditionalFlagsSO = parser.Current<PutChangesRequestAdditionalFlagsSO>();
				inputType.ReturnAppliedStorageIndexIdEntries = putChangesRequestAdditionalFlagsSO.ReturnAppliedStorageIndexIdEntries;
				inputType.ReturnDataElementsAdded = putChangesRequestAdditionalFlagsSO.ReturnDataElementsAdded;
				inputType.CheckForIdReuse = putChangesRequestAdditionalFlagsSO.CheckForIdReuse;
				inputType.CoherencyCheckOnlyAppliedIndexEntries = putChangesRequestAdditionalFlagsSO.CoherencyCheckOnlyAppliedIndexEntries;
				inputType.FullFileReplacePut = putChangesRequestAdditionalFlagsSO.FullFileReplacePut;
				inputType.RequireStorageMappingsRooted = putChangesRequestAdditionalFlagsSO.RequireStorageMappingsRooted;
				inputType.RequestedVersioningBehavior = (VersioningBehavior)putChangesRequestAdditionalFlagsSO.RequestedVersioningBehavior;
				break;
			}
			case 133u:
			{
				PutChangesLockIdSO putChangesLockIdSO = parser.Current<PutChangesLockIdSO>();
				if (!putChangesLockIdSO.LockIdGuid.IsEmpty)
				{
					inputType.LockId = new LockId(putChangesLockIdSO.LockIdGuid);
				}
				else if (!putChangesLockIdSO.LockId.IsEmpty())
				{
					inputType.LockId = putChangesLockIdSO.LockId;
				}
				else
				{
					inputType.LockId = LockId.EmptyGuid;
				}
				break;
			}
			case 16u:
				if (inputType.ClientKnowledge != null)
				{
					throw new IOException("Invalid serialization");
				}
				inputType.ClientKnowledge = BinaryKnowledgeSerializer.Deserialize(parser);
				break;
			case 131u:
			{
				PartitionIdSO partitionIdSO = parser.Current<PartitionIdSO>();
				PartitionId = new FilePartitionId(partitionIdSO.PartitionId);
				break;
			}
			case 138u:
			{
				DiagnosticRequestOptionInputSO diagnosticRequestOptionInputSO = parser.Current<DiagnosticRequestOptionInputSO>();
				base.RequestOptions.Option<DiagnosticRequestOption>().Input.ForceRevisionChainOptimization = diagnosticRequestOptionInputSO.ForceChainOptimization;
				break;
			}
			case 142u:
			{
				FileHashSO fileHashSO = parser.Current<FileHashSO>();
				inputType.ExpectedFinalDataHash = new FileHash((FileHash.HashType)checked((int)fileHashSO.Type), fileHashSO.Hash);
				break;
			}
			case 165u:
				val.Add(BinaryContentPropertySerializer.Deserialize(parser));
				break;
			}
		}
		if (((IEnumerable<ContentProperty>)val).Any())
		{
			inputType.ContentPropertiesToUpdate = val.ToImmutable();
		}
		base.Input = inputType;
	}

	public void DeserializeResponseFromStreamObjects(StreamObjectParser parser)
	{
		OutputType outputType = new OutputType();
		while (parser.MoveNext())
		{
			switch (parser.TypeIdOfCurrent)
			{
			case 135u:
			{
				PutChangesResponseSO putChangesResponseSO = parser.Current<PutChangesResponseSO>();
				outputType.AppliedStorageIndexId = putChangesResponseSO.AppliedStorageIndexId;
				outputType.DataElementsAdd = putChangesResponseSO.DataElementsAdded;
				outputType.PreChangeVersionToken = VersionToken.Deserialize(putChangesResponseSO.PreChangeVersionToken);
				outputType.PreChangeVersionTokenIsRestorable = putChangesResponseSO.PreChangeVersionTokenIsRestorable;
				break;
			}
			case 16u:
				outputType.ResultantKnowledge = BinaryKnowledgeSerializer.Deserialize(parser);
				break;
			case 137u:
			{
				DiagnosticRequestOptionOutputSO diagnosticRequestOptionOutputSO = parser.Current<DiagnosticRequestOptionOutputSO>();
				base.RequestOptions.Option<DiagnosticRequestOption>().Output.ForcedOptimizationOccurred = diagnosticRequestOptionOutputSO.ForcedChainOptimizationOccured;
				break;
			}
			}
		}
		base.Output = outputType;
	}
}
