namespace Microsoft.Office.Visio.Server.Model;

internal interface ILookupTable
{
	bool ContainsKey(object key);

	bool TryGetItem(object key, out object item);

	void Add(object key, object item);
}
