namespace Microsoft.SharePoint.Upgrade;

internal struct SPMap<T, K>
{
	public T From;

	public K To;

	public SPMap(T from, K to)
	{
		From = from;
		To = to;
	}
}
