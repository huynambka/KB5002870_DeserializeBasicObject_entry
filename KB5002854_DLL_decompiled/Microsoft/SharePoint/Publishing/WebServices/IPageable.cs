using System;

namespace Microsoft.SharePoint.Publishing.WebServices;

internal interface IPageable : IComparable
{
	long PagingId { get; }
}
