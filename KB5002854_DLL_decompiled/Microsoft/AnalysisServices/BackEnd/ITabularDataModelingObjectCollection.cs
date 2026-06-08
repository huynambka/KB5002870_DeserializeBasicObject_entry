namespace Microsoft.AnalysisServices.BackEnd;

internal interface ITabularDataModelingObjectCollection<TOMObject, DataModelingObject>
{
	DataModelingObject CreateItem(TOMObject item);
}
