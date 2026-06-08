using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility;

internal class CustomFieldLookupTable
{
	private Dictionary<Guid, LookupTableDataSet.LookupTableTreesRow> _values;

	private IDictionary<object, object> _hierarchy;

	private LookupTableDataSet.LookupTablesRow _definition;

	public IDictionary<Guid, LookupTableDataSet.LookupTableTreesRow> Values => _values;

	public IDictionary<object, object> Hierarchy => _hierarchy;

	public LookupTableDataSet.LookupTablesRow LookupTablesRow => _definition;

	public CustomFieldLookupTable(LookupTableDataSet.LookupTablesRow definition, IEnumerable<LookupTableDataSet.LookupTableTreesRow> valueRows)
	{
		_definition = definition;
		_values = new Dictionary<Guid, LookupTableDataSet.LookupTableTreesRow>();
		bool flag = false;
		foreach (LookupTableDataSet.LookupTableTreesRow valueRow in valueRows)
		{
			_values[valueRow.LT_STRUCT_UID] = valueRow;
			flag = flag || !valueRow.IsLT_PARENT_STRUCT_UIDNull();
		}
		if (!flag)
		{
			return;
		}
		_hierarchy = new Dictionary<object, object>();
		foreach (LookupTableDataSet.LookupTableTreesRow valueRow2 in valueRows)
		{
			_hierarchy[valueRow2.LT_STRUCT_UID] = (valueRow2.IsLT_PARENT_STRUCT_UIDNull() ? null : ((object)valueRow2.LT_PARENT_STRUCT_UID));
		}
	}

	public int Compare(object x, object y, bool strict)
	{
		LookupTableDataSet.LookupTableTreesRow value = null;
		LookupTableDataSet.LookupTableTreesRow value2 = null;
		if (x != null)
		{
			_values.TryGetValue((Guid)x, out value);
		}
		if (y != null)
		{
			_values.TryGetValue((Guid)y, out value2);
		}
		return PSUtility.Compare(value, value2, (LookupTableDataSet.LookupTableTreesRow l, LookupTableDataSet.LookupTableTreesRow r) => (int)Math.Ceiling(l.LT_VALUE_SORT_INDEX - r.LT_VALUE_SORT_INDEX));
	}
}
