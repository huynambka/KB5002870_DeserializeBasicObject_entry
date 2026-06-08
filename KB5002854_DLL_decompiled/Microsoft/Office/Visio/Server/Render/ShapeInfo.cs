using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class ShapeInfo
{
	private readonly Shape shape;

	private string shapeID;

	private bool hasGeometry;

	private GroupSelectModes groupSelectMode;

	private bool selectable;

	private List<HyperlinkInfo> hyperlinks;

	private List<DataItemInfo> dataItems;

	private bool hasPointsOfInterest;

	private bool rendered;

	private Bounds bounds;

	private Point2D[] oneDEndPoints;

	private List<Point2D> outline;

	private int tabXIndex;

	private int tabYIndex;

	private bool draw1DSelection;

	private ShapeInfo previous;

	private ShapeInfo next;

	public Shape Shape => shape;

	public string ShapeID => shapeID;

	public bool HasGeometry => hasGeometry;

	public GroupSelectModes GroupSelectMode => groupSelectMode;

	public bool Selectable
	{
		get
		{
			return selectable;
		}
		set
		{
			selectable = value;
		}
	}

	public List<HyperlinkInfo> Hyperlinks => hyperlinks;

	public List<DataItemInfo> DataItems => dataItems;

	public bool HasPointsOfInterest
	{
		get
		{
			return hasPointsOfInterest;
		}
		set
		{
			hasPointsOfInterest = value;
		}
	}

	public bool Rendered
	{
		get
		{
			return rendered;
		}
		set
		{
			rendered = value;
		}
	}

	public Bounds Bounds
	{
		get
		{
			return bounds;
		}
		set
		{
			bounds = value;
		}
	}

	public Point2D[] OneDEndPoints
	{
		get
		{
			return oneDEndPoints;
		}
		set
		{
			oneDEndPoints = value;
		}
	}

	public List<Point2D> Outline
	{
		get
		{
			return outline;
		}
		set
		{
			outline = value;
		}
	}

	public int TabXIndex
	{
		get
		{
			return tabXIndex;
		}
		set
		{
			tabXIndex = value;
		}
	}

	public int TabYIndex
	{
		get
		{
			return tabYIndex;
		}
		set
		{
			tabYIndex = value;
		}
	}

	public ShapeInfo Previous
	{
		get
		{
			return previous;
		}
		set
		{
			previous = value;
		}
	}

	public ShapeInfo Next
	{
		get
		{
			return next;
		}
		set
		{
			next = value;
		}
	}

	public bool Draw1DSelection => draw1DSelection;

	public bool Accessible
	{
		get
		{
			if (rendered && selectable)
			{
				if (!hasPointsOfInterest)
				{
					return shape.Parent.GetTypeCode() == VObject.TypeCode.Page;
				}
				return true;
			}
			return false;
		}
	}

	private ShapeInfo(Shape shape)
	{
		this.shape = shape;
		draw1DSelection = Helper.Is1D(this.shape) && (this.shape.Shapes == null || this.shape.Shapes.Count == 0);
	}

	public static ShapeInfo FromShape(Shape shape)
	{
		ShapeInfo shapeInfo = new ShapeInfo(shape);
		shapeInfo.shapeID = shape.ID.ToString(CultureInfo.InvariantCulture);
		shapeInfo.hasGeometry = Helper.HasGeometry(shape);
		shapeInfo.groupSelectMode = Helper.GetGroupSelectMode(shape);
		return shapeInfo;
	}

	public void ProcessHyperlinks(CultureInfo culture)
	{
		if (hyperlinks != null)
		{
			Logger.Current.LogMessageTag(1606801u, LogCategory.RDM, LogTraceLevel.Medium, "Encountered invalid hyperlink. Is throwing an exception now.");
			throw new InvalidOperationException();
		}
		HyperlinkList hyperlinkList = shape.Hyperlinks;
		if (hyperlinkList == null || hyperlinkList.Count <= 0)
		{
			return;
		}
		List<HyperlinkInfo> list = new List<HyperlinkInfo>();
		int num = 0;
		foreach (Hyperlink item in hyperlinkList)
		{
			if (item != null)
			{
				HyperlinkInfo hyperlinkInfo = HyperlinkInfo.FromHyperlink(item, num, shape);
				if (hyperlinkInfo != null)
				{
					list.Add(hyperlinkInfo);
					num = checked(num + 1);
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort(new ItemInfoComparer(culture, emptyKeyFirst: true));
			hyperlinks = list;
		}
	}

	public void ProcessDataItems(CultureInfo culture)
	{
		if (dataItems != null)
		{
			Logger.Current.LogMessageTag(1606802u, LogCategory.RDM, LogTraceLevel.Medium, "Data items were being re-processed. Is throwing exception now.");
			throw new InvalidOperationException();
		}
		DataItemList data = shape.Data;
		if (data == null || data.Count <= 0)
		{
			return;
		}
		List<DataItemInfo> list = new List<DataItemInfo>();
		int num = 0;
		foreach (DataItem item in data)
		{
			if (item != null)
			{
				DataItemInfo dataItemInfo = DataItemInfo.FromDataItem(item, num, shape);
				if (dataItemInfo != null)
				{
					list.Add(dataItemInfo);
					num = checked(num + 1);
				}
			}
		}
		if (list.Count > 0)
		{
			list.Sort(new ItemInfoComparer(culture, emptyKeyFirst: false));
			dataItems = list;
		}
	}
}
