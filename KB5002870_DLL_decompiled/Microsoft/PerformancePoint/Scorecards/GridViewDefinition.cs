using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridViewDefinition : ICloneable, IDiffable, IValidate
{
	private static readonly GridColor DefaultCellBackColor = new GridColor(Color.White);

	private static readonly GridColor DefaultCellForeColor = new GridColor(ColorTranslator.FromHtml("#3B3B3B"));

	private static readonly GridColor DefaultColumnHeaderBackColor = new GridColor(Color.FromArgb(0, 235, 243, 255));

	private static readonly GridColor DefaultRowHeaderBackColor = new GridColor(Color.FromArgb(0, 252, 252, 252));

	private readonly GridFormatInfo defaultCellFormatInfo;

	private readonly GridFormatInfo defaultRowHeaderFormatInfo;

	private readonly GridFormatInfo defaultColumnHeaderFormatInfo;

	private GridHeaderItem rootRowHeader = new GridHeaderItem();

	private GridHeaderItem rootColumnHeader = new GridHeaderItem();

	private Guid defaultRollupIndicatorId = Guid.Empty;

	private RepositoryLocation defaultRollupIndicatorLoc = new RepositoryLocation();

	private GridViewTransformReferenceCollection preQueryTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection postQueryTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection preRenderTransforms = new GridViewTransformReferenceCollection();

	private GridViewTransformReferenceCollection perUserTransforms = new GridViewTransformReferenceCollection();

	private string emptyCell = ClientResources.GetString("GridViewDefinition_EmptyCell_Default");

	private string invalidCell = ClientResources.GetString("GridViewDefinition_InvalidCell_Default");

	private bool showGridLines = true;

	private bool showHiddenHeaders;

	private bool showMetricHeaders = true;

	private bool showPlusMinus = true;

	private GridColor cellBorderColor;

	private GridFormatInfo cornerCellFormatInfo;

	private readonly GridColor _defaultCellBorderColor = new GridColor(Color.FromArgb(208, 216, 229));

	[XmlElement]
	public virtual GridFormatInfo CornerCellFormatInfo
	{
		get
		{
			return cornerCellFormatInfo;
		}
		set
		{
			cornerCellFormatInfo = value;
		}
	}

	[XmlIgnore]
	public GridFormatInfo DefaultCellFormatInfo => defaultCellFormatInfo;

	[XmlIgnore]
	public GridFormatInfo DefaultRowHeaderFormatInfo => defaultRowHeaderFormatInfo;

	[XmlIgnore]
	public GridFormatInfo DefaultColumnHeaderFormatInfo => defaultColumnHeaderFormatInfo;

	[XmlElement]
	public GridHeaderItem RootRowHeader
	{
		get
		{
			return rootRowHeader;
		}
		set
		{
			rootRowHeader = value;
		}
	}

	[XmlElement]
	public GridHeaderItem RootColumnHeader
	{
		get
		{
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
		}
	}

	[XmlElement]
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

	[XmlElement]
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

	[XmlElement]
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

	[XmlElement]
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

	[XmlElement]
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
	public bool ShowGridLines
	{
		get
		{
			return showGridLines;
		}
		set
		{
			showGridLines = value;
		}
	}

	[XmlAttribute]
	public bool ShowHiddenHeaders
	{
		get
		{
			return showHiddenHeaders;
		}
		set
		{
			showHiddenHeaders = value;
		}
	}

	[XmlAttribute]
	public bool ShowMetricHeaders
	{
		get
		{
			return showMetricHeaders;
		}
		set
		{
			showMetricHeaders = value;
		}
	}

	[XmlAttribute]
	public bool ShowPlusMinus
	{
		get
		{
			return showPlusMinus;
		}
		set
		{
			showPlusMinus = value;
		}
	}

	[XmlElement]
	public GridColor CellBorderColor
	{
		get
		{
			return cellBorderColor;
		}
		set
		{
			cellBorderColor = value;
		}
	}

	[XmlIgnore]
	public GridColor DefaultCellBorderColor => _defaultCellBorderColor;

	public GridViewDefinition()
	{
		cellBorderColor = _defaultCellBorderColor;
		defaultCellFormatInfo = new GridFormatInfo
		{
			BackColor = DefaultCellBackColor,
			ForeColor = DefaultCellForeColor,
			FontInfo = new GridFontInfo(),
			VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle,
			HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Left
		};
		defaultCellFormatInfo.FontInfo.Bold = Trinary.False;
		defaultCellFormatInfo.FontInfo.Italic = Trinary.False;
		defaultCellFormatInfo.FontInfo.Strikeout = Trinary.False;
		defaultCellFormatInfo.FontInfo.Underline = Trinary.False;
		defaultColumnHeaderFormatInfo = new GridFormatInfo
		{
			BackColor = DefaultColumnHeaderBackColor,
			VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle,
			HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Center
		};
		cornerCellFormatInfo = defaultColumnHeaderFormatInfo;
		defaultRowHeaderFormatInfo = new GridFormatInfo
		{
			BackColor = DefaultRowHeaderBackColor,
			VerticalAlignment = GridFormatInfo.VerticalAlignments.Middle,
			HorizontalAlignment = GridFormatInfo.HorizontalAlignments.Left
		};
	}

	public GridViewDefinition(GridViewDefinition template)
	{
		if (template != null)
		{
			if (template.cornerCellFormatInfo != null)
			{
				cornerCellFormatInfo = new GridFormatInfo(template.cornerCellFormatInfo);
			}
			rootRowHeader = new GridHeaderItem(template.rootRowHeader);
			rootColumnHeader = new GridHeaderItem(template.rootColumnHeader);
			defaultRollupIndicatorId = template.defaultRollupIndicatorId;
			DefaultRollupIndicatorLocation = template.defaultRollupIndicatorLoc;
			CollectionUtils.DeepCopyList(template.preQueryTransforms, preQueryTransforms);
			CollectionUtils.DeepCopyList(template.postQueryTransforms, postQueryTransforms);
			CollectionUtils.DeepCopyList(template.preRenderTransforms, preRenderTransforms);
			CollectionUtils.DeepCopyList(template.perUserTransforms, perUserTransforms);
			emptyCell = template.emptyCell;
			invalidCell = template.invalidCell;
			showGridLines = template.showGridLines;
			showMetricHeaders = template.showMetricHeaders;
			showPlusMinus = template.showPlusMinus;
			if (template.cellBorderColor != null)
			{
				cellBorderColor = new GridColor(template.cellBorderColor);
			}
		}
	}

	public bool HasKpisOnColumns()
	{
		List<GridHeaderItem> allHeadersInTree = RootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			if (item.HeaderType == ScorecardNodeTypes.Kpi)
			{
				return true;
			}
		}
		return false;
	}

	public void Transpose()
	{
		GridHeaderItem gridHeaderItem = RootRowHeader;
		RootRowHeader = RootColumnHeader;
		RootColumnHeader = gridHeaderItem;
	}

	public object Clone()
	{
		return new GridViewDefinition(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridViewDefinition gridViewDefinition))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridViewDefinition"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_CornerCellFormatInfo"), CornerCellFormatInfo, gridViewDefinition.CornerCellFormatInfo);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_DefaultRollupIndicatorId"), DefaultRollupIndicatorId, gridViewDefinition.DefaultRollupIndicatorId);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDef_DefaultRollupIndicatorLocation"), DefaultRollupIndicatorLocation, gridViewDefinition.DefaultRollupIndicatorLocation);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_PreQueryTransforms"), PreQueryTransforms, gridViewDefinition.PreQueryTransforms);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_PostQueryTransforms"), PostQueryTransforms, gridViewDefinition.PostQueryTransforms);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_PreRenderTransforms"), PreRenderTransforms, gridViewDefinition.PreRenderTransforms);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_PerUserTransforms"), PerUserTransforms, gridViewDefinition.PerUserTransforms);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_EmptyCell"), EmptyCell, gridViewDefinition.EmptyCell);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_InvalidCell"), InvalidCell, gridViewDefinition.InvalidCell);
		List<GridHeaderItem> allHeadersInTree = RootRowHeader.GetAllHeadersInTree();
		List<GridHeaderItem> allHeadersInTree2 = gridViewDefinition.RootRowHeader.GetAllHeadersInTree();
		diffCollection.AddRangeWithFormat(Helper.CheckGridHeaderItemCollectionDiff(allHeadersInTree, allHeadersInTree2), ClientResources.GetString("GridViewDefinition_RowHeader_Format"));
		List<GridHeaderItem> allHeadersInTree3 = RootColumnHeader.GetAllHeadersInTree();
		List<GridHeaderItem> allHeadersInTree4 = gridViewDefinition.RootColumnHeader.GetAllHeadersInTree();
		diffCollection.AddRangeWithFormat(Helper.CheckGridHeaderItemCollectionDiff(allHeadersInTree3, allHeadersInTree4), ClientResources.GetString("GridViewDefinition_ColumnHeader_Format"));
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_ShowGridLines"), ShowGridLines, gridViewDefinition.ShowGridLines);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_ShowHiddenHeaders"), ShowHiddenHeaders, gridViewDefinition.ShowHiddenHeaders);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_ShowMetricHeaders"), ShowMetricHeaders, gridViewDefinition.ShowMetricHeaders);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_ShowPlusMinus"), ShowPlusMinus, gridViewDefinition.ShowPlusMinus);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewDefinition_CellBorderColor"), CellBorderColor, gridViewDefinition.CellBorderColor);
		return diffCollection;
	}

	public void Validate()
	{
		if (defaultCellFormatInfo != null)
		{
			defaultCellFormatInfo.Validate();
		}
		if (defaultRowHeaderFormatInfo != null)
		{
			defaultRowHeaderFormatInfo.Validate();
		}
		if (defaultColumnHeaderFormatInfo != null)
		{
			defaultColumnHeaderFormatInfo.Validate();
		}
		if (defaultCellFormatInfo != null)
		{
			defaultCellFormatInfo.Validate();
		}
		if (cornerCellFormatInfo != null)
		{
			cornerCellFormatInfo.Validate();
		}
		Helper.ValidateTextFieldLength(GetType().ToString(), "EmptyCell", emptyCell, Constants.TextLength);
		Helper.ValidateTextFieldLength(GetType().ToString(), "InvalidCell", invalidCell, Constants.TextLength);
		List<GridHeaderItem> allHeadersInTree = rootRowHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item in allHeadersInTree)
		{
			item.Validate();
		}
		List<GridHeaderItem> allHeadersInTree2 = rootColumnHeader.GetAllHeadersInTree();
		foreach (GridHeaderItem item2 in allHeadersInTree2)
		{
			item2.Validate();
		}
	}
}
