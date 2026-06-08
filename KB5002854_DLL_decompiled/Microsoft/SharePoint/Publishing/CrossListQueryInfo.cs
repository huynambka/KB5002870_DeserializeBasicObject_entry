using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CrossListQueryInfo
{
	private string query;

	private string lists;

	private uint rowLimit = uint.MaxValue;

	private string viewFields;

	private string webs;

	private bool filterByAudience;

	private bool groupByAudience;

	private string audienceFieldId;

	private bool groupByAscending;

	private bool showUntargetedItems;

	private string webUrl;

	private bool useCache = true;

	private bool requestThrottleOverride;

	public string Query
	{
		get
		{
			return query;
		}
		set
		{
			query = value;
		}
	}

	public string Lists
	{
		get
		{
			return lists;
		}
		set
		{
			lists = value;
		}
	}

	public uint RowLimit
	{
		get
		{
			return rowLimit;
		}
		set
		{
			rowLimit = value;
		}
	}

	public string ViewFields
	{
		get
		{
			return viewFields;
		}
		set
		{
			viewFields = value;
		}
	}

	public string Webs
	{
		get
		{
			return webs;
		}
		set
		{
			webs = value;
		}
	}

	public bool FilterByAudience
	{
		get
		{
			return filterByAudience;
		}
		set
		{
			filterByAudience = value;
		}
	}

	public bool GroupByAudience
	{
		get
		{
			return groupByAudience;
		}
		set
		{
			groupByAudience = value;
		}
	}

	public string AudienceFieldId
	{
		get
		{
			if (!string.IsNullOrEmpty(audienceFieldId))
			{
				return audienceFieldId;
			}
			return CrossListQueryCacheConstants.AudienceFieldColumnId;
		}
		set
		{
			audienceFieldId = value;
		}
	}

	public bool GroupByAscending
	{
		get
		{
			return groupByAscending;
		}
		set
		{
			groupByAscending = value;
		}
	}

	public bool ShowUntargetedItems
	{
		get
		{
			return showUntargetedItems;
		}
		set
		{
			showUntargetedItems = value;
		}
	}

	public string WebUrl
	{
		get
		{
			return webUrl;
		}
		set
		{
			webUrl = value;
		}
	}

	public bool UseCache
	{
		get
		{
			return useCache;
		}
		set
		{
			useCache = value;
		}
	}

	internal bool RequestThrottleOverride
	{
		get
		{
			return requestThrottleOverride;
		}
		set
		{
			requestThrottleOverride = value;
		}
	}
}
