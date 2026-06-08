namespace Microsoft.Office.Server.Search.Query.Rules;

public interface IUpdateChecker
{
	bool IsReadOnly { get; }

	void OnPreChange(string objectName);

	void OnAfterChange();
}
