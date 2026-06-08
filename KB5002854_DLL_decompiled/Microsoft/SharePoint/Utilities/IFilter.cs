namespace Microsoft.SharePoint.Utilities;

internal interface IFilter<T>
{
	void Add(T element);

	bool Query(T element);

	void Clear();
}
