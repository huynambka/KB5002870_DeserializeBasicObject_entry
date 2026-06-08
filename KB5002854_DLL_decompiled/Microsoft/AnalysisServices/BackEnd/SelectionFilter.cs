using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
[XmlSerializerAssembly("Microsoft.AnalysisServices.Excel.BackEnd.XmlSerializers")]
public sealed class SelectionFilter
{
	private SelectionMode selectionType;

	private List<object> items;

	public SelectionMode SelectionType
	{
		get
		{
			return selectionType;
		}
		set
		{
			selectionType = value;
		}
	}

	public List<object> Items
	{
		get
		{
			return items;
		}
		set
		{
			items = value;
		}
	}

	public SelectionFilter()
	{
		selectionType = SelectionMode.None;
		items = new List<object>();
	}

	public void ClearItems()
	{
		items.Clear();
	}

	public void AddToItems(object obj)
	{
		items.Add(obj);
	}

	public void AddRangeToItems(ICollection range)
	{
		foreach (object item in range)
		{
			items.Add(item);
		}
	}

	public bool IsCompatibleWithDataType(OleDbType type)
	{
		if (Items.Count != 0)
		{
			return Items.All((object item) => CommandParameters.IsValueCompatibleWithDataType(item, type));
		}
		return true;
	}

	internal FilterExpression GetFilterExpression()
	{
		FilterExpression filterExpression = null;
		if (selectionType == SelectionMode.None || items.Count == 0)
		{
			return filterExpression;
		}
		List<FilterExpression> filterConditions2;
		bool filterConditions = GetFilterConditions((ConditionalOperator)1, out filterConditions2);
		if (filterConditions2 != null && filterConditions2.Count > 0)
		{
			if (filterConditions2.Count == 1)
			{
				filterExpression = filterConditions2[0];
			}
			else if (filterConditions2.Count > 1)
			{
				filterExpression = new LogicalExpression((LogicalOperator)2, filterConditions2);
			}
			if (selectionType == SelectionMode.Deselect)
			{
				List<FilterExpression> list = new List<FilterExpression>();
				list.Add(filterExpression);
				filterExpression = new LogicalExpression((LogicalOperator)3, list);
				if (!filterConditions)
				{
					List<FilterExpression> list2 = new List<FilterExpression>();
					list2.Add(filterExpression);
					list2.Add(new ConditionalExpression((ConditionalOperator)1, null));
					filterExpression = new LogicalExpression((LogicalOperator)2, list2);
				}
			}
		}
		return filterExpression;
	}

	private bool GetFilterConditions(ConditionalOperator conditionalOperator, out List<FilterExpression> filterConditions)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		filterConditions = new List<FilterExpression>(items.Count);
		foreach (object item in items)
		{
			filterConditions.Add(new ConditionalExpression(conditionalOperator, item));
			if (!flag && item == null)
			{
				flag = true;
			}
		}
		return flag;
	}
}
