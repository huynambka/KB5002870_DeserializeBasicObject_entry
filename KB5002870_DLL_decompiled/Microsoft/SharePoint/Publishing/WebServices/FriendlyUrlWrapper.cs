using System;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class FriendlyUrlWrapper : IPageable, IComparable
{
	public int TermInternalId;

	public int TermSetInternalId;

	public FriendlyUrl FriendlyUrlNode;

	public long PagingId
	{
		get
		{
			checked
			{
				return TermInternalId + (unchecked((long)TermSetInternalId) << 32);
			}
		}
	}

	public int CompareTo(object obj)
	{
		int result = -1;
		if (obj is IPageable pageable)
		{
			result = PagingId.CompareTo(pageable.PagingId);
		}
		return result;
	}
}
