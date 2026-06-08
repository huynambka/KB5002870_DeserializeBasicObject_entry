namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class DMHierarchyCleanerDenali : ICleaner<DataModelingHierarchyCollection, DataModelingHierarchy>
{
	public void Clean(DataModelingHierarchyCollection collection, DataModelingSandboxAmo sandbox)
	{
		DataModelingTableAmo dataModelingTableAmo = (DataModelingTableAmo)collection.Table;
		((ModelComponentCollection)dataModelingTableAmo.Dimension.Hierarchies).Clear();
		((ModelComponent)dataModelingTableAmo.Dimension).Annotations.Remove("EmptyHierarchyNames");
		sandbox.UpdateServerObject((MajorObject)(object)dataModelingTableAmo.Dimension, (UpdateOptions)1);
		sandbox.UpdateServerObject((MajorObject)(object)sandbox.Cube, (UpdateOptions)1);
	}
}
