using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class OfficeApplicationManifestEnumerator : IEnumerator
{
	private IEnumerator myCollectionEnumerator;

	object IEnumerator.Current => myCollectionEnumerator.Current;

	public OfficeApplicationManifest Current => (OfficeApplicationManifest)myCollectionEnumerator.Current;

	public OfficeApplicationManifestEnumerator(OfficeApplicationCollection collection)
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
