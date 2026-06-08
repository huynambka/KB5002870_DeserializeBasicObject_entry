using System.Collections;

namespace System.Web.OData.Query;

public interface ITruncatedCollection : IEnumerable
{
	int PageSize { get; }

	bool IsTruncated { get; }
}
