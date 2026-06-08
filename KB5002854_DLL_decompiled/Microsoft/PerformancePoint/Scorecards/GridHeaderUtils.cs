using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.PerformancePoint.Scorecards;

public sealed class GridHeaderUtils
{
	private GridHeaderUtils()
	{
	}

	public static GridHeaderItem GridHeaderTreeFromMemberTree(MemberNodeCollection memberTree)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		foreach (MemberNode item2 in memberTree)
		{
			GridHeaderItem item = GridHeaderItemFromMemberNode_Recurse(item2);
			gridHeaderItem.Children.Add(item);
		}
		return gridHeaderItem;
	}

	private static GridHeaderItem GridHeaderItemFromMemberNode_Recurse(MemberNode memberNode)
	{
		GridHeaderItem gridHeaderItem = GridHeaderItemFromMemberNode(memberNode);
		foreach (MemberNode child in memberNode.Children)
		{
			gridHeaderItem.Children.Add(GridHeaderItemFromMemberNode_Recurse(child));
		}
		return gridHeaderItem;
	}

	public static GridHeaderItem GridHeaderItemFromMemberNode(MemberNode memberNode)
	{
		if (memberNode == null)
		{
			throw new ArgumentNullException("memberNode");
		}
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.DisplayText = memberNode.Member.DisplayName;
		gridHeaderItem.DimensionName = memberNode.Member.Dimension;
		gridHeaderItem.DimensionValue = memberNode.Member.UniqueName;
		gridHeaderItem.Tag = memberNode.Tag;
		gridHeaderItem.HeaderType = memberNode.NodeType;
		if (memberNode.Member.LevelDepth == 0)
		{
			gridHeaderItem.IsDrillUpDisabled = true;
		}
		if (memberNode.Member.ChildCount == 0)
		{
			gridHeaderItem.IsDrillDownDisabled = true;
		}
		if (memberNode.NodeType == ScorecardNodeTypes.Member)
		{
			gridHeaderItem.DimensionMember = (Member)memberNode.Member.Clone();
		}
		else if (memberNode.NodeType == ScorecardNodeTypes.KpiTarget)
		{
			TargetColumnProperty targetColumnProperty = (TargetColumnProperty)memberNode.Tag;
			gridHeaderItem.KpiTargetName = targetColumnProperty.PropertyDisplayName;
			gridHeaderItem.TargetSettings = TargetColumnPropertyToGridTargetSettings(targetColumnProperty);
		}
		return gridHeaderItem;
	}

	public static List<GridHeaderItem> FilterHeadersByType(List<GridHeaderItem> headers, ScorecardNodeTypes headerType)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		foreach (GridHeaderItem header in headers)
		{
			if ((header.HeaderType & headerType) > ScorecardNodeTypes.None)
			{
				list.Add(header);
			}
		}
		return list;
	}

	public static GridHeaderItem GetLeafMostHeaderOfType(List<GridHeaderItem> headers, ScorecardNodeTypes headerType)
	{
		List<GridHeaderItem> list = FilterHeadersByType(headers, headerType);
		if (list.Count > 0)
		{
			return list[list.Count - 1];
		}
		return null;
	}

	public static GridHeaderItem GetRootMostHeaderOfType(List<GridHeaderItem> headers, ScorecardNodeTypes headerType)
	{
		List<GridHeaderItem> list = FilterHeadersByType(headers, headerType);
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	public static GridHeaderItem GetLeafMostHeaderOfType(GridHeaderItem header, ScorecardNodeTypes type)
	{
		foreach (GridHeaderItem child in header.Children)
		{
			GridHeaderItem leafMostHeaderOfType = GetLeafMostHeaderOfType(child, type);
			if (leafMostHeaderOfType != null)
			{
				return leafMostHeaderOfType;
			}
		}
		if (header == null || header.HeaderType != type)
		{
			return null;
		}
		return header;
	}

	public static List<List<GridHeaderItem>> GetTabularHeaders(GridHeaderItem header)
	{
		List<List<GridHeaderItem>> list = new List<List<GridHeaderItem>>();
		List<GridHeaderItem> allLeafHeadersInTree = header.GetAllLeafHeadersInTree();
		list.Add(allLeafHeadersInTree);
		List<GridHeaderItem> list2 = allLeafHeadersInTree;
		for (int num = GetMaxLayerDepth(allLeafHeadersInTree) - 1; num > 0; num--)
		{
			List<GridHeaderItem> list3 = new List<GridHeaderItem>();
			list.Add(list3);
			foreach (GridHeaderItem item in list2)
			{
				if (item.Parent.Depth < num)
				{
					list3.Add(item);
				}
				else
				{
					list3.Add(item.Parent);
				}
			}
			list2 = list3;
		}
		list.Reverse();
		return list;
	}

	public static int GetMaxLayerDepth(List<GridHeaderItem> headers)
	{
		int num = 0;
		foreach (GridHeaderItem header in headers)
		{
			if (header.Depth > num)
			{
				num = header.Depth;
			}
		}
		return num;
	}

	internal static GridTargetSettings TargetColumnPropertyToGridTargetSettings(TargetColumnProperty targetColumnProperty)
	{
		if (targetColumnProperty == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		GridTargetSettings gridTargetSettings = new GridTargetSettings();
		if (targetColumnProperty.ShowRollUp)
		{
			gridTargetSettings.ScoreSettings.RollupType = RollupTypes.AverageWeighted;
		}
		else
		{
			gridTargetSettings.ScoreSettings.RollupType = RollupTypes.None;
		}
		gridTargetSettings.IndicatorSettings.ShowImage = targetColumnProperty.ShowImage;
		gridTargetSettings.IndicatorSettings.ShowText = targetColumnProperty.ShowText;
		gridTargetSettings.IndicatorSettings.ShowBackColor = targetColumnProperty.ShowBackColor;
		gridTargetSettings.IndicatorSettings.ShowForeColor = targetColumnProperty.ShowForeColor;
		gridTargetSettings.ScoreSettings.ShowValue = targetColumnProperty.ShowScore;
		gridTargetSettings.ShowValue = targetColumnProperty.ShowValue;
		gridTargetSettings.ShowActualAsTarget = targetColumnProperty.ShowActualAsTarget;
		gridTargetSettings.IgnoreScoreFilter = targetColumnProperty.IgnoreScoreFilter;
		return gridTargetSettings;
	}

	public static MemberCollection GridHeaderItemsToMemberCollection(List<GridHeaderItem> headers)
	{
		MemberCollection memberCollection = new MemberCollection();
		foreach (GridHeaderItem header in headers)
		{
			if (header.HeaderType == ScorecardNodeTypes.Member && !string.IsNullOrEmpty(header.DisplayText))
			{
				memberCollection.Add(header.DimensionMember);
			}
		}
		return memberCollection;
	}

	public static bool IsAnyAscendantHidden(GridHeaderItem header)
	{
		if (header == null || header.Parent == null)
		{
			return false;
		}
		if (header.Parent.IsPathHidden)
		{
			return true;
		}
		return IsAnyAscendantHidden(header.Parent);
	}

	public static bool IsHiddenByAncestorCollapseState(GridHeaderItem header, bool isDynamicExpEnabled)
	{
		if (header == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		if (header.Parent == null)
		{
			return false;
		}
		if ((header.Parent.IsDynamicCellExpansionEnabled && isDynamicExpEnabled) || header.IsColumnHeader)
		{
			if (header.GroupId != header.Parent.GroupId && header.Parent.GroupId > 0 && !header.Parent.IsCollapsed && !header.Parent.IsConsideredLeafHeader())
			{
				return true;
			}
			if (header.Parent.IsCollapsed && header.GroupId == header.Parent.GroupId)
			{
				return true;
			}
		}
		else
		{
			if (header.Parent.IsCollapsed)
			{
				return true;
			}
			if (header.GroupId != header.Parent.GroupId && header.Parent.GroupId > 0)
			{
				foreach (GridHeaderItem child in header.Parent.Children)
				{
					if (child.IsDynamicallyExpandedHeader)
					{
						return true;
					}
				}
			}
		}
		return IsHiddenByAncestorCollapseState(header.Parent, isDynamicExpEnabled);
	}

	public static void AssignAllNewGuids(GridHeaderItem header)
	{
		if (header == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		header.Guid = Guid.NewGuid();
		for (int i = 0; i < header.Children.Count; i++)
		{
			AssignAllNewGuids(header.Children[i]);
		}
	}

	public static int NumOfHiddenSiblings(GridHeaderItem header)
	{
		int num = 0;
		if (header.Parent != null && header.Parent.Children != null)
		{
			foreach (GridHeaderItem child in header.Parent.Children)
			{
				if (child.IsPathHidden)
				{
					num++;
				}
			}
		}
		return num;
	}

	public static bool AllLeafChildrenHidden(GridHeaderItem header)
	{
		List<GridHeaderItem> allLeafHeadersInTree = header.GetAllLeafHeadersInTree();
		int num = 0;
		for (int i = 0; i < allLeafHeadersInTree.Count; i++)
		{
			GridHeaderItem gridHeaderItem = allLeafHeadersInTree[i];
			if (gridHeaderItem.IsPathHidden)
			{
				num++;
			}
		}
		return num == allLeafHeadersInTree.Count;
	}

	public static int AdjustColumnSpan(GridHeaderItem header)
	{
		int num = 1;
		int num2 = 0;
		int num3 = 0;
		if (header.Parent != null && header.Parent.Children != null)
		{
			num2 = header.Parent.Children.Count;
		}
		num3 = NumOfHiddenSiblings(header);
		int num4 = num2 - num3;
		if (num4 > 0)
		{
			num = num2 / num4;
		}
		if (num > 0)
		{
			return num;
		}
		return 1;
	}

	public static List<List<GridHeaderItem>> GetSpanAdjustedTabularHeaders(GridHeaderItem header)
	{
		List<List<GridHeaderItem>> list = new List<List<GridHeaderItem>>();
		List<GridHeaderItem> allLeafHeadersInTree = header.GetAllLeafHeadersInTree();
		for (int i = 0; i < allLeafHeadersInTree.Count; i++)
		{
			GridHeaderItem gridHeaderItem = allLeafHeadersInTree[i];
			gridHeaderItem.Tag = new RowColumnSpan();
		}
		list.Add(allLeafHeadersInTree);
		List<GridHeaderItem> list2 = allLeafHeadersInTree;
		for (int num = GetMaxLayerDepth(allLeafHeadersInTree) - 1; num > 0; num--)
		{
			List<GridHeaderItem> list3 = new List<GridHeaderItem>();
			list.Add(list3);
			foreach (GridHeaderItem item in list2)
			{
				if (item.Parent.Depth < num)
				{
					list3.Add(item);
					RowColumnSpan rowColumnSpan = (RowColumnSpan)item.Tag;
					if (rowColumnSpan != null)
					{
						rowColumnSpan.IncrementRowSpan();
						item.Tag = rowColumnSpan;
					}
				}
				else
				{
					RowColumnSpan tag = new RowColumnSpan();
					item.Parent.Tag = tag;
					list3.Add(item.Parent);
				}
			}
			list2 = list3;
		}
		AdjustColSpansInLayers(list);
		list.Reverse();
		return list;
	}

	private static void AdjustColSpansInLayers(List<List<GridHeaderItem>> layers)
	{
		for (int i = 0; i < layers.Count; i++)
		{
			List<GridHeaderItem> list = layers[i];
			int num = 0;
			int num2 = 0;
			while (num2 < list.Count - 1)
			{
				if (list[num2] == list[num2 + 1])
				{
					GridHeaderItem gridHeaderItem = list[num2];
					if (gridHeaderItem.Tag != null)
					{
						RowColumnSpan rowColumnSpan = (RowColumnSpan)gridHeaderItem.Tag;
						if (rowColumnSpan != null)
						{
							rowColumnSpan.IncrementColSpan();
							gridHeaderItem.Tag = rowColumnSpan;
						}
					}
					num2++;
				}
				else
				{
					list[num++] = list[num2++];
				}
			}
			list[num] = list[num2];
			if (num != num2)
			{
				list.RemoveRange(num + 1, list.Count - 1 - num);
			}
		}
	}

	public static void SetIsColumnHeaderProperty(GridHeaderItem header, bool isColumnHdr)
	{
		header.IsColumnHeader = isColumnHdr;
		if (header.IsLeaf)
		{
			return;
		}
		foreach (GridHeaderItem child in header.Children)
		{
			SetIsColumnHeaderProperty(child, isColumnHdr);
		}
	}

	public static void AddCopyOfParentAsFirstChild(GridHeaderItem header)
	{
		if (header.IsLeaf)
		{
			return;
		}
		foreach (GridHeaderItem child in header.Children)
		{
			AddCopyOfParentAsFirstChild(child);
		}
		GridHeaderItem gridHeaderItem = new GridHeaderItem(header);
		gridHeaderItem.Children.Clear();
		gridHeaderItem.Guid = Guid.NewGuid();
		gridHeaderItem.DefinitionGuid = gridHeaderItem.Guid;
		gridHeaderItem.DisplayText = string.Empty;
		header.Children.Insert(0, gridHeaderItem);
	}

	public static void AssignGroupIdToHeader(GridHeaderItem header, int groupId, bool isDynamicExpansionEnabled)
	{
		header.GroupId = groupId;
		if (!header.IsLeaf)
		{
			foreach (GridHeaderItem child in header.Children)
			{
				AssignGroupIdToHeader(child, groupId, isDynamicExpansionEnabled);
			}
			return;
		}
		if (isDynamicExpansionEnabled)
		{
			header.IsCollapsed = true;
		}
	}

	public static bool IsHeaderAlreadyAdded(List<GridHeaderItem> headers, GridHeaderItem headerToCheck, ref GridHeaderItem addedHeader)
	{
		IEnumerable<GridHeaderItem> enumerable = headers.Where((GridHeaderItem header) => header.NamedSetType == headerToCheck.NamedSetType && header.GroupId == headerToCheck.GroupId && string.Compare(header.DimensionValue, headerToCheck.DimensionValue, StringComparison.CurrentCulture) == 0 && string.Compare(header.NamedSetExpression, headerToCheck.NamedSetExpression, StringComparison.CurrentCulture) == 0 && string.Compare(header.CustomSetFormula, headerToCheck.CustomSetFormula, StringComparison.CurrentCulture) == 0);
		using (IEnumerator<GridHeaderItem> enumerator = enumerable.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				GridHeaderItem current = enumerator.Current;
				addedHeader = new GridHeaderItem(current);
				return true;
			}
		}
		return false;
	}

	public static bool AreHeaderTypesHomogeneous(ScorecardNodeTypes type1, ScorecardNodeTypes type2)
	{
		switch (type1)
		{
		case ScorecardNodeTypes.Kpi:
			return type2 == ScorecardNodeTypes.Kpi;
		case ScorecardNodeTypes.KpiActual:
		case ScorecardNodeTypes.KpiTarget:
		case ScorecardNodeTypes.ScorecardDetails:
			if (type2 != ScorecardNodeTypes.KpiActual && type2 != ScorecardNodeTypes.KpiTarget)
			{
				return type2 == ScorecardNodeTypes.ScorecardDetails;
			}
			return true;
		case ScorecardNodeTypes.Member:
		case ScorecardNodeTypes.NamedSet:
		case ScorecardNodeTypes.Aggregate:
			if (type2 != ScorecardNodeTypes.Member && type2 != ScorecardNodeTypes.NamedSet)
			{
				return type2 == ScorecardNodeTypes.Aggregate;
			}
			return true;
		default:
			throw new ArgumentException(ClientResources.GetString("Invalid_ScorecardNodeType"), "type1");
		}
	}

	public static void CopyHeaderPropertiesForTransformedHeaders(List<GridHeaderItem> expandedHeaders, GridHeaderItem selectedHeader, bool isExpandTransform)
	{
		foreach (GridHeaderItem expandedHeader in expandedHeaders)
		{
			expandedHeader.GroupId = selectedHeader.GroupId;
			expandedHeader.IsCollapsed = true;
			expandedHeader.IsDrillEnabled = selectedHeader.IsDrillEnabled;
			expandedHeader.IsDynamicCellExpansionEnabled = selectedHeader.IsDynamicCellExpansionEnabled;
			expandedHeader.IsColumnHeader = selectedHeader.IsColumnHeader;
			if (isExpandTransform)
			{
				expandedHeader.IsDynamicallyExpandedHeader = true;
			}
			if (selectedHeader.HeaderFormatInfo != null)
			{
				expandedHeader.HeaderFormatInfo = new GridFormatInfo(selectedHeader.HeaderFormatInfo);
			}
			if (selectedHeader.CellFormatInfo != null)
			{
				expandedHeader.CellFormatInfo = new GridFormatInfo(selectedHeader.CellFormatInfo);
			}
		}
	}

	public static string GetPathHash(GridHeaderItem colHeader, GridHeaderItem rowHeader)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		if (rowHeader != null)
		{
			list.AddRange(rowHeader.GetPath());
		}
		if (colHeader != null)
		{
			list.AddRange(colHeader.GetPath());
		}
		return Helper.HashString(GridHeaderItem.PathToString(list));
	}

	public static string GetPathHash(GridHeaderItem header)
	{
		return GetPathHash(header, null);
	}

	public static IEnumerable<GridHeaderItem> GetAllHeadersWithSameGroupId(GridHeaderItem header, int groupId)
	{
		if (header == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		return from hdr in header.GetAllHeadersInTree()
			where hdr.GroupId == groupId
			select hdr;
	}

	public static void SetIsPathHiddenProperty(List<GridHeaderItem> headers, bool isPathidden)
	{
		if (headers == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		foreach (GridHeaderItem header in headers)
		{
			header.IsPathHidden = isPathidden;
		}
	}
}
