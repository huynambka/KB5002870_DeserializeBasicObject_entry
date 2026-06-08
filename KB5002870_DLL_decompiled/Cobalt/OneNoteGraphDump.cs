using System;
using System.Globalization;
using Cobalt.CellStorage;
using Cobalt.ProgressReporting;

namespace Cobalt;

public class OneNoteGraphDump : Dump
{
	public OneNoteCellGraph OneNoteCellGraph { get; private set; }

	public OneNoteGraphDump(CellDataElementGraph dataElementGraph)
	{
		OneNoteCellGraph = new OneNoteCellGraph(dataElementGraph);
	}

	public static bool IsOneNote(CellGraphNew cellGraph)
	{
		if (!(cellGraph.SchemaId == CellStorageUsageConstants.OneNoteCellSchemaId))
		{
			return cellGraph.SchemaId == CellStorageUsageConstants.OneNoteTocCellSchemaId;
		}
		return true;
	}

	public override DumpReport GetReport(Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Analyzing OneNote structure"))
		{
			DumpReport dumpReport = new DumpReport("OneNote");
			dumpReport.MarkChecked();
			if (OneNoteCellGraph.SchemaId == CellStorageUsageConstants.OneNoteCellSchemaId)
			{
				AnalyzeSection(dumpReport, OneNoteCellGraph, progress);
			}
			else if (OneNoteCellGraph.SchemaId == CellStorageUsageConstants.OneNoteCellSchemaId)
			{
				AnalyzeToc(dumpReport, OneNoteCellGraph, progress);
			}
			else
			{
				dumpReport.AddIssue("Unrecognized OneNote schema {0}", OneNoteCellGraph.SchemaId);
			}
			return dumpReport;
		}
	}

	public static void AnalyzeSection(DumpReport dumpReport, OneNoteCellGraph oneNoteCellGraph, Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Analyzing section"))
		{
			try
			{
				foreach (CellGraphNodeNew item in oneNoteCellGraph.GetDepthFirstTraverser())
				{
					_ = item;
					progress.Tickle();
				}
			}
			catch (Exception ex)
			{
				dumpReport.AddIssue("Exception ({0}) during depth first traversal of OneNote graph", ex.ToString());
			}
		}
	}

	public static void AnalyzeToc(DumpReport dumpReport, OneNoteCellGraph oneNoteCellGraph, Progress progress)
	{
		using (progress = Progress.Ensure(progress, "Analyzing OneNote TOC table of contents"))
		{
			try
			{
				int num = 0;
				bool flag = false;
				bool flag2 = false;
				CellId cellId = new CellId("{{{84defab9-aaa3-4a0d-a3a8-520c77ac7073},1},{{111E4CF3-7FEF-4087-AF6A-B9544ACD334D},1}}");
				ExtendedGuid extendedGuid = new ExtendedGuid("{{84defab9-aaa3-4a0d-a3a8-520c77ac7073},1}");
				foreach (CellGraphNodeNew item in oneNoteCellGraph.GetDepthFirstTraverser())
				{
					progress.Tickle();
					if (item is CellGraphCellNode cellGraphCellNode)
					{
						if (cellGraphCellNode.CellId.Context == extendedGuid)
						{
							flag2 = true;
						}
						if (cellGraphCellNode.CellId == cellId)
						{
							flag = true;
						}
						num = checked(num + 1);
					}
				}
				if (num != 2)
				{
					dumpReport.AddIssue("TOC cell count doesn't match, and it contains " + num.ToString(CultureInfo.InvariantCulture) + " cells");
				}
				if (!flag)
				{
					dumpReport.AddIssue("TOC doesn't contain the OneNote header");
				}
				if (!flag2)
				{
					dumpReport.AddIssue("TOC doesn't contain the OneNote context");
				}
			}
			catch (Exception ex)
			{
				dumpReport.AddIssue("Exception ({0}) during depth first traversal of CellGraph", ex.ToString());
			}
		}
	}
}
