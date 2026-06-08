using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridHeaderItem : ICloneable, IDiffable, IValidate
{
	public const string PropertyId_KpiGroupId = "KpiGroupId";

	private int id;

	private Guid guid = Guid.Empty;

	private Guid definitionGuid = Guid.Empty;

	private string displayText = "";

	private GridFormatInfo headerFormatInfo;

	private GridFormatInfo resolvedHeaderFormatInfo;

	private GridFormatInfo cellFormatInfo;

	private string dimensionName;

	private string dimensionValue;

	private List<GridHeaderItem> children = new List<GridHeaderItem>();

	private GridHeaderItem parent;

	private GridHeaderItem root;

	private ScorecardNodeTypes headerType;

	private int depth;

	private bool isHierarchyHeader;

	private bool isColumnHeader;

	private int groupId;

	private int descendantSpan;

	private int leafSpan;

	private object serializeTag;

	[NonSerialized]
	private object tag;

	private bool isCollapsed;

	private bool isCellHidden;

	private bool isPathHidden;

	private bool isHiddenBasedOnFilterStatus;

	private Member dimensionMember;

	private string namedSetExpression;

	private string customSetFormula;

	private ScorecardNamedSetType namedSetType;

	private bool isNamedSetInError;

	private bool isNamedSetEmpty;

	private bool isDynamicCellExpansionEnabled;

	private bool isDrillEnabled;

	private bool isDynamicallyExpandedHeader;

	private bool isDrillDownDisabled;

	private bool isDrillUpDisabled;

	private RepositoryLocation overrideIndicatorLocation = new RepositoryLocation();

	private Banding banding;

	private RepositoryLocation linkedKpiLocation = new RepositoryLocation();

	private bool useLinkedElementDisplayText = true;

	private BpmPropertyCollection bpmProperties = new BpmPropertyCollection();

	private string hyperlink;

	private bool showHyperlinkInNewWindow;

	private bool appendFilterInfoToHyperlink;

	private decimal weight = 1m;

	private GridTargetSettings targetSettings;

	private string kpiTargetName;

	private HeaderAggregationTypes aggregationType;

	private RepositoryLocation trendIndicatorLocation = new RepositoryLocation();

	private string pathHash;

	[XmlIgnore]
	public string PathHash
	{
		get
		{
			if (string.IsNullOrEmpty(pathHash))
			{
				pathHash = GridHeaderUtils.GetPathHash(this);
			}
			return pathHash;
		}
		set
		{
			pathHash = value;
		}
	}

	[XmlAttribute]
	public int Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[XmlAttribute]
	public Guid Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	[XmlAttribute]
	public Guid DefinitionGuid
	{
		get
		{
			return definitionGuid;
		}
		set
		{
			definitionGuid = value;
		}
	}

	[XmlAttribute]
	public string DisplayText
	{
		get
		{
			return displayText;
		}
		set
		{
			displayText = value;
		}
	}

	[XmlElement]
	public GridFormatInfo HeaderFormatInfo
	{
		get
		{
			return headerFormatInfo;
		}
		set
		{
			headerFormatInfo = value;
		}
	}

	[XmlIgnore]
	public GridFormatInfo ResolvedHeaderFormatInfo
	{
		get
		{
			return resolvedHeaderFormatInfo;
		}
		set
		{
			resolvedHeaderFormatInfo = value;
		}
	}

	[XmlElement]
	public GridFormatInfo CellFormatInfo
	{
		get
		{
			return cellFormatInfo;
		}
		set
		{
			cellFormatInfo = value;
		}
	}

	[XmlAttribute]
	public string DimensionName
	{
		get
		{
			return dimensionName;
		}
		set
		{
			dimensionName = value;
		}
	}

	[XmlAttribute]
	public string DimensionValue
	{
		get
		{
			return dimensionValue;
		}
		set
		{
			dimensionValue = value;
		}
	}

	[XmlArray]
	public List<GridHeaderItem> Children => children;

	[XmlIgnore]
	public GridHeaderItem Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	[XmlIgnore]
	public GridHeaderItem Root
	{
		get
		{
			return root;
		}
		set
		{
			root = value;
		}
	}

	[XmlIgnore]
	public bool IsLeaf => children.Count == 0;

	[XmlAttribute]
	public ScorecardNodeTypes HeaderType
	{
		get
		{
			return headerType;
		}
		set
		{
			headerType = value;
		}
	}

	[XmlAttribute]
	public int GroupId
	{
		get
		{
			return groupId;
		}
		set
		{
			groupId = value;
		}
	}

	[XmlAttribute]
	public int Depth
	{
		get
		{
			return depth;
		}
		set
		{
			depth = value;
		}
	}

	[XmlAttribute]
	public int DescendantSpan
	{
		get
		{
			return descendantSpan;
		}
		set
		{
			descendantSpan = value;
		}
	}

	[XmlAttribute]
	public int LeafSpan
	{
		get
		{
			return leafSpan;
		}
		set
		{
			leafSpan = value;
		}
	}

	[XmlElement]
	public object SerializeTag
	{
		get
		{
			return serializeTag;
		}
		set
		{
			serializeTag = value;
		}
	}

	[XmlIgnore]
	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	[XmlAttribute]
	public bool IsCollapsed
	{
		get
		{
			return isCollapsed;
		}
		set
		{
			isCollapsed = value;
		}
	}

	[XmlAttribute]
	public bool IsDynamicCellExpansionEnabled
	{
		get
		{
			return isDynamicCellExpansionEnabled;
		}
		set
		{
			isDynamicCellExpansionEnabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDrillEnabled
	{
		get
		{
			return isDrillEnabled;
		}
		set
		{
			isDrillEnabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDrillDownDisabled
	{
		get
		{
			return isDrillDownDisabled;
		}
		set
		{
			isDrillDownDisabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDrillUpDisabled
	{
		get
		{
			return isDrillUpDisabled;
		}
		set
		{
			isDrillUpDisabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDynamicallyExpandedHeader
	{
		get
		{
			return isDynamicallyExpandedHeader;
		}
		set
		{
			isDynamicallyExpandedHeader = value;
		}
	}

	[XmlAttribute]
	public bool IsCellHidden
	{
		get
		{
			return isCellHidden;
		}
		set
		{
			isCellHidden = value;
		}
	}

	[XmlAttribute]
	public bool IsPathHidden
	{
		get
		{
			return isPathHidden;
		}
		set
		{
			isPathHidden = value;
		}
	}

	[XmlAttribute]
	public bool IsHiddenBasedOnFilterStatus
	{
		get
		{
			return isHiddenBasedOnFilterStatus;
		}
		set
		{
			isHiddenBasedOnFilterStatus = value;
		}
	}

	[XmlElement]
	public Member DimensionMember
	{
		get
		{
			return dimensionMember;
		}
		set
		{
			dimensionMember = value;
		}
	}

	[XmlAttribute]
	public string NamedSetExpression
	{
		get
		{
			return namedSetExpression;
		}
		set
		{
			namedSetExpression = value;
		}
	}

	[XmlAttribute]
	public string CustomSetFormula
	{
		get
		{
			return customSetFormula;
		}
		set
		{
			customSetFormula = value;
		}
	}

	[XmlAttribute]
	public bool IsNamedSetInError
	{
		get
		{
			return isNamedSetInError;
		}
		set
		{
			isNamedSetInError = value;
		}
	}

	[XmlAttribute]
	public bool IsNamedSetEmpty
	{
		get
		{
			return isNamedSetEmpty;
		}
		set
		{
			isNamedSetEmpty = value;
		}
	}

	[XmlAttribute]
	public ScorecardNamedSetType NamedSetType
	{
		get
		{
			return namedSetType;
		}
		set
		{
			namedSetType = value;
		}
	}

	[XmlElement]
	public RepositoryLocation OverrideIndicatorLocation
	{
		get
		{
			return overrideIndicatorLocation;
		}
		set
		{
			overrideIndicatorLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlElement]
	public Banding Banding
	{
		get
		{
			return banding;
		}
		set
		{
			banding = value;
		}
	}

	[XmlElement]
	public RepositoryLocation LinkedKpiLocation
	{
		get
		{
			return linkedKpiLocation;
		}
		set
		{
			linkedKpiLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public bool UseLinkedElementDisplayText
	{
		get
		{
			return useLinkedElementDisplayText;
		}
		set
		{
			useLinkedElementDisplayText = value;
		}
	}

	[XmlArray]
	public virtual BpmPropertyCollection BpmProperties => bpmProperties;

	[XmlAttribute]
	public string Hyperlink
	{
		get
		{
			return hyperlink;
		}
		set
		{
			hyperlink = value;
		}
	}

	[XmlAttribute]
	public bool ShowHyperlinkInNewWindow
	{
		get
		{
			return showHyperlinkInNewWindow;
		}
		set
		{
			showHyperlinkInNewWindow = value;
		}
	}

	[XmlAttribute]
	public bool IsHierarchyHeader
	{
		get
		{
			return isHierarchyHeader;
		}
		set
		{
			if (value.GetType() == typeof(bool))
			{
				isHierarchyHeader = value;
			}
		}
	}

	[XmlAttribute]
	public bool IsColumnHeader
	{
		get
		{
			return isColumnHeader;
		}
		set
		{
			isColumnHeader = value;
		}
	}

	[XmlAttribute]
	public bool AppendFilterInfoToHyperlink
	{
		get
		{
			return appendFilterInfoToHyperlink;
		}
		set
		{
			appendFilterInfoToHyperlink = value;
		}
	}

	[XmlAttribute]
	public decimal Weight
	{
		get
		{
			return weight;
		}
		set
		{
			weight = value;
		}
	}

	[XmlElement]
	public GridTargetSettings TargetSettings
	{
		get
		{
			return targetSettings;
		}
		set
		{
			targetSettings = value;
		}
	}

	[XmlAttribute]
	public string KpiTargetName
	{
		get
		{
			return kpiTargetName;
		}
		set
		{
			kpiTargetName = value;
		}
	}

	[XmlAttribute]
	public HeaderAggregationTypes AggregationType
	{
		get
		{
			return aggregationType;
		}
		set
		{
			aggregationType = value;
		}
	}

	[XmlElement]
	public RepositoryLocation TrendIndicatorLocation
	{
		get
		{
			return trendIndicatorLocation;
		}
		set
		{
			trendIndicatorLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public GridHeaderItem()
	{
		guid = Guid.NewGuid();
		definitionGuid = guid;
	}

	public GridHeaderItem(string displayText, string dimensionName, string dimensionValue)
		: this()
	{
		this.displayText = displayText;
		DimensionName = dimensionName;
		DimensionValue = dimensionValue;
	}

	public GridHeaderItem(string displayText, string dimensionName, string dimensionValue, ScorecardNodeTypes headerType)
		: this()
	{
		this.displayText = displayText;
		DimensionName = dimensionName;
		DimensionValue = dimensionValue;
		this.headerType = headerType;
	}

	public GridHeaderItem(Member member)
		: this()
	{
		if (member == null)
		{
			throw new ArgumentNullException("member");
		}
		DisplayText = member.DisplayName;
		DimensionName = member.Dimension;
		DimensionValue = member.UniqueName;
		dimensionMember = (Member)member.Clone();
	}

	public void LinkTreeFromRoot()
	{
		int num = -1;
		LinkTree(null, ref num);
	}

	public void LinkAndIndexTreeFromRoot()
	{
		int num = 0;
		LinkTree(null, ref num);
	}

	private void LinkTree(GridHeaderItem parent, ref int id)
	{
		if (id != -1)
		{
			this.id = id++;
		}
		descendantSpan = 0;
		leafSpan = 0;
		pathHash = string.Empty;
		this.parent = parent;
		if (this.parent != null)
		{
			root = this.parent.root;
			depth = this.parent.depth + 1;
		}
		else
		{
			root = this;
			depth = 0;
		}
		if (children.Count == 0)
		{
			leafSpan = 1;
		}
		else
		{
			for (int i = 0; i < children.Count; i++)
			{
				children[i].LinkTree(this, ref id);
			}
		}
		if (this.parent != null)
		{
			this.parent.descendantSpan = Math.Max(parent.descendantSpan, descendantSpan + 1);
			this.parent.leafSpan += leafSpan;
		}
	}

	public List<GridHeaderItem> GetPath()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GridHeaderItem gridHeaderItem = this;
		while (gridHeaderItem.parent != null)
		{
			list.Add(gridHeaderItem);
			gridHeaderItem = gridHeaderItem.Parent;
		}
		list.Reverse();
		return list;
	}

	public List<GridHeaderItem> GetMeasurePath()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GridHeaderItem gridHeaderItem = this;
		do
		{
			if (gridHeaderItem.HeaderType == ScorecardNodeTypes.Member)
			{
				list.Add(gridHeaderItem);
			}
			gridHeaderItem = gridHeaderItem.Parent;
		}
		while (gridHeaderItem != null);
		list.Reverse();
		return list;
	}

	[Conditional("DEBUG")]
	private static void ValidateCellPath(List<GridHeaderItem> path)
	{
		SortedDictionary<string, string> sortedDictionary = new SortedDictionary<string, string>();
		for (int num = path.Count - 1; num >= 0; num--)
		{
			if (path[num] != null)
			{
				GridHeaderItem gridHeaderItem = path[num];
				if (gridHeaderItem.DimensionName != null && gridHeaderItem.DimensionValue != null && gridHeaderItem.DisplayText != null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(gridHeaderItem.DimensionValue);
					stringBuilder.Append(gridHeaderItem.GroupId);
					stringBuilder.Append(gridHeaderItem.DisplayText);
					if (!sortedDictionary.ContainsKey(stringBuilder.ToString()))
					{
						sortedDictionary.Add(stringBuilder.ToString(), string.Empty);
					}
				}
			}
		}
	}

	public static string PathToString(List<GridHeaderItem> path)
	{
		if (path == null)
		{
			throw new ArgumentNullException(ClientResources.GetString("Parameter_Null"));
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (GridHeaderItem item in path)
		{
			if (item != null && !string.IsNullOrEmpty(item.DimensionValue))
			{
				stringBuilder.Append(item.DimensionValue);
			}
		}
		return stringBuilder.ToString();
	}

	public List<GridHeaderItem> GetRootsFromGroup(int group)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		Queue<GridHeaderItem> queue = new Queue<GridHeaderItem>();
		queue.Enqueue(this);
		while (queue.Count > 0)
		{
			GridHeaderItem gridHeaderItem = queue.Dequeue();
			if (gridHeaderItem.GroupId == group && gridHeaderItem.Parent != null && gridHeaderItem.Parent.GroupId != group)
			{
				list.Add(gridHeaderItem);
				continue;
			}
			foreach (GridHeaderItem child in gridHeaderItem.Children)
			{
				queue.Enqueue(child);
			}
		}
		return list;
	}

	public List<GridHeaderItem> GetFirstChildrenNotInGroup(int group)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		foreach (GridHeaderItem child in Children)
		{
			if (child.GroupId != group)
			{
				list.Add(child);
			}
		}
		return list;
	}

	public List<GridHeaderItem> GetAllHeadersInTree()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GetAllHeadersInTree_Recurse(list, this);
		return list;
	}

	private void GetAllHeadersInTree_Recurse(List<GridHeaderItem> headers, GridHeaderItem headerItem)
	{
		headers.Add(headerItem);
		foreach (GridHeaderItem child in headerItem.Children)
		{
			GetAllHeadersInTree_Recurse(headers, child);
		}
	}

	public List<GridHeaderItem> GetAllHeadersInTreeBreadthFirst()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		Queue<GridHeaderItem> queue = new Queue<GridHeaderItem>();
		queue.Enqueue(this);
		while (queue.Count > 0)
		{
			GridHeaderItem gridHeaderItem = queue.Dequeue();
			list.Add(gridHeaderItem);
			for (int i = 0; i < gridHeaderItem.Children.Count; i++)
			{
				queue.Enqueue(gridHeaderItem.Children[i]);
			}
		}
		return list;
	}

	public List<GridHeaderItem> GetAllLeafHeadersInTree()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GetAllLeafHeadersInTree_Recurse(list, this, excludeHidden: false);
		return list;
	}

	public List<GridHeaderItem> GetAllLeafHeadersInTree(bool excludeHidden)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GetAllLeafHeadersInTree_Recurse(list, this, excludeHidden);
		return list;
	}

	private void GetAllLeafHeadersInTree_Recurse(List<GridHeaderItem> headers, GridHeaderItem headerItem, bool excludeHidden)
	{
		if (excludeHidden && isPathHidden)
		{
			return;
		}
		if (headerItem.Children.Count == 0)
		{
			headers.Add(headerItem);
			return;
		}
		foreach (GridHeaderItem child in headerItem.Children)
		{
			GetAllLeafHeadersInTree_Recurse(headers, child, excludeHidden);
		}
	}

	public List<GridHeaderItem> GetAllNonLeafHeadersInTree()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		GetAllNonLeafHeadersInTree_Recurse(list, this);
		return list;
	}

	private void GetAllNonLeafHeadersInTree_Recurse(List<GridHeaderItem> headers, GridHeaderItem headerItem)
	{
		if (headerItem.Children.Count == 0)
		{
			return;
		}
		headers.Add(headerItem);
		foreach (GridHeaderItem child in headerItem.Children)
		{
			GetAllNonLeafHeadersInTree_Recurse(headers, child);
		}
	}

	public List<GridHeaderItem> GetAllAncestors()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		for (GridHeaderItem gridHeaderItem = Parent; gridHeaderItem != null; gridHeaderItem = gridHeaderItem.Parent)
		{
			list.Add(gridHeaderItem);
		}
		return list;
	}

	public List<GridHeaderItem> GetAllSiblings()
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		list.AddRange(Parent.Children);
		list.Remove(this);
		return list;
	}

	public List<GridHeaderItem> GetAllHeadersWithSameGroupId()
	{
		int num = GroupId;
		List<GridHeaderItem> allHeadersInTree = root.GetAllHeadersInTree();
		for (int i = 0; i < allHeadersInTree.Count; i++)
		{
			if (allHeadersInTree[i].GroupId != num)
			{
				allHeadersInTree.Remove(allHeadersInTree[i]);
				i--;
			}
		}
		return allHeadersInTree;
	}

	public void GetSimilarHeadersInTree(List<GridHeaderItem> headers, GridHeaderItem newHeader)
	{
		if (newHeader == null)
		{
			return;
		}
		if (HeaderType == newHeader.HeaderType && GroupId == newHeader.GroupId && string.Compare(DisplayText, newHeader.DisplayText, StringComparison.Ordinal) == 0)
		{
			headers.Add(newHeader);
		}
		foreach (GridHeaderItem child in newHeader.Children)
		{
			GetSimilarHeadersInTree(headers, child);
		}
	}

	public void SetNodeExpansion(bool isExpanded)
	{
		isCollapsed = !isExpanded;
		foreach (GridHeaderItem child in children)
		{
			child.SetNodeExpansion(isExpanded);
		}
	}

	public bool IsConsideredLeafHeader()
	{
		foreach (GridHeaderItem child in Children)
		{
			if (child.GroupId == GroupId)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAnyAscendantANamedSet()
	{
		GridHeaderItem gridHeaderItem = this;
		while (gridHeaderItem != null && gridHeaderItem.HeaderType != ScorecardNodeTypes.NamedSet)
		{
			gridHeaderItem = gridHeaderItem.Parent;
		}
		return gridHeaderItem != null;
	}

	public BpmProperty GetOverriddenProperty(string propertyDisplayName, IGlobalCache cache)
	{
		int num = BpmProperties.IndexOfName(propertyDisplayName);
		BpmProperty bpmProperty = ((num == -1) ? null : BpmProperties[num]);
		if (bpmProperty != null)
		{
			return bpmProperty;
		}
		if (cache != null && headerType == ScorecardNodeTypes.Kpi)
		{
			Kpi kpi = cache.GetKpi(linkedKpiLocation);
			if (kpi != null)
			{
				BpmPropertyCollection properties = kpi.Properties;
				num = properties.IndexOfName(propertyDisplayName);
				return (num == -1) ? null : properties[num];
			}
		}
		return null;
	}

	public BpmPropertyCollection GetDocumentLinks(IGlobalCache cache)
	{
		BpmPropertyCollection bpmPropertyCollection = new BpmPropertyCollection();
		BpmPropertyCollection bpmPropertyCollection2 = null;
		if (cache != null && headerType == ScorecardNodeTypes.Kpi)
		{
			Kpi kpi = cache.GetKpi(linkedKpiLocation);
			if (kpi != null)
			{
				bpmPropertyCollection2 = kpi.Properties;
			}
		}
		if (bpmPropertyCollection2 != null)
		{
			foreach (BpmProperty item in bpmPropertyCollection2)
			{
				if (item is BpmPropertyHyperlink)
				{
					bpmPropertyCollection.Add((BpmProperty)item.Clone());
				}
			}
		}
		return bpmPropertyCollection;
	}

	public static GridHeaderItem CreateActualHeader(string actualName)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.KpiActual;
		gridHeaderItem.DisplayText = actualName;
		gridHeaderItem.DimensionName = "Scorecard_Measures__";
		gridHeaderItem.DimensionValue = actualName;
		gridHeaderItem.KpiTargetName = actualName;
		gridHeaderItem.TargetSettings = new GridTargetSettings();
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateTargetHeader(string targetName)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.KpiTarget;
		gridHeaderItem.DisplayText = targetName;
		gridHeaderItem.DimensionName = "Scorecard_Measures__";
		gridHeaderItem.DimensionValue = targetName;
		gridHeaderItem.KpiTargetName = targetName;
		gridHeaderItem.TargetSettings = new GridTargetSettings();
		gridHeaderItem.targetSettings.Position = DataValuePosition.Left;
		gridHeaderItem.targetSettings.VarianceSettings.Position = DataValuePosition.Right;
		gridHeaderItem.targetSettings.IndicatorSettings.Position = IndicatorPosition.Center;
		gridHeaderItem.targetSettings.IndicatorSettings.ShowImage = true;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateAggregateHeader(string aggregateName, HeaderAggregationTypes aggregateType)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.Aggregate;
		gridHeaderItem.DimensionName = "Scorecard_Aggregates__";
		gridHeaderItem.DimensionValue = aggregateType.ToString();
		gridHeaderItem.DisplayText = aggregateName;
		gridHeaderItem.AggregationType = aggregateType;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateKpiHeader(RepositoryLocation kpiLocation)
	{
		if (RepositoryLocation.IsNullOrEmpty(kpiLocation))
		{
			throw new ArgumentException(Helper.GetString("Parameter_Null", Helper.GetCurrentUICulture()), Helper.GetString("kpiLocation", Helper.GetCurrentUICulture()));
		}
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.Kpi;
		gridHeaderItem.DimensionName = "Scorecard__";
		gridHeaderItem.DimensionValue = kpiLocation.ToString();
		gridHeaderItem.LinkedKpiLocation = kpiLocation;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateDetailsHeader(string propertyName)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.ScorecardDetails;
		gridHeaderItem.DisplayText = propertyName;
		gridHeaderItem.DimensionName = "Scorecard_Details__";
		gridHeaderItem.DimensionValue = propertyName;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateLinksHeader(string displayText)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.DocumentLinks;
		gridHeaderItem.DisplayText = displayText;
		gridHeaderItem.DimensionName = "Scorecard_DocumentLinks__";
		gridHeaderItem.DimensionValue = Guid.NewGuid().ToString();
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateMemberHeader(Member member)
	{
		if (member == null)
		{
			throw new ArgumentNullException("member");
		}
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.Member;
		gridHeaderItem.DisplayText = member.DisplayName;
		gridHeaderItem.DimensionName = member.Dimension;
		gridHeaderItem.DimensionValue = member.UniqueName;
		gridHeaderItem.DimensionMember = member;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateNamedSetHeader(string namedSet)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.NamedSet;
		gridHeaderItem.NamedSetExpression = namedSet;
		gridHeaderItem.NamedSetType = ScorecardNamedSetType.NamedSet;
		gridHeaderItem.IsDynamicCellExpansionEnabled = true;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateSetFormulaHeader(string customFormula)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.NamedSet;
		gridHeaderItem.NamedSetExpression = customFormula;
		gridHeaderItem.CustomSetFormula = customFormula;
		gridHeaderItem.NamedSetType = ScorecardNamedSetType.CustomFormula;
		return gridHeaderItem;
	}

	public static GridHeaderItem CreateTimeFormulaHeader(string formula)
	{
		GridHeaderItem gridHeaderItem = new GridHeaderItem();
		gridHeaderItem.HeaderType = ScorecardNodeTypes.NamedSet;
		gridHeaderItem.NamedSetType = ScorecardNamedSetType.TimeFormula;
		gridHeaderItem.namedSetExpression = string.Empty;
		gridHeaderItem.CustomSetFormula = formula;
		return gridHeaderItem;
	}

	public GridHeaderItem(GridHeaderItem template)
	{
		if (template != null)
		{
			id = template.id;
			guid = template.guid;
			definitionGuid = template.definitionGuid;
			displayText = template.displayText;
			if (template.headerFormatInfo != null)
			{
				headerFormatInfo = new GridFormatInfo(template.headerFormatInfo);
			}
			if (template.cellFormatInfo != null)
			{
				cellFormatInfo = new GridFormatInfo(template.cellFormatInfo);
			}
			dimensionName = template.dimensionName;
			dimensionValue = template.dimensionValue;
			CollectionUtils.DeepCopyList(template.children, children);
			parent = null;
			headerType = template.headerType;
			tag = template.tag;
			groupId = template.groupId;
			isHierarchyHeader = template.isHierarchyHeader;
			isColumnHeader = template.isColumnHeader;
			isCollapsed = template.isCollapsed;
			isDynamicCellExpansionEnabled = template.isDynamicCellExpansionEnabled;
			isDrillEnabled = template.isDrillEnabled;
			isDrillUpDisabled = template.isDrillUpDisabled;
			isDrillDownDisabled = template.isDrillDownDisabled;
			isDynamicallyExpandedHeader = template.isDynamicallyExpandedHeader;
			isPathHidden = template.isPathHidden;
			serializeTag = template.serializeTag;
			if (template.dimensionMember != null)
			{
				dimensionMember = (Member)template.dimensionMember.Clone();
			}
			NamedSetExpression = template.NamedSetExpression;
			CustomSetFormula = template.CustomSetFormula;
			NamedSetType = template.NamedSetType;
			IsNamedSetEmpty = template.IsNamedSetEmpty;
			IsNamedSetInError = template.IsNamedSetInError;
			OverrideIndicatorLocation = template.overrideIndicatorLocation;
			if (template.banding != null)
			{
				banding = (Banding)template.banding.Clone();
			}
			LinkedKpiLocation = template.LinkedKpiLocation;
			useLinkedElementDisplayText = template.useLinkedElementDisplayText;
			bpmProperties = (BpmPropertyCollection)template.bpmProperties.Clone();
			hyperlink = template.hyperlink;
			showHyperlinkInNewWindow = template.showHyperlinkInNewWindow;
			appendFilterInfoToHyperlink = template.appendFilterInfoToHyperlink;
			weight = template.weight;
			if (template.targetSettings != null)
			{
				targetSettings = new GridTargetSettings(template.targetSettings);
			}
			KpiTargetName = template.KpiTargetName;
			aggregationType = template.AggregationType;
			TrendIndicatorLocation = template.TrendIndicatorLocation;
		}
	}

	public object Clone()
	{
		return new GridHeaderItem(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridHeaderItem gridHeaderItem))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridHeaderItem"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_Id"), Id, gridHeaderItem.Id);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_Guid"), Guid, gridHeaderItem.Guid);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_DefinitionGuid"), DefinitionGuid, gridHeaderItem.DefinitionGuid);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_DisplayText"), DisplayText, gridHeaderItem.DisplayText);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_HeaderFormatInfo"), HeaderFormatInfo, gridHeaderItem.HeaderFormatInfo);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_CellFormatInfo"), CellFormatInfo, gridHeaderItem.CellFormatInfo);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_DimensionName"), DimensionName, gridHeaderItem.DimensionName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_DimensionValue"), DimensionValue, gridHeaderItem.DimensionValue);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_HeaderType"), HeaderType, gridHeaderItem.HeaderType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsCollapsed"), IsCollapsed, gridHeaderItem.IsCollapsed);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsHidden"), IsPathHidden, gridHeaderItem.IsPathHidden);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_DimensionMember"), DimensionMember, gridHeaderItem.DimensionMember);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_NamedSetExpression"), NamedSetExpression, gridHeaderItem.NamedSetExpression);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_CustomSetFormula"), CustomSetFormula, gridHeaderItem.CustomSetFormula);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsNamedSetEmpty"), IsNamedSetEmpty, gridHeaderItem.IsNamedSetEmpty);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsNamedSetInError"), IsNamedSetInError, gridHeaderItem.IsNamedSetInError);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_NamedSetType"), NamedSetType, gridHeaderItem.NamedSetType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_OverrideIndicatorLocation"), OverrideIndicatorLocation, gridHeaderItem.OverrideIndicatorLocation);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_Banding"), Banding, gridHeaderItem.Banding);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_LinkedKpiLocation"), LinkedKpiLocation, gridHeaderItem.LinkedKpiLocation);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_UseLinkedElementDisplayText"), UseLinkedElementDisplayText, gridHeaderItem.UseLinkedElementDisplayText);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_BpmProperties"), BpmProperties, gridHeaderItem.BpmProperties);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_Hyperlink"), Hyperlink, gridHeaderItem.Hyperlink);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_ShowHyperlinkInNewWindow"), ShowHyperlinkInNewWindow, gridHeaderItem.ShowHyperlinkInNewWindow);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_AppendFilterInfoToHyperlink"), AppendFilterInfoToHyperlink, gridHeaderItem.AppendFilterInfoToHyperlink);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_Weight"), Weight, gridHeaderItem.Weight);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_TargetSettings"), TargetSettings, gridHeaderItem.TargetSettings);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_KpiTargetName"), KpiTargetName, gridHeaderItem.KpiTargetName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_AggregationType"), AggregationType, gridHeaderItem.AggregationType);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_TrendIndicatorLocation"), TrendIndicatorLocation, gridHeaderItem.TrendIndicatorLocation);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsColumnHeader"), IsColumnHeader, gridHeaderItem.IsColumnHeader);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsDynamicCellExpansionEnabled"), IsDynamicCellExpansionEnabled, gridHeaderItem.IsDynamicCellExpansionEnabled);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsDrillEnabled"), IsDrillEnabled, gridHeaderItem.IsDrillEnabled);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsDynamicallyExpandedHeader"), IsDynamicallyExpandedHeader, gridHeaderItem.IsDynamicallyExpandedHeader);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsHierarchyHeader"), IsHierarchyHeader, gridHeaderItem.IsHierarchyHeader);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_GroupId"), GroupId, gridHeaderItem.GroupId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsDrillUpDisabled"), IsDrillUpDisabled, gridHeaderItem.IsDrillUpDisabled);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridHeaderItem_IsDrillDownDisabled"), IsDrillDownDisabled, gridHeaderItem.IsDrillDownDisabled);
		return diffCollection;
	}

	public void Validate()
	{
		if (headerFormatInfo != null)
		{
			headerFormatInfo.Validate();
		}
		if (resolvedHeaderFormatInfo != null)
		{
			resolvedHeaderFormatInfo.Validate();
		}
		if (cellFormatInfo != null)
		{
			cellFormatInfo.Validate();
		}
		Helper.ValidateTextFieldLength(GetType().ToString(), "DisplayText", displayText, Constants.TextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "DimensionName", dimensionName, Constants.TextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "DimensionValue", dimensionValue, Constants.TextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "NamedSetExpression", namedSetExpression, Constants.LongTextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "CustomSetFormula", customSetFormula, Constants.LongTextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "Hyperlink", hyperlink, Constants.LongTextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "KpiTargetName", kpiTargetName, Constants.TextLength);
		if (dimensionMember != null)
		{
			dimensionMember.Validate();
		}
		if (banding != null)
		{
			banding.Validate();
		}
		foreach (BpmProperty bpmProperty in BpmProperties)
		{
			bpmProperty.Validate();
		}
		if (targetSettings != null)
		{
			targetSettings.Validate();
		}
	}
}
