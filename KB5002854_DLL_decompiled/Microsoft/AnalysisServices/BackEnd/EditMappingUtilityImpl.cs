namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class EditMappingUtilityImpl
{
	internal EditMappingUtility Parent { get; private set; }

	protected EditMappingUtilityImpl(EditMappingUtility parent)
	{
		Parent = parent;
	}

	internal abstract void UpdateMappings(MappingDataTable originalDataTable, MappingDataTable newDataTable, bool refreshData);

	internal abstract void UpdateTextMetaData(string dataSourceID, string dbTableName, string sqlQuery, SandboxUpdateOptions updateOptions);
}
