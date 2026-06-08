namespace Microsoft.Office.Server.Search.Administration;

internal interface IRefactoringDispatcher
{
	bool IsCompleted { get; }

	int Progress { get; }

	void Update();
}
