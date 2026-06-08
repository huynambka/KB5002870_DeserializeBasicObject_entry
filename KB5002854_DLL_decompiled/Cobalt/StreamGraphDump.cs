using System;
using Cobalt.Base.Graphing;
using Cobalt.ProgressReporting;
using Cobalt.StreamStorage;

namespace Cobalt;

public class StreamGraphDump : Dump
{
	public StreamGraph StreamGraph { get; private set; }

	public static bool IsStreamGraph(DataElementGraphStore dataElementGraphStore)
	{
		DataElementGraphNodeId root = dataElementGraphStore.GetRoot();
		if (root.IsNil)
		{
			return false;
		}
		return dataElementGraphStore.LoadNode(root) is StreamIndexNode;
	}

	public StreamGraphDump(DataElementGraphStore dataElementGraphStore)
	{
		StreamGraph = new StreamGraph(dataElementGraphStore);
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("StreamGraph");
		dumpReport.MarkChecked();
		try
		{
			int num = 0;
			int num2 = 0;
			DepthFirstTraverser<DataElementGraphNode> depthFirstTraverser = StreamGraph.GetDepthFirstTraverser();
			foreach (DataElementGraphNode item in depthFirstTraverser)
			{
				_ = item;
				num2 = checked(num2 + 1);
				num = Math.Max(num, depthFirstTraverser.Iterator.Depth);
			}
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Count of nodes", num2);
			diagnosticDumpTable.AddRow("Max depth", num);
			dumpReport.AddDiagnosticObject("Details", diagnosticDumpTable);
		}
		catch (Exception exception)
		{
			dumpReport.AddIssue(exception);
		}
		return dumpReport;
	}
}
