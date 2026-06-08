namespace Microsoft.AnalysisServices.BackEnd;

public interface IModelOperationController
{
	bool StartOperation(bool cancelable);

	void EndOperation();

	void CancelOperation();
}
