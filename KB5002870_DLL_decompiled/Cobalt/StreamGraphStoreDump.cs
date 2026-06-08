using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Collections;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.BlobStorage;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class StreamGraphStoreDump : Dump, IDiagnosticDumpable
{
	public class ExtenedGuidValuesAnalyzer : IDiagnosticDumpable
	{
		private readonly Dictionary<ArrayGuid, Tuple<uint, uint>> _guidToMinMaxIntegerValues;

		public FormattedString DiagnosticDumpName => "ExtendedGuid use analysis";

		public ExtenedGuidValuesAnalyzer()
		{
			_guidToMinMaxIntegerValues = new Dictionary<ArrayGuid, Tuple<uint, uint>>();
		}

		public void Add(ExtendedGuid extendedGuid)
		{
			if (_guidToMinMaxIntegerValues.TryGetValue(extendedGuid.Guid, out var value))
			{
				_guidToMinMaxIntegerValues[extendedGuid.Guid] = new Tuple<uint, uint>(Math.Min(value.Item1, extendedGuid.Integer), Math.Max(value.Item2, extendedGuid.Integer));
			}
			else
			{
				_guidToMinMaxIntegerValues.Add(extendedGuid.Guid, new Tuple<uint, uint>(extendedGuid.Integer, extendedGuid.Integer));
			}
		}

		public object ToDiagnosticDump()
		{
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Unique Guids", _guidToMinMaxIntegerValues.Count);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			foreach (KeyValuePair<ArrayGuid, Tuple<uint, uint>> guidToMinMaxIntegerValue in _guidToMinMaxIntegerValues)
			{
				diagnosticDumpTable2.AddRow(guidToMinMaxIntegerValue.Key, $"Min: {guidToMinMaxIntegerValue.Value.Item1}, Max: :{guidToMinMaxIntegerValue.Value.Item2}");
			}
			diagnosticDumpTable.AddRow("Guids", diagnosticDumpTable2);
			return diagnosticDumpTable;
		}
	}

	private readonly DumpReport _report;

	public FormattedString DiagnosticDumpName => "StreamGraph Dump";

	public StreamGraphStoreInBlobs DataElementGraphStore { get; private set; }

	public static bool IsStreamGraphStore(BxStoreDump bxStoreDump)
	{
		if (bxStoreDump == null)
		{
			return false;
		}
		bool flag = false;
		bool flag2 = false;
		if (bxStoreDump.TryGetBlobCollection(StreamGraphStoreInBlobs.MasterBlobId, out var blobCollection) && blobCollection.TryGetBlob(0u, out var blob))
		{
			CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(blob.Data);
			flag = blob.Data.Length > 16 && cobaltBinaryReader.ReadBytes(16).SequenceEqual(StreamStorageMasterInfo.Header.Signature);
			flag2 = true;
		}
		if (flag)
		{
			return true;
		}
		if (!flag2 && !bxStoreDump.IsEmpty)
		{
			return true;
		}
		return false;
	}

	public StreamGraphStoreDump(BxStoreDump dump, Progress progress = null)
	{
		using (progress = Progress.Ensure(progress, "Analyzing Stream Graph Store"))
		{
			try
			{
				_report = new DumpReport("StreamGraphStore");
				_report.MarkChecked();
				using (new PushGlobalGuidTable(dump.GlobalGuidTable))
				{
					DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
					StreamStorageMasterInfo streamStorageMasterInfo = null;
					if (dump.TryGetBlobCollection(StreamGraphStoreInBlobs.MasterBlobId, out var blobCollection))
					{
						if (blobCollection.Blobs.Count != 1)
						{
							_report.AddIssue("Master blob collection contains more than one blob");
						}
						if (blobCollection.TryGetBlob(0u, out var blob))
						{
							streamStorageMasterInfo = (StreamStorageMasterInfo)(blob.DiagnosticObject = StreamStorageMasterInfo.Deserialize(blobCollection.Blobs[0].Data));
						}
						else
						{
							_report.AddIssue("Could not find master blob 0 in master blob collection. Collection contains {0} blobs", blobCollection.Blobs.Count);
						}
					}
					diagnosticDumpTable.AddRow("Master Info", streamStorageMasterInfo);
					StreamGraphStoreInBlobs streamGraphStoreInBlobs = new StreamGraphStoreInBlobs(dump.AsBxStore);
					StreamGraph streamGraph = new StreamGraph(streamGraphStoreInBlobs);
					StreamIndexNode streamIndex = streamGraph.StreamIndex;
					diagnosticDumpTable.AddRow("# streams", streamIndex?.CountOfObjects ?? 0);
					foreach (StreamNode item in streamIndex.Children.OfType<StreamNode>() ?? Enumerable.Empty<StreamNode>())
					{
						diagnosticDumpTable.AddRow("Stream", AnalyzeStream(dump, streamIndex.GetChildId(item), item, _report));
					}
					_report.AddDiagnosticObject("Analysis", diagnosticDumpTable);
					DataElementGraphStore = streamGraphStoreInBlobs;
				}
			}
			catch (Exception exception)
			{
				_report.AddIssue("Creating a StreamGraphStoreDump failed.", exception);
			}
		}
	}

	public override DumpReport GetReport(Progress progress)
	{
		return _report;
	}

	public object ToDiagnosticDump()
	{
		throw new NotImplementedException();
	}

	private DiagnosticDumpTable AnalyzeStream(BxStoreDump dump, BinaryId id, StreamNode streamNode, DumpReport report)
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("Id", id);
		diagnosticDumpTable.AddRow("Length", new ByteSize(streamNode.Length));
		if (!dump.TryGetIndex(BxStoreOnBlobStoreNew.BlobCollectionIndexId, out var index))
		{
			report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Cannot find blob collection index");
		}
		int num = 0;
		GraphIterator<DataElementGraphNode> iterator = streamNode.StreamTopology.GetIterator();
		Values<ulong, ValuesUnits.Bytes> values = new Values<ulong, ValuesUnits.Bytes>();
		HashSet<ulong> hashSet = new HashSet<ulong>();
		ulong num2 = 0uL;
		HashSet<uint> hashSet2 = new HashSet<uint>();
		int num3 = 0;
		ExtenedGuidValuesAnalyzer extenedGuidValuesAnalyzer = new ExtenedGuidValuesAnalyzer();
		checked
		{
			foreach (StreamBlobNode item in new DepthFirstTraverser<DataElementGraphNode>(iterator).OfType<StreamBlobNode>())
			{
				num3++;
				num = Math.Max(iterator.Depth, num);
				extenedGuidValuesAnalyzer.Add(item.Id.Value.AsExtendedGuid);
				if (item is DataStreamBlobNode dataStreamBlobNode)
				{
					values.Add(dataStreamBlobNode.Length);
				}
				if (dump.TryGetBlobCollection(item.Id.Value, out var blobCollection))
				{
					uint leafNodeId = index.GetLeafNodeId(item.Id.AsDataElementId.Value);
					hashSet2.Add(leafNodeId);
					hashSet.UnionWith(blobCollection.Blobs.Select((BxStoreDump.BxStoreDumpBlob x) => x.AggregatorContainerBlob.HostBlob.HostBlobId));
					num2 += blobCollection.Blobs.Aggregate(0uL, (ulong acc, BxStoreDump.BxStoreDumpBlob x) => acc + (ulong)x.Data.Length);
				}
				else
				{
					report.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Node {0} is missing a blob collection", item.Id);
				}
			}
		}
		ulong percent = checked((ulong)streamNode.Length * 100) / num2;
		diagnosticDumpTable.AddRow("# Host Blobs", hashSet.Count);
		diagnosticDumpTable.AddRow("Sum Host Blob Sizes", new ByteSize(num2));
		diagnosticDumpTable.AddRow("HostBlob Read Efficiency", new Percent(percent));
		diagnosticDumpTable.AddRow("# Stream Nodes", num3);
		diagnosticDumpTable.AddRow("# Leaf Index Nodes", hashSet2.Count);
		diagnosticDumpTable.AddRow("Max Depth", num);
		diagnosticDumpTable.AddRow("Data Stream Blob Node Lengths", values);
		diagnosticDumpTable.AddRow("ExtendedGuid Usage", extenedGuidValuesAnalyzer);
		return diagnosticDumpTable;
	}
}
