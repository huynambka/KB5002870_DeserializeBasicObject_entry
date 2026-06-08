using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using Microsoft.PerformancePoint.Scorecards.Indicators;

namespace Microsoft.PerformancePoint.Scorecards.ServerCommon.Export.Engine;

internal class GridFactory
{
	private class TraversalReport
	{
		private ColumnHeaderNode newColumnHeaderNode = new ColumnHeaderNode();

		private int underlyingDescendentWidth;

		public ColumnHeaderNode NewColumnHeaderNode
		{
			get
			{
				return newColumnHeaderNode;
			}
			set
			{
				newColumnHeaderNode = value;
			}
		}

		public int UnderlyingDescendentWidth
		{
			get
			{
				return underlyingDescendentWidth;
			}
			set
			{
				underlyingDescendentWidth = value;
			}
		}
	}

	public const int minimumRelatedInfoValueColumnSpan = 4;

	private int col;

	private bool gridRowHeadersPopulated;

	private Scorecard currentScorecard;

	private IExportModel model;

	private GridViewData currentGridViewData;

	private DataTable filterTable;

	private bool filterMode;

	private DictionaryWrapper<string, string> clientViewState;

	private List<string> collapsedColumns;

	private List<string> collapsedRows;

	private List<GridCellRendering> gridCells = new List<GridCellRendering>();

	private List<ColumnHeaderNode> gridColumnHeaderNodes = new List<ColumnHeaderNode>();

	private List<CellRange> gridHeaders = new List<CellRange>();

	private List<RowHeader> gridRowHeaders = new List<RowHeader>();

	private RelatedInfo gridRelatedInfo = new RelatedInfo();

	private List<string> tempFileCleanupLog = new List<string>();

	private int maxRows;

	private int startRowIndex;

	private int endRowIndex;

	private int rowHeaderStartRowIndex;

	private int pulpitHeight;

	private bool paddingAddedAboveRowHeaderColumn;

	private Hashtable indicatorImagesCollection = new Hashtable();

	private int space = 5;

	private string emptyCellText;

	private string errorCellText;

	private GridColor columnHeaderDefaultBackColor;

	private GridColor rowHeaderDefaultBackColor;

	internal string[] TempFileCleanupLog
	{
		get
		{
			if (tempFileCleanupLog == null)
			{
				return null;
			}
			return tempFileCleanupLog.ToArray();
		}
	}

	private int TopMargin
	{
		get
		{
			if (gridRelatedInfo != null && gridRelatedInfo.RelatedInfoText != null && gridRelatedInfo.RelatedInfoText.AllKeys != null && gridRelatedInfo.RelatedInfoText.AllKeys.GetLength(0) > 0)
			{
				return gridRelatedInfo.RelatedInfoText.AllKeys.GetLength(0) + 1;
			}
			return 0;
		}
	}

	private GridFactory()
	{
		gridRowHeadersPopulated = false;
		paddingAddedAboveRowHeaderColumn = false;
	}

	public static void CreateGridFromScorecard(ExportFormat exportFormat, IExportModel exportModel, RelatedInfo relatedInfo, ref PrimitiveGrid primitiveGrid, ref string[] tempFileCleanupLog, DataTable filterTable, bool filterMode, DictionaryWrapper<string, string> clientViewState)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			primitiveGrid = null;
			tempFileCleanupLog = null;
			ScorecardCollection scorecards = exportModel.GetScorecards();
			if (((Collection<Scorecard>)(object)scorecards).Count >= 1)
			{
				if (((Collection<Scorecard>)(object)scorecards).Count > 1)
				{
					throw new BpmException(ServerCommonResources.GetString("ErrorMultipleScorecardsInOneExportNotSupported"));
				}
				GridViewData val = (GridViewData)exportModel.GetGridViews()[((Element)((Collection<Scorecard>)(object)scorecards)[0].ConfiguredViews[0]).Guid];
				CreateGridFromScorecard(exportFormat, exportModel, relatedInfo, val, ref primitiveGrid, ref tempFileCleanupLog, filterTable, filterMode, clientViewState);
			}
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	public static void CreateGridFromScorecard(ExportFormat exportFormat, IExportModel exportModel, RelatedInfo relatedInfo, GridViewData currentGridViewData, ref PrimitiveGrid primitiveGrid, ref string[] tempFileCleanupLog, DataTable filterTable, bool filterMode, DictionaryWrapper<string, string> clientViewState)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			primitiveGrid = null;
			tempFileCleanupLog = null;
			GridFactory gridFactory = new GridFactory();
			gridFactory.model = exportModel;
			gridFactory.gridRelatedInfo = relatedInfo;
			ScorecardCollection scorecards = gridFactory.model.GetScorecards();
			if (((Collection<Scorecard>)(object)scorecards).Count >= 1)
			{
				if (((Collection<Scorecard>)(object)scorecards).Count > 1)
				{
					throw new BpmException(ServerCommonResources.GetString("ErrorMultipleScorecardsInOneExportNotSupported"));
				}
				gridFactory.currentScorecard = ((Collection<Scorecard>)(object)scorecards)[0];
				gridFactory.ProcessScorecard(exportFormat, currentGridViewData, filterTable, filterMode, clientViewState);
				primitiveGrid = new PrimitiveGrid(gridFactory.gridCells);
				primitiveGrid.ColumnHeaders = gridFactory.gridColumnHeaderNodes.ToArray();
				primitiveGrid.GridHeaders = gridFactory.gridHeaders.ToArray();
				primitiveGrid.RowHeaders = gridFactory.gridRowHeaders.ToArray();
				primitiveGrid.SheetName = ((Element)gridFactory.currentScorecard).Name.Text;
				primitiveGrid.TitleOfParts = ((Element)gridFactory.currentScorecard).Name.Text;
				Rectangle rectangle = NativeExport.DetermineExtents(new List<GridItemReference>(NativeExport.ExtractGridItems(primitiveGrid)));
				CellRange[] collection = NativeExport.ConvertRelatedInfoToCells(gridFactory.gridRelatedInfo, exportFormat, rectangle.Right);
				List<CellRange> list = new List<CellRange>();
				list.AddRange(primitiveGrid.GridHeaders);
				list.AddRange(collection);
				primitiveGrid.GridHeaders = list.ToArray();
				tempFileCleanupLog = gridFactory.TempFileCleanupLog;
			}
		}
		catch (Exception ex)
		{
			Logger.Error(ServerCommonResources.GetString("ExportErrorMessage"), ex, (ErrorCode)20400);
			throw;
		}
	}

	private RowHeader AddRowHeader(GridHeaderItem rowItem, int whichRow, int rowLevel)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		if (rowItem == null || rowItem.DisplayText == null || string.IsNullOrEmpty(rowItem.DisplayText.Trim()) || rowItem.IsPathHidden)
		{
			return null;
		}
		RowHeader rowHeader = new RowHeader();
		rowHeader.ApplicableKpi = GetKpi(rowItem);
		rowHeader.Row = whichRow;
		rowHeader.RowLevel = rowLevel;
		string text = (rowItem.IsLeaf ? "" : "-  ") + rowItem.DisplayText;
		text = text.PadLeft(text.Length + rowLevel * 3 + ((!rowItem.IsLeaf) ? (-3) : 0), ' ');
		rowHeader.Range = new CellRange();
		rowHeader.Range.IsMerged = false;
		rowHeader.Range.Coordinates = whichRow.ToString(CultureInfo.InvariantCulture) + ",1," + whichRow.ToString(CultureInfo.InvariantCulture) + ",1";
		rowHeader.Range.Text = text;
		rowHeader.Range.Format = rowItem.ResolvedHeaderFormatInfo;
		if (rowHeader.Range.Format == null)
		{
			rowHeader.Range.Format = new GridFormatInfo();
		}
		rowHeader.Range.Format.HorizontalAlignment = (HorizontalAlignments)1;
		rowHeader.Range.BorderLineStyle = "thin";
		rowHeader.Range.BorderWeight = null;
		rowHeader.Range.BorderColor = null;
		if (rowHeader.Range.Format.FontInfo == null)
		{
			rowHeader.Range.Format.FontInfo = new GridFontInfo();
		}
		return rowHeader;
	}

	private Kpi GetKpi(GridHeaderItem item)
	{
		if (item == null || model == null)
		{
			return null;
		}
		KpiCollection kpis = model.GetKpis();
		if (kpis == null)
		{
			return null;
		}
		foreach (Kpi item2 in (Collection<Kpi>)(object)kpis)
		{
			if (((Element)item2).Guid == item.LinkedKpiLocation.HashGuid)
			{
				return item2;
			}
		}
		return null;
	}

	private ImageRendering AddImageToCell(int absoluteRow, int absoluteColumn, object[] imageDetails, GridFormatInfo format)
	{
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		ImageRendering imageRendering = new ImageRendering();
		imageRendering.Column = absoluteColumn;
		imageRendering.Row = absoluteRow;
		if (imageDetails != null)
		{
			if (imageDetails.GetLength(0) > 0 && imageDetails[0] != null)
			{
				imageRendering.ImageFileName = imageDetails[0].ToString();
			}
			if (imageDetails.GetLength(0) > 1 && imageDetails[1] != null)
			{
				imageRendering.ImageWidth = (int)imageDetails[1];
			}
			if (imageDetails.GetLength(0) > 2 && imageDetails[2] != null)
			{
				imageRendering.ImageHeight = (int)imageDetails[2];
				imageRendering.PaddedRowHeight = (float)(int)imageDetails[2] + 5f;
			}
		}
		imageRendering.Range = new CellRange();
		imageRendering.Range.IsMerged = false;
		imageRendering.Range.Coordinates = absoluteRow.ToString(CultureInfo.InvariantCulture) + "," + absoluteColumn.ToString(CultureInfo.InvariantCulture) + "," + absoluteRow.ToString(CultureInfo.InvariantCulture) + "," + absoluteColumn.ToString(CultureInfo.InvariantCulture);
		imageRendering.Range.Format = format;
		if (imageRendering.Range.Format == null)
		{
			imageRendering.Range.Format = new GridFormatInfo();
		}
		imageRendering.Range.Format.HorizontalAlignment = (HorizontalAlignments)3;
		return imageRendering;
	}

	private TextRendering BuildEmptyTextRending(int absoluteColumn, int absoluteRow, CellRange cellRange)
	{
		TextRendering textRendering = new TextRendering();
		textRendering.Column = absoluteColumn;
		textRendering.Row = absoluteRow;
		textRendering.Range = cellRange;
		return textRendering;
	}

	private bool IsString(string text)
	{
		text = text.Replace(NumberFormatInfo.CurrentInfo.PercentSymbol, string.Empty);
		if (decimal.TryParse(text, NumberStyles.Currency, CultureInfo.CurrentCulture, out var _))
		{
			return false;
		}
		return true;
	}

	private GridDisplayElementRendering AddTextOrNumberToCell(int absoluteRow, int absoluteColumn, GridDisplayElement displayElement, GridFormatInfo format)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Invalid comparison between Unknown and I4
		CellRange cellRange = new CellRange();
		cellRange.IsMerged = false;
		cellRange.Coordinates = absoluteRow.ToString(CultureInfo.InvariantCulture) + "," + absoluteColumn.ToString(CultureInfo.InvariantCulture) + "," + absoluteRow.ToString(CultureInfo.InvariantCulture) + "," + absoluteColumn.ToString(CultureInfo.InvariantCulture);
		cellRange.Format = format;
		if (displayElement == null)
		{
			cellRange.Text = emptyCellText;
		}
		else
		{
			cellRange.Text = displayElement.Text;
		}
		if (cellRange.Format == null)
		{
			cellRange.Format = new GridFormatInfo();
		}
		cellRange.Format.HorizontalAlignment = (HorizontalAlignments)3;
		if (displayElement is GridDisplayElementNumber)
		{
			bool flag = string.Compare(displayElement.Text, emptyCellText, StringComparison.Ordinal) == 0 || (string.IsNullOrEmpty(displayElement.Text) && string.IsNullOrEmpty(emptyCellText));
			bool flag2 = !flag && 0 == string.Compare(displayElement.Text, errorCellText, StringComparison.Ordinal);
			bool flag3 = false;
			flag3 = IsString(displayElement.Text);
			if (flag || flag2 || flag3)
			{
				return BuildEmptyTextRending(absoluteColumn, absoluteRow, cellRange);
			}
			bool isGridDisplayElementVarianceOrScore = false;
			decimal numericValue;
			if (displayElement is GridDisplayElementVariance || displayElement is GridDisplayElementScore)
			{
				numericValue = ((GridDisplayElementNumber)displayElement).Value;
				isGridDisplayElementVarianceOrScore = true;
			}
			else
			{
				bool flag4 = false;
				if ((displayElement is GridDisplayElementActual || displayElement is GridDisplayElementTarget) && cellRange != null && !string.IsNullOrEmpty(cellRange.Text))
				{
					flag4 = (int)((GridDisplayElementNumber)displayElement).FormatType == 3;
				}
				numericValue = ((displayElement is GridDisplayElementNumber) ? ((GridDisplayElementNumber)displayElement).OverrideValue : 0m);
				if (flag4)
				{
					numericValue /= 100m;
				}
			}
			NumericRendering numericRendering = new NumericRendering();
			numericRendering.Column = absoluteColumn;
			numericRendering.Row = absoluteRow;
			numericRendering.Range = cellRange;
			numericRendering.NumericValue = numericValue;
			numericRendering.IsGridDisplayElementVarianceOrScore = isGridDisplayElementVarianceOrScore;
			return numericRendering;
		}
		TextRendering textRendering = BuildEmptyTextRending(absoluteColumn, absoluteRow, cellRange);
		if (displayElement != null && displayElement is GridDisplayElementHyperLink && !string.IsNullOrEmpty(((GridDisplayElementHyperLink)displayElement).LinkUrl))
		{
			if (textRendering.Range == null)
			{
				textRendering.Range = new CellRange();
			}
			if (textRendering.Range.Format == null)
			{
				textRendering.Range.Format = new GridFormatInfo();
			}
			if (textRendering.Range.Format.FontInfo == null)
			{
				textRendering.Range.Format.FontInfo = new GridFontInfo();
			}
			textRendering.Range.Hyperlink = ((GridDisplayElementHyperLink)displayElement).LinkUrl;
			textRendering.Range.Format.ForeColor = new GridColor(Color.Blue);
			textRendering.Range.Format.FontInfo.Underline = (Trinary)1;
			textRendering.Range.Format.HorizontalAlignment = (HorizontalAlignments)2;
		}
		return textRendering;
	}

	private CellRange CreateMergedCellRange(int whichRow, int whichCol, int numberOfRows, int numberOfColumns, GridHeaderItem colItem)
	{
		CellRange cellRange = new CellRange();
		cellRange.IsMerged = true;
		cellRange.Coordinates = whichRow.ToString(CultureInfo.InvariantCulture) + "," + whichCol.ToString(CultureInfo.InvariantCulture) + "," + (whichRow + numberOfRows - 1).ToString(CultureInfo.InvariantCulture) + "," + (whichCol + numberOfColumns - 1).ToString(CultureInfo.InvariantCulture);
		cellRange.BorderLineStyle = "thin";
		cellRange.BorderWeight = null;
		cellRange.BorderColor = null;
		return cellRange;
	}

	private void ProcessScorecard(ExportFormat exportFormat, GridViewData viewData, DataTable filterTable, bool filterMode, DictionaryWrapper<string, string> clientViewState)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		if (viewData.DefaultColumnHeaderFormatInfo != null && viewData.DefaultColumnHeaderFormatInfo.BackColor != null)
		{
			columnHeaderDefaultBackColor = viewData.DefaultColumnHeaderFormatInfo.BackColor;
		}
		if (columnHeaderDefaultBackColor == null)
		{
			columnHeaderDefaultBackColor = new GridColor(Color.FromArgb(220, 228, 252));
		}
		if (viewData.DefaultRowHeaderFormatInfo != null && viewData.DefaultRowHeaderFormatInfo.BackColor != null)
		{
			rowHeaderDefaultBackColor = viewData.DefaultRowHeaderFormatInfo.BackColor;
		}
		currentGridViewData = viewData;
		this.filterTable = filterTable;
		this.filterMode = filterMode;
		this.clientViewState = clientViewState;
		collapsedColumns = GetCollapsedColumns();
		collapsedRows = GetCollapsedRows();
		emptyCellText = ClientResources.GetString("GridViewDefinition_EmptyCell_Default");
		if (currentGridViewData != null && !string.IsNullOrEmpty(currentGridViewData.EmptyCell))
		{
			emptyCellText = currentGridViewData.EmptyCell;
		}
		errorCellText = ClientResources.GetString("GridViewDefinition_InvalidCell_Default");
		col = 2;
		gridRowHeadersPopulated = false;
		paddingAddedAboveRowHeaderColumn = false;
		maxRows = currentGridViewData.RootRowHeader.GetAllHeadersInTree().Count;
		int count = currentGridViewData.RootRowHeader.GetAllHeadersInTree().Count;
		startRowIndex = 0;
		endRowIndex = startRowIndex + maxRows;
		endRowIndex = ((endRowIndex <= count) ? endRowIndex : ((startRowIndex == 0) ? count : (startRowIndex + count % startRowIndex)));
		int num = 0;
		bool flag = false;
		if (currentScorecard != null && currentScorecard.ConfiguredViews != null && ((CollectionBase)(object)currentScorecard.ConfiguredViews).Count > 0 && currentScorecard.ConfiguredViews[0] != null && currentScorecard.ConfiguredViews[0].GridViewDefinition != null && !currentScorecard.ConfiguredViews[0].GridViewDefinition.ShowMetricHeaders && ContainsActualOrTargetColumnHeaders(currentGridViewData.RootColumnHeader))
		{
			num = -1;
			flag = true;
		}
		pulpitHeight = 0;
		List<GridHeaderItem> allLeafHeadersInTree = currentGridViewData.RootColumnHeader.GetAllLeafHeadersInTree(true);
		foreach (GridHeaderItem item in allLeafHeadersInTree)
		{
			if (pulpitHeight < item.Depth)
			{
				pulpitHeight = item.Depth;
			}
		}
		rowHeaderStartRowIndex = ExportConstants.XlStartRow + TopMargin + pulpitHeight - 1 + num;
		float colHeaderWidth = 0f;
		float colHeaderOffset = 0f;
		TraversalReport traversalReport = TraverseColumnTree(currentGridViewData.RootColumnHeader, ExportConstants.XlStartRow + TopMargin, ref colHeaderWidth, ref colHeaderOffset);
		if (flag)
		{
			RemoveActualAndTargetColumnHeaders(traversalReport.NewColumnHeaderNode);
		}
		_ = traversalReport.UnderlyingDescendentWidth;
		gridColumnHeaderNodes.Add(traversalReport.NewColumnHeaderNode);
		CellRange cellRange = new CellRange();
		int num2 = rowHeaderStartRowIndex;
		if (gridRowHeaders != null)
		{
			num2 += gridRowHeaders.Count;
		}
		cellRange.IsMerged = false;
		cellRange.Coordinates = (ExportConstants.XlStartRow + TopMargin).ToString(CultureInfo.InvariantCulture) + ",1," + num2.ToString(CultureInfo.InvariantCulture) + "," + (col - 1).ToString(CultureInfo.InvariantCulture);
		cellRange.BorderLineStyle = "thin";
		cellRange.BorderWeight = null;
		cellRange.BorderColor = null;
		gridHeaders.Add(cellRange);
		ApplyDefaultBackColor(gridColumnHeaderNodes);
	}

	private ColumnHeaderNode CreatePaddingAddedAboveRowHeaderColumn(int colHeaderRow)
	{
		int num = ExportConstants.XlStartRow + TopMargin;
		int num2 = num + pulpitHeight - 1;
		ColumnHeaderNode columnHeaderNode = new ColumnHeaderNode();
		columnHeaderNode.ColumnHeaderRow = colHeaderRow;
		columnHeaderNode.Range = new CellRange();
		columnHeaderNode.Range.IsMerged = false;
		columnHeaderNode.Range.Coordinates = num.ToString(CultureInfo.InvariantCulture) + ",1," + num2.ToString(CultureInfo.InvariantCulture) + ",1";
		columnHeaderNode.Range.BorderLineStyle = "thin";
		columnHeaderNode.Range.BorderWeight = null;
		columnHeaderNode.Range.BorderColor = null;
		columnHeaderNode.IsPaddingAboveRowHeaderColumn = true;
		return columnHeaderNode;
	}

	private TraversalReport TraverseColumnTree(GridHeaderItem colItem, int rowThreshold, ref float colHeaderWidth, ref float colHeaderOffset)
	{
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		string cellCoordinates = GetCellCoordinates(null, colItem);
		if (collapsedColumns.Contains(cellCoordinates) || GridHeaderUtils.IsHiddenByAncestorCollapseState(colItem, currentScorecard.ConfiguredViews[0].AllowDynamicColumnMemberExpansion))
		{
			return null;
		}
		ColumnHeaderNode columnHeaderNode = new ColumnHeaderNode();
		columnHeaderNode.ApplicableKpi = GetKpi(colItem);
		int whichCol = col;
		float colHeaderWidth2 = 100f;
		float colHeaderOffset2 = 0f;
		bool flag = string.IsNullOrEmpty(colItem.DisplayText) || colItem.DisplayText.Trim().Length == 0;
		if (colItem.IsLeaf && !gridRowHeadersPopulated)
		{
			AddGridRowHeaders(currentGridViewData.RootRowHeader);
		}
		int num = rowThreshold;
		columnHeaderNode.GridHeader = colItem;
		columnHeaderNode.ColumnHeaderRow = num;
		columnHeaderNode.Range = new CellRange();
		columnHeaderNode.Range.IsMerged = false;
		if (IsAnActualOrTargetHeader(columnHeaderNode) && !currentScorecard.ConfiguredViews[0].GridViewDefinition.ShowMetricHeaders)
		{
			columnHeaderNode.Range.Text = string.Empty;
		}
		else
		{
			columnHeaderNode.Range.Text = colItem.DisplayText;
		}
		columnHeaderNode.Range.Coordinates = num.ToString(CultureInfo.InvariantCulture) + "," + col.ToString(CultureInfo.InvariantCulture) + "," + num.ToString(CultureInfo.InvariantCulture) + "," + col.ToString(CultureInfo.InvariantCulture);
		columnHeaderNode.Range.Format = colItem.ResolvedHeaderFormatInfo;
		if (columnHeaderNode.Range.Format == null)
		{
			columnHeaderNode.Range.Format = new GridFormatInfo();
		}
		columnHeaderNode.Range.Format.HorizontalAlignment = (HorizontalAlignments)2;
		if (columnHeaderNode.Range.Format.FontInfo == null)
		{
			columnHeaderNode.Range.Format.FontInfo = new GridFontInfo();
		}
		if (!paddingAddedAboveRowHeaderColumn && colItem.IsLeaf)
		{
			gridColumnHeaderNodes.Add(CreatePaddingAddedAboveRowHeaderColumn(num));
			paddingAddedAboveRowHeaderColumn = true;
		}
		List<ColumnHeaderNode> list = new List<ColumnHeaderNode>();
		int num2 = 0;
		object tag = colItem.Tag;
		RowColumnSpan val = (RowColumnSpan)((tag is RowColumnSpan) ? tag : null);
		int numberOfRows = 1;
		if (val != null && val.RowSpan > 1)
		{
			numberOfRows = val.RowSpan;
		}
		if (colItem.IsLeaf)
		{
			int maxDisplayElementsInColumn = GetMaxDisplayElementsInColumn(colItem);
			TraverseRowHeaders(col, colItem, maxDisplayElementsInColumn);
			col += maxDisplayElementsInColumn;
			columnHeaderNode.ChildHeaderGrouping = CreateMergedCellRange(rowThreshold, whichCol, numberOfRows, maxDisplayElementsInColumn, colItem);
			colHeaderWidth = colHeaderWidth2;
			colHeaderOffset = colHeaderOffset2;
			num2 = maxDisplayElementsInColumn;
		}
		else
		{
			bool flag2 = true;
			colHeaderWidth = (colHeaderOffset = 0f);
			foreach (GridHeaderItem child in colItem.Children)
			{
				if (string.IsNullOrEmpty(child.DisplayText))
				{
					child.DisplayText = "'";
				}
				TraversalReport traversalReport = null;
				traversalReport = ((colItem.DisplayText.Trim().Length != 0) ? TraverseColumnTree(child, rowThreshold + 1, ref colHeaderWidth2, ref colHeaderOffset2) : TraverseColumnTree(child, rowThreshold, ref colHeaderWidth2, ref colHeaderOffset2));
				if (traversalReport != null && traversalReport.NewColumnHeaderNode != null && traversalReport.NewColumnHeaderNode.GridHeader != null && !traversalReport.NewColumnHeaderNode.GridHeader.IsPathHidden)
				{
					list.Add(traversalReport.NewColumnHeaderNode);
					num2 += traversalReport.UnderlyingDescendentWidth;
				}
				if (flag2)
				{
					colHeaderOffset = colHeaderOffset2;
					flag2 = false;
				}
				colHeaderWidth += colHeaderWidth2 + (float)space;
			}
			colHeaderWidth -= space;
			if (!flag)
			{
				columnHeaderNode.ChildHeaderGrouping = CreateMergedCellRange(rowThreshold, whichCol, numberOfRows, num2, colItem);
			}
		}
		columnHeaderNode.Children = list.ToArray();
		TraversalReport traversalReport2 = new TraversalReport();
		traversalReport2.NewColumnHeaderNode = columnHeaderNode;
		traversalReport2.UnderlyingDescendentWidth = num2;
		return traversalReport2;
	}

	private void TraverseRowHeaders(int absoluteColumn, GridHeaderItem colLeafItem, int maxDisplayElements)
	{
		List<GridHeaderItem> allHeadersInTree = currentGridViewData.RootRowHeader.GetAllHeadersInTree();
		currentGridViewData.RootColumnHeader.GetAllHeadersInTreeBreadthFirst();
		int currentRowOffset = 0;
		if (filterMode)
		{
			foreach (DataRow row in filterTable.Rows)
			{
				int index = (int)row[0];
				GridHeaderItem rowHeader = allHeadersInTree[index];
				DoAddGridCell(rowHeader, ref currentRowOffset, absoluteColumn, colLeafItem, maxDisplayElements);
			}
			return;
		}
		for (int i = startRowIndex; i < endRowIndex; i++)
		{
			GridHeaderItem rowHeader2 = allHeadersInTree[i];
			DoAddGridCell(rowHeader2, ref currentRowOffset, absoluteColumn, colLeafItem, maxDisplayElements);
		}
	}

	private List<string> GetCollapsedRows()
	{
		List<string> list = new List<string>();
		if (clientViewState.Keys.Contains("CollapsedRows"))
		{
			string text = clientViewState["CollapsedRows"];
			list.AddRange(text.Split(':'));
		}
		return list;
	}

	private List<string> GetCollapsedColumns()
	{
		List<string> list = new List<string>();
		if (clientViewState.Keys.Contains("CollapsedColumns"))
		{
			string text = clientViewState["CollapsedColumns"];
			list.AddRange(text.Split(':'));
		}
		return list;
	}

	public static string GetCellCoordinates(GridHeaderItem rowHeader, GridHeaderItem columnHeader)
	{
		List<GridHeaderItem> list = new List<GridHeaderItem>();
		if (rowHeader != null)
		{
			list.AddRange(rowHeader.GetPath());
		}
		if (columnHeader != null)
		{
			list.AddRange(columnHeader.GetPath());
		}
		return Helper.HashString(GridHeaderItem.PathToString(list));
	}

	private void DoAddGridCell(GridHeaderItem rowHeader, ref int currentRowOffset, int absoluteColumn, GridHeaderItem colLeafItem, int maxDisplayElements)
	{
		if (rowHeader != null && !rowHeader.IsPathHidden)
		{
			string cellCoordinates = GetCellCoordinates(rowHeader, null);
			if (!collapsedRows.Contains(cellCoordinates) && !rowHeader.IsHiddenBasedOnFilterStatus)
			{
				AddGridCell(rowHeader, ref currentRowOffset, absoluteColumn, colLeafItem, maxDisplayElements);
			}
		}
	}

	private void AddGridCell(GridHeaderItem rowHeader, ref int currentRowOffset, int absoluteColumn, GridHeaderItem colLeafItem, int maxDisplayElements)
	{
		if (rowHeader.DisplayText != null && !string.IsNullOrEmpty(rowHeader.DisplayText.Trim()))
		{
			currentRowOffset++;
			int absoluteRow = rowHeaderStartRowIndex + currentRowOffset;
			GridCell val = currentGridViewData.Cells[rowHeader, colLeafItem];
			AddGridCell(absoluteRow, absoluteColumn, val, rowHeader, colLeafItem, val.ResolvedFormatInfo, maxDisplayElements);
		}
	}

	private int GetMaxDisplayElementsInColumn(GridHeaderItem colLeafItem)
	{
		if (colLeafItem.IsPathHidden || GridHeaderUtils.IsAnyAscendantHidden(colLeafItem))
		{
			return 0;
		}
		List<GridHeaderItem> allHeadersInTree = currentGridViewData.RootRowHeader.GetAllHeadersInTree();
		int num = 1;
		for (int i = startRowIndex; i < endRowIndex; i++)
		{
			GridCell val = currentGridViewData.Cells[allHeadersInTree[i], colLeafItem];
			num = ((num > val.DisplayElements.Count) ? num : val.DisplayElements.Count);
		}
		return num;
	}

	private void AddGridRowHeaders(GridHeaderItem rowItem)
	{
		int headerRow = rowHeaderStartRowIndex;
		List<GridHeaderItem> allHeadersInTree = rowItem.GetAllHeadersInTree();
		if (filterMode)
		{
			foreach (DataRow row in filterTable.Rows)
			{
				int index = (int)row[0];
				GridHeaderItem rowHeader = allHeadersInTree[index];
				DoAddRowHeader(rowHeader, ref headerRow);
			}
		}
		else
		{
			for (int i = startRowIndex; i < endRowIndex; i++)
			{
				GridHeaderItem rowHeader2 = allHeadersInTree[i];
				DoAddRowHeader(rowHeader2, ref headerRow);
			}
		}
		gridRowHeadersPopulated = true;
	}

	private void DoAddRowHeader(GridHeaderItem rowHeader, ref int headerRow)
	{
		if (rowHeader == null || rowHeader.IsHiddenBasedOnFilterStatus || rowHeader.IsPathHidden || rowHeader.DisplayText.Trim().Length == 0)
		{
			return;
		}
		string cellCoordinates = GetCellCoordinates(rowHeader, null);
		if (!collapsedRows.Contains(cellCoordinates))
		{
			RowHeader rowHeader2 = AddRowHeader(rowHeader, ++headerRow, rowHeader.Depth);
			if (rowHeader2 == null)
			{
				headerRow--;
			}
			else
			{
				gridRowHeaders.Add(rowHeader2);
			}
		}
	}

	private int AddGridCell(int absoluteRow, int absoluteColumn, GridCell cell, GridHeaderItem rowGridHeaderItem, GridHeaderItem columnLeafItem, GridFormatInfo format, int maxDisplayElements)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Invalid comparison between I4 and Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between I4 and Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		if (columnLeafItem.IsPathHidden || GridHeaderUtils.IsAnyAscendantHidden(columnLeafItem))
		{
			return 0;
		}
		Kpi kpi = GetKpi(rowGridHeaderItem);
		Kpi kpi2 = GetKpi(columnLeafItem);
		Kpi val = null;
		GridHeaderItem val2 = null;
		GridCellNumericFormat gridCellNumericFormat = null;
		if (kpi != null)
		{
			val = kpi;
			val2 = columnLeafItem;
		}
		else if (kpi2 != null)
		{
			val = kpi2;
			val2 = rowGridHeaderItem;
		}
		if (val != null && val2 != null)
		{
			gridCellNumericFormat = new GridCellNumericFormat();
			if (((Collection<KpiMeasure>)(object)val.Actuals)[0] != null)
			{
				gridCellNumericFormat.IsMoneyKpiType = (int)((Collection<KpiMeasure>)(object)val.Actuals)[0].OverrideFormatProperties.FormatType == 2;
				gridCellNumericFormat.IsPercentKpiType = (int)((Collection<KpiMeasure>)(object)val.Actuals)[0].OverrideFormatProperties.FormatType == 3;
			}
			if (32 == (int)val2.HeaderType)
			{
				foreach (KpiMeasure item in (Collection<KpiMeasure>)(object)val.Actuals)
				{
					if (item != null && (BpmProperty)null != (BpmProperty)(object)((Element)item).Name && ((Element)item).Name.Text == val2.KpiTargetName && item.OverrideDisplayFormat)
					{
						gridCellNumericFormat.CellOverrideFormatSettings = item.OverrideFormatProperties;
					}
				}
			}
			else if (64 == (int)val2.HeaderType && val.Targets != null)
			{
				foreach (Target item2 in (Collection<Target>)(object)val.Targets)
				{
					if (item2 != null && (BpmProperty)null != (BpmProperty)(object)((Element)item2).Name && ((Element)item2).Name.Text == val2.KpiTargetName && ((KpiMeasure)item2).OverrideDisplayFormat)
					{
						gridCellNumericFormat.CellOverrideFormatSettings = ((KpiMeasure)item2).OverrideFormatProperties;
					}
				}
			}
		}
		int id = rowGridHeaderItem.Id;
		int id2 = columnLeafItem.Id;
		GridCellRendering gridCellRendering = new GridCellRendering();
		gridCellRendering.Cell = cell;
		gridCellRendering.RowHeaderId = id;
		gridCellRendering.ColumnLeafItemId = id2;
		gridCellRendering.NumericFormat = gridCellNumericFormat;
		_ = id.ToString(CultureInfo.InvariantCulture) + id2.ToString(CultureInfo.InvariantCulture);
		List<GridDisplayElementRendering> list = new List<GridDisplayElementRendering>();
		int num = absoluteColumn;
		if (cell.DisplayElements.Count == 0)
		{
			list.Add(AddTextOrNumberToCell(absoluteRow, num++, null, format));
		}
		else
		{
			foreach (GridDisplayElement displayElement in cell.DisplayElements)
			{
				if (displayElement is GridDisplayElementIndicator)
				{
					GridDisplayElementIndicator val3 = (GridDisplayElementIndicator)displayElement;
					if (val3.IndicatorBand < -1)
					{
						continue;
					}
					object obj = ((FirstClassElementCollectionBase<IndicatorCollection, Indicator>)(object)model.GetIndicators())[val3.IndicatorLocation.HashGuid];
					Hashtable hashtable = (Hashtable)indicatorImagesCollection[((Element)(Indicator)obj).Guid];
					if (hashtable == null)
					{
						hashtable = (Hashtable)(indicatorImagesCollection[((Element)(Indicator)obj).Guid] = new Hashtable());
					}
					object[] array = (object[])hashtable[val3.IndicatorBand - 1];
					if (array == null)
					{
						Image image = null;
						image = ((-1 != val3.IndicatorBand && val3.IndicatorBand != 0) ? ((Indicator)obj).IndicatorBands[val3.IndicatorBand - 1].Image : ((Indicator)obj).NoDataIndicatorBand.Image);
						if (image != null)
						{
							using (new RevertToSelfHelper(revert: true))
							{
								string translatedTempFolderPath = ExportHelper.GetTranslatedTempFolderPath(((Element)(Indicator)obj).Guid.ToString() + (val3.IndicatorBand - 1));
								tempFileCleanupLog.Add(translatedTempFolderPath);
								array = (object[])(hashtable[val3.IndicatorBand - 1] = new object[3] { translatedTempFolderPath, image.Width, image.Height });
								image.Save(translatedTempFolderPath);
							}
						}
					}
					if (cell.DisplayElements.Count == 1 && cell.DisplayElements.Count < maxDisplayElements - 1)
					{
						list.Add(AddTextOrNumberToCell(absoluteRow, num++, null, format));
					}
					list.Add(AddImageToCell(absoluteRow, num++, array, format));
				}
				else if (displayElement is GridDisplayElementHyperLink)
				{
					list.Add(AddTextOrNumberToCell(absoluteRow, num++, displayElement, format));
				}
				else if (displayElement is GridDisplayElementNumber)
				{
					list.Add(AddTextOrNumberToCell(absoluteRow, num++, displayElement, format));
				}
				else if (displayElement is GridDisplayElementText)
				{
					list.Add(AddTextOrNumberToCell(absoluteRow, num++, displayElement, format));
				}
			}
		}
		int count = list.Count;
		for (int i = 0; i < maxDisplayElements - count; i++)
		{
			list.Add(AddTextOrNumberToCell(absoluteRow, num++, null, format));
		}
		gridCellRendering.Elements = list.ToArray();
		gridCells.Add(gridCellRendering);
		return count;
	}

	private void ApplyDefaultBackColor(List<ColumnHeaderNode> columnHeaderNodes)
	{
		if (columnHeaderNodes != null)
		{
			ApplyDefaultBackColor(columnHeaderNodes.ToArray());
		}
	}

	private void ApplyDefaultBackColor(ColumnHeaderNode[] columnHeaderNodes)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		if (columnHeaderNodes == null || columnHeaderDefaultBackColor == null)
		{
			return;
		}
		foreach (ColumnHeaderNode columnHeaderNode in columnHeaderNodes)
		{
			if (columnHeaderNode == null)
			{
				continue;
			}
			if (columnHeaderNode.Range != null)
			{
				if (columnHeaderNode.Range.Format == null)
				{
					columnHeaderNode.Range.Format = new GridFormatInfo();
					columnHeaderNode.Range.Format.BackColor = columnHeaderDefaultBackColor;
				}
				else if (columnHeaderNode.Range.Format.BackColor == null)
				{
					columnHeaderNode.Range.Format.BackColor = columnHeaderDefaultBackColor;
				}
			}
			if (columnHeaderNode.ChildHeaderGrouping != null)
			{
				if (columnHeaderNode.ChildHeaderGrouping.Format == null)
				{
					columnHeaderNode.ChildHeaderGrouping.Format = new GridFormatInfo();
					columnHeaderNode.ChildHeaderGrouping.Format.BackColor = columnHeaderDefaultBackColor;
				}
				else if (columnHeaderNode.ChildHeaderGrouping.Format.BackColor == null)
				{
					columnHeaderNode.ChildHeaderGrouping.Format.BackColor = columnHeaderDefaultBackColor;
				}
			}
			ApplyDefaultBackColor(columnHeaderNode.Children);
		}
	}

	private bool ContainsActualOrTargetColumnHeaders(GridHeaderItem colItem)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between I4 and Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between I4 and Unknown
		if (colItem == null)
		{
			return false;
		}
		if (colItem.IsLeaf)
		{
			if (32 == (int)colItem.HeaderType || 64 == (int)colItem.HeaderType)
			{
				return true;
			}
			return false;
		}
		if (colItem.Children != null)
		{
			foreach (GridHeaderItem child in colItem.Children)
			{
				if (!ContainsActualOrTargetColumnHeaders(child))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	private void RemoveActualAndTargetColumnHeaders(ColumnHeaderNode node)
	{
		if (AreAllChildrenActualOrTargetHeaders(node))
		{
			node.Children = new ColumnHeaderNode[0];
		}
		else if (node.Children != null)
		{
			ColumnHeaderNode[] children = node.Children;
			foreach (ColumnHeaderNode node2 in children)
			{
				RemoveActualAndTargetColumnHeaders(node2);
			}
		}
	}

	private bool AreAllChildrenActualOrTargetHeaders(ColumnHeaderNode node)
	{
		if (node == null || node.Children == null)
		{
			return false;
		}
		bool result = false;
		ColumnHeaderNode[] children = node.Children;
		foreach (ColumnHeaderNode columnHeaderNode in children)
		{
			if (columnHeaderNode != null)
			{
				result = true;
				if (!IsAnActualOrTargetHeader(columnHeaderNode))
				{
					return false;
				}
			}
		}
		return result;
	}

	private bool IsAnActualOrTargetHeader(ColumnHeaderNode node)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		if (node == null)
		{
			return false;
		}
		if (node.Children != null && node.Children.GetLength(0) > 0)
		{
			return false;
		}
		if (node.GridHeader != null && ((int)node.GridHeader.HeaderType == 32 || (int)node.GridHeader.HeaderType == 64))
		{
			return true;
		}
		return false;
	}
}
