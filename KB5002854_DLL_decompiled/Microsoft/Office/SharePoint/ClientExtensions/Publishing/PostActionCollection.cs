using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class PostActionCollection : CollectionBase
{
	public PostAction this[int index] => (PostAction)base.List[index];

	public int Add(PostAction postAction)
	{
		return base.List.Add(postAction);
	}

	public int IndexOf(PostAction postAction)
	{
		return base.List.IndexOf(postAction);
	}

	public void Remove(PostAction postAction)
	{
		base.List.Remove(postAction);
	}

	public void CopyTo(PostAction[] postActions, int index)
	{
		base.List.CopyTo(postActions, index);
	}

	public void Insert(int index, PostAction value)
	{
		base.List.Insert(index, value);
	}

	public bool Contains(PostAction value)
	{
		return base.List.Contains(value);
	}

	public new PostActionEnumerator GetEnumerator()
	{
		return new PostActionEnumerator(this);
	}
}
