using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class OperationTelemetry : ICobaltSerializable, IDiagnosticDumpable
{
	public class OperationTelemetryRootElement : SerializationElementAuto
	{
		public ulong TypeId { get; set; }

		public ArrayGuid DocId { get; set; }

		public ArrayGuid SiteId { get; set; }

		public string FileType { get; set; }

		public FileType.KnownId KnownFileTypeId { get; set; }

		public CompactUserAgent UserAgent { get; set; }

		public BuildNumber ServerBuildNumber { get; set; }

		public PerformanceTrace PerformanceTrace { get; set; }

		public static OperationTelemetryRootElement Read(Atom atom, ulong offset = 0uL)
		{
			if (atom == null)
			{
				throw new ArgumentNullException();
			}
			CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
			OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
			operationTelemetryRootElement.ReadFromReader(new BinarySerializationReader(reader));
			return operationTelemetryRootElement;
		}

		public static OperationTelemetryRootElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
			operationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return operationTelemetryRootElement;
		}

		public static OperationTelemetryRootElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
			operationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return operationTelemetryRootElement;
		}

		public static OperationTelemetryRootElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
		{
			BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
			if (binarySerializationReader == null)
			{
				return null;
			}
			OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
			operationTelemetryRootElement.ReadFromReader(binarySerializationReader);
			return operationTelemetryRootElement;
		}

		public static OperationTelemetryRootElement Deserialize(SerializationReader reader)
		{
			OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
			operationTelemetryRootElement.ReadFromReader(reader);
			return operationTelemetryRootElement;
		}

		protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
		{
			if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			TypeId = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			DocId = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition >= positionEndOfItems)
			{
				return;
			}
			SiteId = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				FileType = StringBinarySerializer.ReadFromBinary(reader);
				if (reader.LogicalPosition < positionEndOfItems)
				{
					KnownFileTypeId = (FileType.KnownId)UInt32BinarySerializer.ReadFromBinary(reader);
				}
			}
		}

		public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
		{
			binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TypeId);
			ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, DocId);
			ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SiteId);
			StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FileType);
			UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)KnownFileTypeId);
			if (UserAgent != null)
			{
				UserAgent.Serialize(writer, 1);
			}
			_ = ServerBuildNumber;
			ServerBuildNumber.Serialize(writer, 2);
			if (PerformanceTrace != null)
			{
				PerformanceTrace.Serialize(writer, 3);
			}
		}

		private ulong SizeItemGroup(int itemGroupId)
		{
			checked
			{
				if (itemGroupId == 0)
				{
					ulong num = 0uL;
					num += UInt64BinarySerializer.GetBinarySerializedSize(TypeId);
					num += ArrayGuid.GetBinarySerializedSize(DocId);
					num += ArrayGuid.GetBinarySerializedSize(SiteId);
					num += StringBinarySerializer.GetBinarySerializedSize(FileType);
					return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)KnownFileTypeId));
				}
				throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
			}
		}

		protected override void ReadManagedChildElements(SerializationReader reader)
		{
			SerializationReader serializationReader;
			while ((serializationReader = reader.ReadNextChild()) != null)
			{
				switch (serializationReader.ElementId)
				{
				case 1:
					UserAgent = CompactUserAgent.Deserialize(serializationReader);
					break;
				case 2:
					ServerBuildNumber = BuildNumber.Deserialize(serializationReader);
					break;
				case 3:
					PerformanceTrace = PerformanceTrace.Deserialize(serializationReader);
					break;
				case 20:
					SetNextChild(serializationReader);
					return;
				case 21:
					SetNextChild(serializationReader);
					return;
				}
			}
		}

		public override Type GetElementType(int childElementId, bool throwIfNotFound)
		{
			switch (childElementId)
			{
			case 1:
				return typeof(DelayLoadedSerializationElement);
			case 2:
				return typeof(DelayLoadedSerializationElement);
			case 3:
				return typeof(DelayLoadedSerializationElement);
			default:
				if (throwIfNotFound)
				{
					throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
				}
				return null;
			}
		}

		public override int GetElementId(Type childElementType, bool throwIfNotFound)
		{
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return -1;
		}
	}

	public ArrayGuid DocId { get; private set; }

	public ArrayGuid SiteId { get; private set; }

	public FileType FileType { get; private set; }

	public CompactUserAgent UserAgent { get; private set; }

	public BuildNumber ServerBuildNumber { get; private set; }

	public PerformanceTrace PerformanceTrace { get; private set; }

	public FileType.KnownId KnownFileTypeId { get; set; }

	public virtual FormattedString DiagnosticDumpName => "OperationTelemetry";

	private void OnCustomSerialize(OperationTelemetryRootElement element)
	{
		if (FileType.Id != FileType.KnownId.Unknown)
		{
			element.KnownFileTypeId = FileType.Id;
		}
		else
		{
			element.FileType = FileType.Extension;
		}
	}

	private void OnCustomDeserialize(OperationTelemetryRootElement element)
	{
		FileType = ((!string.IsNullOrEmpty(element.FileType)) ? FileType.Get(element.FileType) : FileType.Get(element.KnownFileTypeId));
	}

	protected abstract void SerializeDerived(SerializationWriter writer, int idOfRootElement, int scope = 0);

	public static OperationTelemetry Deserialize(SerializationReader reader)
	{
		OperationTelemetryRootElement operationTelemetryRootElement = OperationTelemetryRootElement.Deserialize(reader);
		if (operationTelemetryRootElement.TypeId == 1)
		{
			return new RequestBatchOperationTelemetry(operationTelemetryRootElement, operationTelemetryRootElement.FindChild(20).Cast<RequestBatchOperationTelemetry.RequestBatchOperationTelemetryRootElement>());
		}
		if (operationTelemetryRootElement.TypeId == 2)
		{
			return new StreamStorageOperationTelemetry(operationTelemetryRootElement, operationTelemetryRootElement.FindChild(21).Cast<StreamStorageOperationTelemetry.StreamStorageOperationTelemetryRootElement>());
		}
		return null;
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		ulong typeId;
		int idOfRootElement2;
		if (this is RequestBatchOperationTelemetry)
		{
			typeId = 1uL;
			idOfRootElement2 = 20;
		}
		else
		{
			if (!(this is StreamStorageOperationTelemetry))
			{
				throw new ArgumentException();
			}
			typeId = 2uL;
			idOfRootElement2 = 21;
		}
		OperationTelemetryRootElement operationTelemetryRootElement = new OperationTelemetryRootElement();
		operationTelemetryRootElement.DocId = DocId;
		operationTelemetryRootElement.SiteId = SiteId;
		operationTelemetryRootElement.KnownFileTypeId = KnownFileTypeId;
		operationTelemetryRootElement.UserAgent = UserAgent;
		operationTelemetryRootElement.ServerBuildNumber = ServerBuildNumber;
		operationTelemetryRootElement.PerformanceTrace = PerformanceTrace;
		operationTelemetryRootElement.TypeId = typeId;
		OperationTelemetryRootElement element = operationTelemetryRootElement;
		OnCustomSerialize(element);
		writer.WriteStart(element, idOfRootElement);
		SerializeDerived(writer, idOfRootElement2);
		writer.WriteEnd(element);
	}

	protected OperationTelemetry(OperationTelemetryRootElement element)
	{
		DocId = element.DocId;
		SiteId = element.SiteId;
		KnownFileTypeId = element.KnownFileTypeId;
		UserAgent = element.UserAgent;
		ServerBuildNumber = element.ServerBuildNumber;
		PerformanceTrace = element.PerformanceTrace;
		OnCustomDeserialize(element);
	}

	public virtual object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("DocId", DocId);
		diagnosticDumpTable.AddRow("SiteId", SiteId);
		diagnosticDumpTable.AddRow("FileType", FileType);
		diagnosticDumpTable.AddRow("KnownFileTypeId", KnownFileTypeId);
		diagnosticDumpTable.AddRow("UserAgent", UserAgent);
		diagnosticDumpTable.AddRow("ServerBuildNumber", ServerBuildNumber);
		diagnosticDumpTable.AddRow("PerformanceTrace", PerformanceTrace);
		return diagnosticDumpTable;
	}
}
