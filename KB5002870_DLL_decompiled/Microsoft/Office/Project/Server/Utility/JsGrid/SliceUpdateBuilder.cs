using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal class SliceUpdateBuilder
{
	private IEnumerable<GridColumn> _gridColumns;

	private IEnumerable<GridField> _gridFields;

	private IDictionary<string, string> _newColumnKeyAfterExistingColumnKeyMap;

	private IEnumerable<PivotedGridColumn> _pivotedColumns;

	public DictionaryFieldValueWriter FieldValueWriter { get; private set; }

	public SliceUpdateBuilder()
	{
		FieldValueWriter = new DictionaryFieldValueWriter();
	}

	public void Append(IEnumerable<GridColumn> gridColumns)
	{
		if (gridColumns != null)
		{
			if (_gridColumns == null)
			{
				_gridColumns = new List<GridColumn>();
			}
			_gridColumns = _gridColumns.Concat(gridColumns).ToArray();
		}
	}

	public void Append(IEnumerable<GridField> gridFields)
	{
		if (gridFields != null)
		{
			if (_gridFields == null)
			{
				_gridFields = new List<GridField>();
			}
			_gridFields = _gridFields.Concat(gridFields).ToArray();
		}
	}

	public void Append(IDictionary<string, string> colKeyAfterColKeyMap)
	{
		if (colKeyAfterColKeyMap != null)
		{
			if (_newColumnKeyAfterExistingColumnKeyMap == null)
			{
				_newColumnKeyAfterExistingColumnKeyMap = new Dictionary<string, string>();
			}
			_newColumnKeyAfterExistingColumnKeyMap.AppendDictionary(colKeyAfterColKeyMap);
		}
	}

	public void Append(IEnumerable<PivotedGridColumn> pivotedColumns)
	{
		if (pivotedColumns != null)
		{
			if (_pivotedColumns == null)
			{
				_pivotedColumns = new List<PivotedGridColumn>();
			}
			_pivotedColumns = _pivotedColumns.Concat(pivotedColumns).ToArray();
		}
	}

	public SliceUpdate ToSliceUpdate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SliceUpdate val = new SliceUpdate();
		val.GridColumns = _gridColumns;
		val.GridFields = _gridFields;
		val.GetAfterColumnKey = (string colKey) => _newColumnKeyAfterExistingColumnKeyMap[colKey];
		val.NewValues = FieldValueWriter.Values;
		val.PivotedColumns = _pivotedColumns;
		return val;
	}
}
