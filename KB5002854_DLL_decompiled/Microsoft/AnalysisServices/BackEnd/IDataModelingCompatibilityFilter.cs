namespace Microsoft.AnalysisServices.BackEnd;

public interface IDataModelingCompatibilityFilter
{
	bool IsAnythingInDataModelFiltered { get; }

	bool IsValid(IDataModelingCompatibilityObject obj);
}
