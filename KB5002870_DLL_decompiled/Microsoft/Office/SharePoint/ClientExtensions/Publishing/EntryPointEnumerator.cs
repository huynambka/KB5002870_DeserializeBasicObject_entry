using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class EntryPointEnumerator : IEnumerator
{
	private IEnumerator myCollectionEnumerator;

	object IEnumerator.Current => myCollectionEnumerator.Current;

	public EntryPoint Current => (EntryPoint)myCollectionEnumerator.Current;

	public EntryPointEnumerator(EntryPoints collection)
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
