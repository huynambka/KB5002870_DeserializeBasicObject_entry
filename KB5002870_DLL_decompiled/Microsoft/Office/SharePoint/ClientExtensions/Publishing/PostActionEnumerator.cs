using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class PostActionEnumerator : IEnumerator
{
	private IEnumerator myCollectionEnumerator;

	object IEnumerator.Current => myCollectionEnumerator.Current;

	public PostAction Current => (PostAction)myCollectionEnumerator.Current;

	public PostActionEnumerator(PostActionCollection collection)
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
