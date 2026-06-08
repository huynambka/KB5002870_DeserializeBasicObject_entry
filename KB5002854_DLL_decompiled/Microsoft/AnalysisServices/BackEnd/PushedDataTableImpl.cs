using System.Collections.Generic;

namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class PushedDataTableImpl
{
	internal DataModelingSandbox Sandbox => PushedDataTable.Sandbox;

	internal PushedDataTable PushedDataTable { get; private set; }

	protected PushedDataTableImpl(PushedDataTable parent)
	{
		PushedDataTable = parent;
	}

	internal abstract void ConvertPastedTablesToMetadataEmbedding(out List<DataModelingTable> truncatedTables);

	internal abstract void CreateTable(CreateTableParameters parameters);

	internal abstract void PushData(DataModelingTable table, PushedDataSource pushedDataSource, PushedDataInfo pushedDataInfo, Dictionary<string, int> newColumnOrderMap);

	internal abstract void CreateLinkedTable(CreateTableParameters parameters, out string[] columnIDs);

	internal abstract void PushDataForExcel(DataModelingTable table, string xml, bool lastChunk);
}
