using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridViewData : ICloneable
{
	private readonly GridFormatInfo defaultCellFormatInfo;

	private readonly GridFormatInfo defaultRowHeaderFormatInfo;

	private readonly GridFormatInfo defaultColumnHeaderFormatInfo;

	private GridCellSet cells = new GridCellSet();

	private GridHeaderItem rootRowHeader = new GridHeaderItem();

	private GridHeaderItem rootColumnHeader = new GridHeaderItem();

	private RepositoryLocation scorecardLocation = new RepositoryLocation();

	private Guid scorecardViewId;

	private Guid defaultRollupIndicatorId;

	private RepositoryLocation defaultRollupIndicatorLoc;

	private GridViewTransformReferenceCollection preQueryTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection postQueryTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection preRenderTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection perUserTransforms = new GridViewTransformReferenceCollection();

	private string emptyCell = string.Empty;

	private string invalidCell = string.Empty;

	private MemberCollection pageFilters;

	private string tiFormula = string.Empty;

	private string tiCurrentDateTime = string.Empty;

	private bool _rowParentsLinked;

	private bool _columnParentsLinked;

	private bool _formattingHasBeenResolved;

	[XmlIgnore]
	public DateTime LastAnnotationUpdatedOn { get; set; }

	[XmlIgnore]
	public GridFormatInfo DefaultCellFormatInfo => defaultCellFormatInfo;

	[XmlIgnore]
	public GridFormatInfo DefaultRowHeaderFormatInfo => defaultRowHeaderFormatInfo;

	[XmlIgnore]
	public GridFormatInfo DefaultColumnHeaderFormatInfo => defaultColumnHeaderFormatInfo;

	[XmlElement]
	public GridCellSet Cells
	{
		get
		{
			if (!_formattingHasBeenResolved)
			{
				ResolveFormattingInfo();
			}
			return cells;
		}
		set
		{
			cells = value;
			_formattingHasBeenResolved = false;
		}
	}

	[XmlElement]
	public GridHeaderItem RootRowHeader
	{
		get
		{
			if (!_rowParentsLinked)
			{
				rootRowHeader.LinkTreeFromRoot();
				_rowParentsLinked = true;
			}
			if (!_formattingHasBeenResolved)
			{
				ResolveFormattingInfo();
			}
			return rootRowHeader;
		}
		set
		{
			rootRowHeader = value;
			_rowParentsLinked = false;
			_formattingHasBeenResolved = false;
		}
	}

	[XmlElement]
	public GridHeaderItem RootColumnHeader
	{
		get
		{
			if (!_columnParentsLinked)
			{
				rootColumnHeader.LinkTreeFromRoot();
				_columnParentsLinked = true;
			}
			if (!_formattingHasBeenResolved)
			{
				ResolveFormattingInfo();
			}
			return rootColumnHeader;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			rootColumnHeader = value;
			rootColumnHeader.IsColumnHeader = true;
			_columnParentsLinked = false;
			_formattingHasBeenResolved = false;
		}
	}

	[XmlElement]
	public RepositoryLocation ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			scorecardLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlAttribute]
	public Guid ScorecardViewId
	{
		get
		{
			return scorecardViewId;
		}
		set
		{
			scorecardViewId = value;
		}
	}

	[XmlAttribute]
	public bool Cached { get; set; }

	[XmlAttribute]
	public DateTime CacheExpiration { get; set; }

	[XmlAttribute]
	public Guid DefaultRollupIndicatorId
	{
		get
		{
			return defaultRollupIndicatorId;
		}
		set
		{
			defaultRollupIndicatorId = value;
		}
	}

	[XmlElement]
	public RepositoryLocation DefaultRollupIndicatorLocation
	{
		get
		{
			return defaultRollupIndicatorLoc;
		}
		set
		{
			defaultRollupIndicatorLoc = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	[XmlArray]
	public GridViewTransformReferenceCollection PreQueryTransforms
	{
		get
		{
			return preQueryTransforms;
		}
		set
		{
			preQueryTransforms = value;
		}
	}

	[XmlArray]
	public GridViewTransformReferenceCollection PostQueryTransforms
	{
		get
		{
			return postQueryTransforms;
		}
		set
		{
			postQueryTransforms = value;
		}
	}

	[XmlArray]
	public GridViewTransformReferenceCollection PreRenderTransforms
	{
		get
		{
			return preRenderTransforms;
		}
		set
		{
			preRenderTransforms = value;
		}
	}

	[XmlArray]
	public GridViewTransformReferenceCollection PerUserTransforms
	{
		get
		{
			return perUserTransforms;
		}
		set
		{
			perUserTransforms = value;
		}
	}

	[XmlAttribute]
	public string EmptyCell
	{
		get
		{
			return emptyCell;
		}
		set
		{
			emptyCell = value;
		}
	}

	[XmlAttribute]
	public string InvalidCell
	{
		get
		{
			return invalidCell;
		}
		set
		{
			invalidCell = value;
		}
	}

	[XmlAttribute]
	public string TIFormula
	{
		get
		{
			return tiFormula;
		}
		set
		{
			tiFormula = value;
		}
	}

	[XmlAttribute]
	public string TICurrentDateTime
	{
		get
		{
			return tiCurrentDateTime;
		}
		set
		{
			tiCurrentDateTime = value;
		}
	}

	[XmlArray]
	public MemberCollection PageFilters
	{
		get
		{
			return pageFilters;
		}
		set
		{
			pageFilters = value;
		}
	}

	public GridViewData()
	{
		CacheExpiration = DateTime.MinValue;
		GridViewDefinition gridViewDefinition = new GridViewDefinition();
		defaultCellFormatInfo = gridViewDefinition.DefaultCellFormatInfo;
		defaultColumnHeaderFormatInfo = gridViewDefinition.DefaultColumnHeaderFormatInfo;
		defaultRollupIndicatorId = gridViewDefinition.DefaultRollupIndicatorId;
		defaultRollupIndicatorLoc = gridViewDefinition.DefaultRollupIndicatorLocation;
		defaultRowHeaderFormatInfo = gridViewDefinition.DefaultRowHeaderFormatInfo;
	}

	public GridViewData(GridViewData template)
		: this()
	{
		if (template != null)
		{
			cells = new GridCellSet(template.cells);
			rootRowHeader = new GridHeaderItem(template.rootRowHeader);
			rootColumnHeader = new GridHeaderItem(template.rootColumnHeader);
			ScorecardLocation = template.scorecardLocation;
			scorecardViewId = template.scorecardViewId;
			defaultRollupIndicatorId = template.defaultRollupIndicatorId;
			DefaultRollupIndicatorLocation = template.defaultRollupIndicatorLoc;
			CollectionUtils.DeepCopyList(template.preQueryTransforms, preQueryTransforms);
			CollectionUtils.DeepCopyList(template.postQueryTransforms, postQueryTransforms);
			CollectionUtils.DeepCopyList(template.preRenderTransforms, preRenderTransforms);
			CollectionUtils.DeepCopyList(template.perUserTransforms, perUserTransforms);
			emptyCell = template.emptyCell;
			invalidCell = template.invalidCell;
			Cached = template.Cached;
			CacheExpiration = template.CacheExpiration;
			LastAnnotationUpdatedOn = template.LastAnnotationUpdatedOn;
		}
	}

	public void ApplyPreRenderTransforms(IGlobalCache cache)
	{
		Microsoft.PerformancePoint.Scorecards.GridViewTransforms.GridViewTransforms.ExecuteTransforms(preRenderTransforms, this, cache);
	}

	public void ApplyPerUserTransforms(IGlobalCache cache)
	{
		Microsoft.PerformancePoint.Scorecards.GridViewTransforms.GridViewTransforms.ExecuteTransforms(perUserTransforms, this, cache);
	}

	public void ResolveFormattingInfo()
	{
		cells.DefaultCellFormatInfo = defaultCellFormatInfo;
		List<GridHeaderItem> allHeadersInTree = rootRowHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			item.ResolvedHeaderFormatInfo = GridFormatInfo.Resolve(item.HeaderFormatInfo, defaultRowHeaderFormatInfo, defaultCellFormatInfo);
		}
		List<GridHeaderItem> allHeadersInTree2 = rootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item2 in allHeadersInTree2)
		{
			if (defaultColumnHeaderFormatInfo != null)
			{
				if (item2.HeaderType == ScorecardNodeTypes.Member)
				{
					defaultColumnHeaderFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Left;
				}
				else
				{
					defaultColumnHeaderFormatInfo.HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Center;
				}
			}
			item2.ResolvedHeaderFormatInfo = GridFormatInfo.Resolve(item2.HeaderFormatInfo, defaultColumnHeaderFormatInfo, defaultCellFormatInfo);
		}
		_formattingHasBeenResolved = true;
	}

	public List<GridCell> GetColumnCells(GridHeaderItem colHeader)
	{
		List<GridCell> list = new List<GridCell>();
		List<GridHeaderItem> allHeadersInTree = rootRowHeader.GetAllHeadersInTree();
		for (int i = 0; i < allHeadersInTree.Count; i++)
		{
			list.Add(cells[allHeadersInTree[i], colHeader]);
		}
		return list;
	}

	public List<GridCell> GetRowCells(GridHeaderItem rowHeader)
	{
		List<GridCell> list = new List<GridCell>();
		List<GridHeaderItem> allLeafHeadersInTree = rootColumnHeader.GetAllLeafHeadersInTree();
		for (int i = 0; i < allLeafHeadersInTree.Count; i++)
		{
			list.Add(cells[rowHeader, allLeafHeadersInTree[i]]);
		}
		return list;
	}

	public void Transpose()
	{
		GridHeaderItem gridHeaderItem = RootRowHeader;
		RootRowHeader = RootColumnHeader;
		RootColumnHeader = gridHeaderItem;
	}

	public object Clone()
	{
		return new GridViewData(this);
	}
}
