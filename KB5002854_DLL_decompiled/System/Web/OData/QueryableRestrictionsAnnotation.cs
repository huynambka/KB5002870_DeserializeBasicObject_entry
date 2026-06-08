using System.Web.Http;

namespace System.Web.OData;

public class QueryableRestrictionsAnnotation
{
	public QueryableRestrictions Restrictions { get; private set; }

	public QueryableRestrictionsAnnotation(QueryableRestrictions restrictions)
	{
		if (restrictions == null)
		{
			throw Error.ArgumentNull("restrictions");
		}
		Restrictions = restrictions;
	}
}
