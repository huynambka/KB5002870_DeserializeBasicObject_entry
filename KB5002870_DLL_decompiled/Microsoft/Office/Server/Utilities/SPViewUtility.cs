using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal class SPViewUtility
{
	private string title;

	private bool isPaged;

	private int pageSize;

	private List<FieldSortDirection> groupByFields = new List<FieldSortDirection>();

	private List<FieldSortDirection> orderByFields = new List<FieldSortDirection>();

	public string Title => title;

	public bool IsPaged => isPaged;

	public int PageSize => pageSize;

	public bool IsGrouped
	{
		get
		{
			if (GroupByFields.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	public IList<FieldSortDirection> GroupByFields => groupByFields;

	public bool IsSorted
	{
		get
		{
			if (OrderByFields.Count > 0)
			{
				return true;
			}
			return false;
		}
	}

	public IList<FieldSortDirection> OrderByFields => orderByFields;

	public string Query
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (IsGrouped)
			{
				stringBuilder.Append("<GroupBy>");
				AppendAsFieldRef(stringBuilder, GroupByFields);
				stringBuilder.Append("</GroupBy>");
			}
			if (IsSorted)
			{
				stringBuilder.Append("<OrderBy>");
				AppendAsFieldRef(stringBuilder, OrderByFields);
				stringBuilder.Append("</OrderBy>");
			}
			return stringBuilder.ToString();
		}
	}

	public static SPViewUtility Create(SPView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		SPViewUtility sPViewUtility = new SPViewUtility();
		sPViewUtility.title = view.Title;
		sPViewUtility.isPaged = view.Paged;
		sPViewUtility.pageSize = checked((int)view.RowLimit);
		ParseQuery(view.Query, sPViewUtility);
		return sPViewUtility;
	}

	public static void ParseQuery(string query, SPViewUtility viewUtility)
	{
		string s = "<Query>" + query + "</Query>";
		StringReader input = new StringReader(s);
		XmlReader xmlReader = XmlReader.Create(input);
		while (xmlReader.Read())
		{
			if (xmlReader.NodeType != XmlNodeType.Element || (!xmlReader.Name.Equals("groupby", StringComparison.OrdinalIgnoreCase) && !xmlReader.Name.Equals("orderby", StringComparison.OrdinalIgnoreCase)))
			{
				continue;
			}
			if (viewUtility == null)
			{
				throw new ArgumentNullException("viewUtility");
			}
			IList<FieldSortDirection> list = viewUtility.GroupByFields;
			if (xmlReader.Name.Equals("orderby", StringComparison.OrdinalIgnoreCase))
			{
				list = viewUtility.OrderByFields;
			}
			if (!xmlReader.ReadToDescendant("FieldRef") || !xmlReader.HasAttributes)
			{
				continue;
			}
			string name = null;
			SortDirection direction = SortDirection.Ascending;
			while (xmlReader.MoveToNextAttribute())
			{
				if (xmlReader.Name.Equals("name", StringComparison.OrdinalIgnoreCase))
				{
					name = xmlReader.Value;
				}
				else if (xmlReader.Name.Equals("ascending", StringComparison.OrdinalIgnoreCase) && xmlReader.Value.Equals("false", StringComparison.OrdinalIgnoreCase))
				{
					direction = SortDirection.Descending;
				}
				list.Add(new FieldSortDirection(name, direction));
			}
		}
	}

	private void AppendAsFieldRef(StringBuilder output, IList<FieldSortDirection> fields)
	{
		foreach (FieldSortDirection field in fields)
		{
			output.Append("<FieldRef name=\"");
			output.Append(field.Name);
			output.Append("\"");
			if (field.Direction == SortDirection.Descending)
			{
				output.Append(" ascending=\"FALSE\"");
			}
			output.Append("/>");
		}
	}
}
