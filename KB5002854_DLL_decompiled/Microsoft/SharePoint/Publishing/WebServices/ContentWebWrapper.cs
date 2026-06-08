using System;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal class ContentWebWrapper : IPageable, IComparable
{
	public FriendlyUrlBasedWeb Web;

	public long PagingId => Math.Abs(Web.WebId.GetHashCode());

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
