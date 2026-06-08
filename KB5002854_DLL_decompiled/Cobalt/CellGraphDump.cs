using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;
using Cobalt.Base.Graphing;
using Cobalt.CellStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class CellGraphDump : Dump
{
	public CellGraphNew CellGraph { get; private set; }

	public CellGraphDump(CellDataElementGraph dataElementGraph)
	{
		CellGraph = new AnyCellGraphNew(dataElementGraph);
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("CellGraph");
		dumpReport.MarkChecked();
		new Tuple<ulong, ulong>(0uL, 0uL);
		new Tuple<ulong, ulong>(1uL, 0uL);
		new Tuple<ulong, ulong>(10uL, 0uL);
		new Tuple<ulong, ulong>(20uL, 0uL);
		new Tuple<ulong, ulong>(50uL, 0uL);
		new Tuple<ulong, ulong>(100uL, 0uL);
		new Tuple<ulong, ulong>(500uL, 0uL);
		new Tuple<ulong, ulong>(1000uL, 0uL);
		new Tuple<ulong, ulong>(2000uL, 0uL);
		new Tuple<ulong, ulong>(5000uL, 0uL);
		new Tuple<ulong, ulong>(10000uL, 0uL);
		new Tuple<ulong, ulong>(20000uL, 0uL);
		new Tuple<ulong, ulong>(30000uL, 0uL);
		new Tuple<ulong, ulong>(40000uL, 0uL);
		new Tuple<ulong, ulong>(50000uL, 0uL);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		HashSet<BinaryId> hashSet = new HashSet<BinaryId>();
		List<ulong> list = new List<ulong>();
		DepthFirstTraverser<CellGraphNodeNew> depthFirstTraverser = CellGraph.GetDepthFirstTraverser();
		checked
		{
			foreach (CellGraphNodeNew item in depthFirstTraverser)
			{
				hashSet.Add(item.Id);
				num5 = Math.Max(num5, depthFirstTraverser.Iterator.Depth);
				if (item is CellGraphCellNode)
				{
					num++;
				}
				if (!(item is AnyCellGraphNew.AnyObjectNode anyObjectNode))
				{
					continue;
				}
				num2++;
				list.Add((ulong)anyObjectNode.Size);
				foreach (CellGraphCellNode item2 in anyObjectNode.Children.OfType<CellGraphCellNode>())
				{
					num3++;
					hashSet.Add(item2.Id);
				}
				foreach (CellGraphObjectNode item3 in anyObjectNode.Children.OfType<CellGraphObjectNode>())
				{
					num4++;
					hashSet.Add(item3.Id);
				}
			}
			dumpReport.AddDiagnosticObject("Object Size Distribution", Histogram.CreateLogHistogram("Object Size", "#", list, (ulong x) => new ByteSize(x)));
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("Count of cells", num);
			diagnosticDumpTable.AddRow("Count of objects", num2);
			diagnosticDumpTable.AddRow("Count of cell refs", num3);
			diagnosticDumpTable.AddRow("Count of object refs", num4);
			diagnosticDumpTable.AddRow("Max graph depth", num5);
			diagnosticDumpTable.AddRow("Count of unique ids", hashSet.Count);
			dumpReport.AddDiagnosticObject("Details", diagnosticDumpTable);
			return dumpReport;
		}
	}
}
