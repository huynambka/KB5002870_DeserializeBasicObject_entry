using System.Collections;

namespace System.Web.OData.Query;

internal interface ICountOptionCollection : IEnumerable
{
	long? TotalCount { get; }
}
