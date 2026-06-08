using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class EntryPointsEnumerator : IEnumerator
{
	private IEnumerator myCollectionEnumerator;

	object IEnumerator.Current => myCollectionEnumerator.Current;

	public EntryPoints Current => (EntryPoints)myCollectionEnumerator.Current;

	public EntryPointsEnumerator(EntryPointsCollection collection)
	{
		myCollectionEnumerator = ((CollectionBase)collection).GetEnumerator();
	}

	public bool MoveNext()
	{
		return myCollectionEnumerator.MoveNext();
	}

	public void Reset()
	{
		myCollectionEnumerator.Reset();
	}
}
