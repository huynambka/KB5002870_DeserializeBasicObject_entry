using System;
using System.Collections.Generic;
using System.Diagnostics;
using Cobalt.Base.IO;
using Cobalt.ProgressReporting;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementDump;

namespace Cobalt;

public sealed class DataElementsDump : CoreDump, IDiagnosticDumpable
{
	private class DataElementDumpFileHeader : BinaryHeader
	{
		private readonly byte[] _signature = new Guid("8D5989C2-9E70-45CD-ADAA-8731820853A9").ToByteArray();

		public override byte[] Signature => _signature;

		public override ushort VersionNumber => 1;

		public override ushort VersionNumberOldestCompatible => 1;

		public override ushort OldestVersionNumberWeCanParse => 1;

		public override bool HasVersionNumbers => true;

		protected override Error SignatureError => new Error(ErrorValue.IncompatibleVersion);

		protected override Error VersionTooOld => new Error(ErrorValue.IncompatibleVersion);

		protected override Error VersionTooNew => new Error(ErrorValue.IncompatibleVersion);

		protected override Error InvalidData => new Error(ErrorValue.InvalidSerialization);
	}

	private static readonly DataElementDumpFileHeader FileHeader = new DataElementDumpFileHeader();

	public StoreAsDataElements StoreAsDataElements { get; private set; }

	public StorageIndex StorageIndex => StoreAsDataElements.StorageIndex;

	public DataElementId StorageIndexId => StoreAsDataElements.StorageIndex.Id;

	public DataElementCollection DataElements => StoreAsDataElements.DataElements;

	public FormattedString DiagnosticDumpName => "Data Element Collection";

	public DataElementsDump(StoreAsDataElements storeAsDataElements)
	{
		StoreAsDataElements = storeAsDataElements;
	}

	public DataElementsDump(IEnumerable<DataElement> dataElements, DataElementId storageIndexId)
		: this(new StoreAsDataElements(dataElements, storageIndexId))
	{
	}

	public DataElementsDump(IEnumerable<DataElement> dataElements, StorageIndex storageIndex)
		: this(new StoreAsDataElements(dataElements, storageIndex))
	{
	}

	public static DataElementsDump Download(CobaltEndpoint endpoint, Progress progress = null, UserAgent userAgent = null, ulong bufferSize = 0uL, VersionToken version = null, bool userContentEquivalentVersionOk = false, FilePartitionId? filePartitionId = null)
	{
		bufferSize = ((bufferSize != 0) ? bufferSize : 4194304);
		using (progress = Progress.Ensure(progress, "Downloading Dump"))
		{
			List<DataElement> list = new List<DataElement>();
			ThroughputProgressHelper throughputProgressHelper = new ThroughputProgressHelper(progress, "downloaded", null);
			Knowledge knowledge = null;
			QueryChangesRequest queryChangesRequest;
			do
			{
				RequestBatch requestBatch = new RequestBatch();
				queryChangesRequest = requestBatch.QueryChanges();
				queryChangesRequest.Input = new QueryChangesRequest.InputType
				{
					Knowledge = knowledge,
					DataElementQuotaInBytes = Math.Max(bufferSize, 1048576uL),
					AllowFragments = false,
					Version = version,
					UserContentEquivalentVersionOk = userContentEquivalentVersionOk
				};
				queryChangesRequest.PartitionId = filePartitionId ?? FilePartitionId.Content;
				queryChangesRequest.CellRequestBatchOption.Input.ReturnVersionIdKnowledge = true;
				Stopwatch stopwatch = Stopwatch.StartNew();
				endpoint.ExecuteRequestBatchWithRetry(requestBatch, progress, 5, new TimeSpan(0, 0, 0, 2));
				throughputProgressHelper.Update(requestBatch.TransferredBytes, stopwatch.Elapsed);
				queryChangesRequest.ThrowIfError();
				list.AddRange(queryChangesRequest.RequestBatch.CellRequestBatchOption.Output.ResponseDataElementCollection);
				knowledge = Knowledge.Merge(knowledge, queryChangesRequest.Output.LearnedKnowledge);
			}
			while (queryChangesRequest.Output.IsPartialResult);
			DataElementId storageIndexId = queryChangesRequest.Output.StorageIndexId;
			return new DataElementsDump(list, storageIndexId);
		}
	}

	public DataElementsDump(Atom dump)
	{
		DataElementDumpElement dataElementDumpElement = DataElementDumpElement.Read(FileHeader, dump);
		StoreAsDataElements = new StoreAsDataElements(dataElementDumpElement.DataElementCollection, dataElementDumpElement.StorageIndexId);
	}

	public override Atom Serialize()
	{
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter(FileHeader);
		binarySerializationWriter.Write(new DataElementDumpElement
		{
			StorageIndexId = StorageIndexId,
			DataElementCollection = DataElements
		}, 1);
		return binarySerializationWriter.FinishAndGetAtom();
	}

	public static bool IsDataElementDumpSerialization(Atom data)
	{
		try
		{
			if (FileHeader.Read(new CobaltBinaryReader(data), falseIfWrongSignature: true))
			{
				return true;
			}
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
		}
		return false;
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("DataElements");
		dumpReport.MarkChecked();
		return dumpReport;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("StorageIndexId", StorageIndexId);
		diagnosticDumpTable.AddRow("DataElements", DataElements);
		return diagnosticDumpTable;
	}
}
