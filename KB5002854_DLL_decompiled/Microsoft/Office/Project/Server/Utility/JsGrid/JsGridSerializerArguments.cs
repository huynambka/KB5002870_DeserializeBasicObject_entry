using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

[Serializable]
public sealed class JsGridSerializerArguments
{
	public string[] AutoFilterColumnKeys { get; set; }

	public bool DisableGantt { get; set; }

	public bool DisableRecordKeyHash { get; set; }

	public Guid? GanttSchemeUid { get; set; }

	public string[] GroupColumnNames { get; set; }

	public bool[] GroupColumnOrders { get; set; }

	public Guid GroupSchemeUid { get; set; }

	public bool HideTopOutlineLevel { get; set; }

	public string HierarchyStateJson { get; set; }

	public string[] PagingInfo { get; set; }

	public uint? RememberedRecordKeyHash { get; set; }

	public int RequestType { get; set; }

	public string RowAutoFilterStateJson { get; set; }

	public string RowFilterXml { get; set; }

	public string[] SortColumnNames { get; set; }

	public bool[] SortColumnOrders { get; set; }

	public bool SerializeLookupTableInfo { get; set; }

	public bool SerializeStyles { get; set; }

	public bool SerializeUnfilteredHierarchy { get; set; }

	public bool ShowTimeWithDates { get; set; }

	public bool ShowRollups { get; set; }

	public bool ShowGanttChart { get; set; }

	public int? ViewOutlineLevel { get; set; }

	public List<KeyValuePair<string, object>> validHierarchyNode { get; set; }

	public bool excludeGroupingNodeFieldKey { get; set; }

	public long utcOffsetTicks { get; set; }

	public JsGridSerializerArguments()
	{
		ShowTimeWithDates = true;
		ShowRollups = true;
	}
}
