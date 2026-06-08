using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Graphing;
using Cobalt.Base.IO;
using Cobalt.CellStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class GenericFdaDump : Dump
{
	public GenericFdaNew GenericFda { get; private set; }

	public GenericFdaDump(CellDataElementGraph cellDataElementGraph)
	{
		GenericFda = new GenericFdaNew(cellDataElementGraph);
	}

	public static bool IsGenericFda(CellGraphNew cellGraph)
	{
		return cellGraph.SchemaId == GenericFdaNew.SchemaId;
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("GenericFda");
		dumpReport.MarkChecked();
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		dumpReport.AddDiagnosticObject("Streams", diagnosticDumpTable);
		foreach (ExtendedGuid streamId in GenericFda.StreamIds)
		{
			GenericFdaStreamNew stream = GenericFda.GetStream(streamId);
			DiagnosticDumpTable diagnosticDumpTable2 = new DiagnosticDumpTable();
			diagnosticDumpTable2.AddRow("Length", new ByteSize(stream.Length));
			bool success;
			byte[] dataHashForCommittedGraph = GenericFda.GetContentStream().GetDataHashForCommittedGraph(out success);
			DiagnosticDumpTable diagnosticDumpTable3 = new DiagnosticDumpTable();
			GenericFdaStreamNew.XorHashError[] array = GenericFda.GetContentStream().GetCachedHashErrors().ToArray();
			diagnosticDumpTable3.AddRow("Hashes Errors", array.Any() ? ((object)array) : ((object)"None"));
			if (success)
			{
				diagnosticDumpTable3.AddRow("Store XOR Hash (binary)", new BytesDump(dataHashForCommittedGraph, readAll: true));
				diagnosticDumpTable3.AddRow("Store XOR Hash (Base64)", Convert.ToBase64String(dataHashForCommittedGraph));
			}
			else
			{
				diagnosticDumpTable3.AddRow("Store XOR Hash", "Not available");
			}
			using (Progress progress2 = progress.CreateChildProgress(new PercentageWorkValue(30), "Computing XOR hash"))
			{
				QuickXorHash quickXorHash = new QuickXorHash(includeLength: true);
				byte[] array2 = quickXorHash.ComputeHash(new StreamFromBytes(new ProgressBytes(GenericFda.GetContentStream(), progress2)));
				diagnosticDumpTable3.AddRow("Computed XOR Hash (binary)", new BytesDump(array2, readAll: true));
				diagnosticDumpTable3.AddRow("Computed XOR Hash (Base64)", Convert.ToBase64String(array2));
				if (success && !dataHashForCommittedGraph.SequenceEqual(array2))
				{
					dumpReport.AddIssue(DumpReport.IssueSeverity.Unhealthy, "Hash is incorrect");
				}
				diagnosticDumpTable2.AddRow("Hash Info", diagnosticDumpTable3);
			}
			diagnosticDumpTable.AddRow((streamId == GenericFdaNew.ContentStreamId) ? "Content" : streamId.ToString(), diagnosticDumpTable2);
		}
		using Progress progress3 = progress.CreateChildProgress(new PercentageWorkValue(7), "Analyzing units of change");
		List<ulong> list = new List<ulong>();
		DepthFirstTraverser<CellGraphNodeNew> depthFirstTraverser = GenericFda.TheGraph.GetDepthFirstTraverser();
		CellGraphNodeNew cellGraphNodeNew;
		while ((cellGraphNodeNew = depthFirstTraverser.Next()) != null)
		{
			progress3.Tickle();
			if (cellGraphNodeNew is GenericFdaGraphNew.LeafDataNode leafDataNode)
			{
				list.Add(leafDataNode.Size);
			}
		}
		dumpReport.AddDiagnosticObject("Unit Of Change Distribution", Histogram.CreateLogHistogram("UOC Size", "#", list, (ulong x) => new ByteSize(x)));
		return dumpReport;
	}
}
