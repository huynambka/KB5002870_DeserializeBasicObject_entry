using Microsoft.SharePoint.Client.Rest;

namespace Microsoft.SharePoint.Client;

public class RESTfulQuery
{
	internal RestSelectExpandQuery Select { get; set; }

	internal RestSelectExpandQuery Expand { get; set; }

	internal RestClientQueryableExpression QueryableExpression { get; set; }

	internal bool? InlineCount { get; set; }

	public int? Skip
	{
		get
		{
			if (QueryableExpression != null)
			{
				return QueryableExpression.Skip;
			}
			return null;
		}
	}

	public int? Top
	{
		get
		{
			if (QueryableExpression != null)
			{
				return QueryableExpression.Take;
			}
			return null;
		}
	}

	internal RESTfulQuery()
	{
	}

	public bool ShouldSelectProperty(string propName)
	{
		if (Select != null && !Select.IsEmpty && !Select.HasWildcard && !Select.Properties.ContainsKey(propName))
		{
			if (Expand != null)
			{
				return Expand.Properties.ContainsKey(propName);
			}
			return false;
		}
		return true;
	}

	public bool ShouldSelectProperty(string propName, bool excludeFromDefaultRetrieval)
	{
		if (excludeFromDefaultRetrieval)
		{
			if (Select == null || !Select.Properties.ContainsKey(propName))
			{
				if (Expand != null)
				{
					return Expand.Properties.ContainsKey(propName);
				}
				return false;
			}
			return true;
		}
		return ShouldSelectProperty(propName);
	}

	public bool ShouldExpandProperty(string propName)
	{
		if (ShouldSelectProperty(propName) && Expand != null && Expand.Properties.ContainsKey(propName))
		{
			return true;
		}
		return false;
	}

	internal RESTfulQuery CreateQueryForProperty(string propName)
	{
		RESTfulQuery rESTfulQuery = new RESTfulQuery();
		RestSelectExpandQuery value = null;
		if (Select != null && Select.Properties.TryGetValue(propName, out value))
		{
			rESTfulQuery.Select = value;
		}
		RestSelectExpandQuery value2 = null;
		if (Expand != null && Expand.Properties.TryGetValue(propName, out value2))
		{
			rESTfulQuery.Expand = value2;
		}
		return rESTfulQuery;
	}
}
