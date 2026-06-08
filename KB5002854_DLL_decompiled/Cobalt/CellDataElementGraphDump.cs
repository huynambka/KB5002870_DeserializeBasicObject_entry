using System.Linq;
using Cobalt.CellStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class CellDataElementGraphDump : Dump
{
	public CellDataElementGraph CellDataElementGraph { get; private set; }

	public CellDataElementGraphDump(DataElementGraphStore dataElementGraphStore)
	{
		CellDataElementGraph = new CellDataElementGraph(dataElementGraphStore);
	}

	public static bool IsCellDataElementGraph(DataElementGraphNew dataElementGraph)
	{
		return dataElementGraph.GetDepthFirstTraverser().Any((DataElementGraphNode x) => x is StorageManifestNode);
	}

	public override DumpReport GetReport(Progress progress)
	{
		DumpReport dumpReport = new DumpReport("CellDataElementGraph");
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		checked
		{
			foreach (DataElementGraphNode item in CellDataElementGraph.GetDepthFirstTraverser())
			{
				if (item is ObjectGroupNode objectGroupNode)
				{
					num += objectGroupNode.Objects.Count();
					foreach (ObjectPartition @object in objectGroupNode.Objects)
					{
						num3 += @object.ObjectReferences.Count;
						num4 += @object.CellReferences.Count;
					}
				}
				if (item is CellNodeX)
				{
					num2++;
				}
			}
			DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
			diagnosticDumpTable.AddRow("# objects", num);
			diagnosticDumpTable.AddRow("# cells", num2);
			diagnosticDumpTable.AddRow("# object refs", num3);
			diagnosticDumpTable.AddRow("# cell refs", num4);
			dumpReport.AddDiagnosticObject("Metrics", diagnosticDumpTable);
			dumpReport.MarkChecked();
			return dumpReport;
		}
	}
}
