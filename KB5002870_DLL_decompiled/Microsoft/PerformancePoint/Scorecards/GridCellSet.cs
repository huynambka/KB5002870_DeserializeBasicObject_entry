using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridCellSet : ICloneable
{
	private DictionaryWrapper<string, GridCell> table = new DictionaryWrapper<string, GridCell>();

	private GridFormatInfo defaultCellFormatInfo;

	[XmlElement]
	public DictionaryWrapper<string, GridCell> Table
	{
		get
		{
			return table;
		}
		set
		{
			table = value;
		}
	}

	[XmlIgnore]
	public GridFormatInfo DefaultCellFormatInfo
	{
		get
		{
			return defaultCellFormatInfo;
		}
		set
		{
			defaultCellFormatInfo = value;
		}
	}

	[XmlIgnore]
	protected GridCell this[List<GridHeaderItem> headers]
	{
		get
		{
			return Get(headers, returnEmptyCellOnNull: true);
		}
		set
		{
			string key = CreateKey(headers);
			table[key] = value;
		}
	}

	[XmlIgnore]
	public GridCell this[GridHeaderItem rowHeader, GridHeaderItem colHeader]
	{
		get
		{
			return Get(rowHeader, colHeader, returnEmptyCellOnNull: true);
		}
		set
		{
			List<GridHeaderItem> path = rowHeader.GetPath();
			List<GridHeaderItem> path2 = colHeader.GetPath();
			path.AddRange(path2);
			this[path] = value;
		}
	}

	public GridCellSet()
	{
	}

	public GridCellSet(GridCellSet template)
	{
		if (template != null)
		{
			table = new DictionaryWrapper<string, GridCell>(template.table);
		}
	}

	public GridCell Get(List<GridHeaderItem> headers, bool returnEmptyCellOnNull)
	{
		string key = CreateKey(headers);
		GridCell gridCell = (table.ContainsKey(key) ? table[key] : ((!returnEmptyCellOnNull) ? null : new GridCell()));
		if (gridCell != null)
		{
			gridCell.ResolvedFormatInfo = GridFormatInfo.Resolve(gridCell.FormatInfo, defaultCellFormatInfo);
		}
		return gridCell;
	}

	public GridCell Get(GridHeaderItem rowHeader, GridHeaderItem colHeader, bool returnEmptyCellOnNull)
	{
		List<GridHeaderItem> path = rowHeader.GetPath();
		List<GridHeaderItem> path2 = colHeader.GetPath();
		path.AddRange(path2);
		string key = CreateKey(path);
		GridCell gridCell = (table.ContainsKey(key) ? table[key] : ((!returnEmptyCellOnNull) ? null : new GridCell()));
		if (gridCell != null)
		{
			gridCell.ResolvedFormatInfo = GridFormatInfo.Resolve(gridCell.FormatInfo, colHeader.CellFormatInfo, rowHeader.CellFormatInfo, defaultCellFormatInfo);
		}
		return gridCell;
	}

	private string CreateKey(List<GridHeaderItem> headers)
	{
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int num = headers.Count - 1; num >= 0; num--)
		{
			GridHeaderItem gridHeaderItem = headers[num];
			string text = (string.IsNullOrEmpty(gridHeaderItem.DimensionValue) ? gridHeaderItem.DisplayText : gridHeaderItem.DimensionValue);
			if (!string.IsNullOrEmpty(text) && !sortedDictionary.ContainsKey(text))
			{
				string value = string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[2] { text, gridHeaderItem.Id });
				sortedDictionary.Add(text, value);
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> item in sortedDictionary)
		{
			stringBuilder.Append(item.Key);
			stringBuilder.Append(":");
			stringBuilder.Append(item.Value);
			stringBuilder.Append("_");
		}
		return stringBuilder.ToString();
	}

	public void ClearTags()
	{
		foreach (GridCell value in table.Values)
		{
			value.Tag = null;
		}
	}

	public object Clone()
	{
		return new GridCellSet(this);
	}
}
