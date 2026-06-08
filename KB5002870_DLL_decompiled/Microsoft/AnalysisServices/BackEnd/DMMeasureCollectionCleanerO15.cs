namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMMeasureCollectionCleanerO15 : DMMeasureCollectionReaderWriter, ICleaner<IDataModelingMeasureCollection, DataModelingMeasure>
{
	public void Clean(IDataModelingMeasureCollection objectCollection, DataModelingSandboxAmo sandbox)
	{
		MdxScript defaultScript = DMMeasureCollectionReaderWriter.GetDefaultScript(sandbox, createIfNotFound: false);
		((ModelComponent)defaultScript).Annotations.Clear();
		((ModelComponentCollection)defaultScript.CalculationProperties).Clear();
		defaultScript.Commands.Clear();
	}
}
