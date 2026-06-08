namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingHierarchy : IDataModelingObject, ITranslatableObject
{
	string ID { get; }
}
