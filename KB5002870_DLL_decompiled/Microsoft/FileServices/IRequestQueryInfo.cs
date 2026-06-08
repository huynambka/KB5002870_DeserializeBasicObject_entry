namespace Microsoft.FileServices;

internal interface IRequestQueryInfo
{
	bool IsExpandPropertyRequested(string expandQueryName, string expandQueryValue);
}
