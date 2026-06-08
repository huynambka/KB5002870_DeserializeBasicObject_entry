using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;
using Cobalt.StreamStorage;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class StreamStorageTelemetry : ICobaltSerializable, IDiagnosticDumpable
{
	public class Builder
	{
		public StreamStorageOperationKind OperationKind { get; set; }

		public ArrayGuid SiteId { get; set; }

		public ArrayGuid DocId { get; set; }

		public FileType FileType { get; set; }

		public BxStoreVersionInfo BxStoreVersionInfo { get; set; }

		public BxStoreUser.StoreSchema StoreSchema { get; set; }

		public UserAgent UserAgent { get; set; }

		public BuildNumber? ServerBuildNumber { get; set; }

		public PerformanceTrace PerformanceTrace { get; set; }

		public Path StreamPath { get; set; }

		public Error Result { get; set; }

		public ulong StreamLengthBefore { get; set; }

		public ulong StreamLengthAfter { get; set; }

		public void SetServerBuildNumber(BuildNumber buildNumber)
		{
			if (ServerBuildNumber.HasValue)
			{
				throw new InvalidOperationException("Server build number is already set");
			}
			ServerBuildNumber = buildNumber;
		}

		public StreamStorageTelemetry ToImmutable()
		{
			return new StreamStorageTelemetry(OperationKind, SiteId, DocId, FileType, BxStoreVersionInfo, StoreSchema, UserAgent, ServerBuildNumber, PerformanceTrace, StreamPath, StreamLengthBefore, StreamLengthAfter, Result);
		}
	}

	private static readonly BinaryHeader BinaryHeader = new SignatureOnlyBinaryHeader(new byte[2] { 192, 71 });

	public StreamStorageOperationKind OperationKind { get; private set; }

	public ArrayGuid SiteId { get; private set; }

	public ArrayGuid DocId { get; private set; }

	public FileType FileType { get; private set; }

	public BxStoreVersionInfo BxStoreVersionInfo { get; private set; }

	public BxStoreUser.StoreSchema StoreSchema { get; private set; }

	public CompactUserAgent UserAgent { get; private set; }

	public BuildNumber? ServerBuildNumber { get; private set; }

	public PerformanceTrace PerformanceTrace { get; private set; }

	public Path StreamPath { get; private set; }

	public Error Result { get; private set; }

	public ulong StreamLengthBefore { get; private set; }

	public ulong StreamLengthAfter { get; private set; }

	public FormattedString DiagnosticDumpName => "StreamStorageTelemetry";

	[AutoRandomConstructor]
	public StreamStorageTelemetry(StreamStorageOperationKind operationKind, ArrayGuid siteId, ArrayGuid docId, FileType fileType, BxStoreVersionInfo bxStoreVersionInfo, BxStoreUser.StoreSchema storeSchema, UserAgent userAgent, BuildNumber? serverBuildNumber, PerformanceTrace performanceTrace, Path streamPath, ulong streamLengthBefore, ulong streamLengthAfter, Error result)
	{
		OperationKind = operationKind;
		SiteId = siteId;
		DocId = docId;
		FileType = fileType;
		BxStoreVersionInfo = bxStoreVersionInfo;
		StoreSchema = storeSchema;
		UserAgent = new CompactUserAgent(userAgent);
		ServerBuildNumber = serverBuildNumber;
		PerformanceTrace = performanceTrace;
		StreamPath = streamPath;
		StreamLengthBefore = streamLengthBefore;
		StreamLengthAfter = streamLengthAfter;
		Result = result;
	}

	public byte[] SerializeToArray()
	{
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(BinaryHeader);
		Serialize(binarySerializationWriter, 1);
		Atom atom = binarySerializationWriter.FinishAndGetAtom();
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		return cobaltBinaryReader.ReadBytes(checked((int)atom.Length));
	}

	public static StreamStorageTelemetry Deserialize(Atom data)
	{
		return CobaltSerializable.Deserialize<StreamStorageTelemetry>(data, BinaryHeader);
	}

	public static bool IsSerializedStreamStorageTelemetry(Atom data)
	{
		CobaltBinaryReader reader = new CobaltBinaryReader(data);
		return BinaryHeader.Read(reader, falseIfWrongSignature: true);
	}

	public static StreamStorageTelemetry Deserialize(SerializationReader reader)
	{
		StreamStorageTelemetryElement element = StreamStorageTelemetryElement.Deserialize(reader);
		return new StreamStorageTelemetry(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		StreamStorageTelemetryElement streamStorageTelemetryElement = new StreamStorageTelemetryElement();
		streamStorageTelemetryElement.OperationKind = OperationKind;
		streamStorageTelemetryElement.SiteId = SiteId;
		streamStorageTelemetryElement.DocId = DocId;
		streamStorageTelemetryElement.UserAgent = UserAgent;
		streamStorageTelemetryElement.ExecutionPerformanceTrace = PerformanceTrace;
		streamStorageTelemetryElement.StreamPath = ((StreamPath != null) ? StreamPath.ToString() : null);
		streamStorageTelemetryElement.StoreSchema = StoreSchema;
		streamStorageTelemetryElement.StreamLengthBefore = StreamLengthBefore;
		streamStorageTelemetryElement.StreamLengthAfter = StreamLengthAfter;
		streamStorageTelemetryElement.Result = Result;
		streamStorageTelemetryElement.BxStoreVersionInfo = (uint)BxStoreVersionInfo;
		StreamStorageTelemetryElement streamStorageTelemetryElement2 = streamStorageTelemetryElement;
		if (ServerBuildNumber.HasValue)
		{
			streamStorageTelemetryElement2.ServerBuildNumber = ServerBuildNumber.Value;
		}
		if (FileType.Id != FileType.KnownId.Unknown)
		{
			streamStorageTelemetryElement2.KnownFileTypeId = FileType.Id;
		}
		else
		{
			streamStorageTelemetryElement2.FileExtension = FileType.Extension;
		}
		writer.Write(streamStorageTelemetryElement2, idOfRootElement);
	}

	private StreamStorageTelemetry(StreamStorageTelemetryElement element)
	{
		OperationKind = element.OperationKind;
		SiteId = element.SiteId;
		DocId = element.DocId;
		UserAgent = element.UserAgent;
		FileType = ((!string.IsNullOrEmpty(element.FileExtension)) ? FileType.Get(element.FileExtension) : FileType.Get(element.KnownFileTypeId));
		StoreSchema = element.StoreSchema;
		ServerBuildNumber = ((element.ServerBuildNumber != default(BuildNumber)) ? new BuildNumber?(element.ServerBuildNumber) : ((BuildNumber?)null));
		PerformanceTrace = element.ExecutionPerformanceTrace;
		StreamLengthBefore = element.StreamLengthBefore;
		StreamLengthAfter = element.StreamLengthAfter;
		Result = element.Result;
		BxStoreVersionInfo = new BxStoreVersionInfo((uint)element.BxStoreVersionInfo);
		try
		{
			StreamPath = Path.Create(element.StreamPath);
		}
		catch (Exception)
		{
			StreamPath = null;
		}
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("OperationKind", OperationKind);
		diagnosticDumpTable.AddRow("SiteId", SiteId);
		diagnosticDumpTable.AddRow("DocId", DocId);
		diagnosticDumpTable.AddRow("FileType", FileType);
		diagnosticDumpTable.AddRow("StoreSchema", StoreSchema);
		diagnosticDumpTable.AddRow("UserAgent", UserAgent);
		diagnosticDumpTable.AddRow("ServerBuildNumber", ServerBuildNumber);
		diagnosticDumpTable.AddRow("Performance Trace", PerformanceTrace);
		diagnosticDumpTable.AddRow("StreamPath", StreamPath);
		diagnosticDumpTable.AddRow("StreamLengthBefore", StreamLengthBefore);
		diagnosticDumpTable.AddRow("StreamLengthAfter", StreamLengthAfter);
		diagnosticDumpTable.AddRow("Result", Result);
		return diagnosticDumpTable;
	}
}
