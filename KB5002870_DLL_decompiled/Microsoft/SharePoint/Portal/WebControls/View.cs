using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Serializable]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class View
{
	private string name = "";

	private bool retrieveAllItems;

	private bool allowItemLimiting = true;

	private bool allowPaging = true;

	private string titleField = "";

	private List<Filter> queryValues = new List<Filter>();

	private List<Filter> filterValues = new List<Filter>();

	private List<string> fields = new List<string>();

	private uint maxItems;

	private uint maxItemsInPage;

	private bool allowUserQueries = true;

	private string sortExpression = "";

	private bool displayStreamableFields;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public bool AllowUserQueries
	{
		get
		{
			return allowUserQueries;
		}
		set
		{
			allowUserQueries = value;
		}
	}

	public string SortExpression
	{
		get
		{
			return sortExpression;
		}
		set
		{
			sortExpression = value;
		}
	}

	public uint MaxItemsInPage
	{
		get
		{
			return maxItemsInPage;
		}
		set
		{
			maxItemsInPage = value;
		}
	}

	public uint MaxItems
	{
		get
		{
			return maxItems;
		}
		set
		{
			maxItems = value;
		}
	}

	public List<string> Fields => fields;

	public List<Filter> FilterValues => filterValues;

	public List<Filter> QueryValues => queryValues;

	public string TitleField
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public bool AllowPaging
	{
		get
		{
			return allowPaging;
		}
		set
		{
			allowPaging = value;
		}
	}

	public bool AllowItemLimiting
	{
		get
		{
			return allowItemLimiting;
		}
		set
		{
			allowItemLimiting = value;
		}
	}

	public bool RetrieveAllItems
	{
		get
		{
			return retrieveAllItems;
		}
		set
		{
			retrieveAllItems = value;
		}
	}

	public bool DisplayStreamableFields
	{
		get
		{
			return displayStreamableFields;
		}
		set
		{
			displayStreamableFields = value;
		}
	}

	public void AddField(string fieldName)
	{
		fields.Add(fieldName);
	}

	internal void CopyTo(View otherView)
	{
		if (otherView != null)
		{
			otherView.AllowItemLimiting = AllowItemLimiting;
			otherView.AllowPaging = AllowPaging;
			otherView.AllowUserQueries = AllowUserQueries;
			otherView.DisplayStreamableFields = DisplayStreamableFields;
			if (Fields != null)
			{
				otherView.fields = new List<string>(Fields);
			}
			if (FilterValues != null)
			{
				otherView.filterValues = new List<Filter>(FilterValues);
			}
			otherView.MaxItems = MaxItems;
			otherView.MaxItemsInPage = MaxItemsInPage;
			otherView.Name = Name;
			if (QueryValues != null)
			{
				otherView.queryValues = new List<Filter>(QueryValues);
			}
			otherView.RetrieveAllItems = RetrieveAllItems;
			otherView.SortExpression = SortExpression;
			otherView.TitleField = TitleField;
		}
	}
}
