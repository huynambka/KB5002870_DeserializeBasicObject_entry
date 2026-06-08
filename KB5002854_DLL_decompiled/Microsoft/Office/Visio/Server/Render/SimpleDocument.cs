using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Graphics;
using Microsoft.Office.Visio.Server.Common;
using Microsoft.Office.Visio.Server.Model;

namespace Microsoft.Office.Visio.Server.Render;

internal sealed class SimpleDocument : IRenderingObserver
{
	private sealed class BoundsComparer : IComparer<ShapeInfo>
	{
		public static readonly BoundsComparer Instance = new BoundsComparer();

		private BoundsComparer()
		{
		}

		public int Compare(ShapeInfo first, ShapeInfo second)
		{
			if (first == null)
			{
				throw new ArgumentNullException("first");
			}
			if (second == null)
			{
				throw new ArgumentNullException("second");
			}
			checked
			{
				double num = unchecked(checked(first.Bounds.Right - first.Bounds.Left) / 2) + first.Bounds.Left;
				double value = unchecked(checked(second.Bounds.Right - second.Bounds.Left) / 2) + second.Bounds.Left;
				return num.CompareTo(value);
			}
		}
	}

	private const int MaxPathLength = 3;

	private const int BandCount = 6;

	private readonly Page page;

	private CultureInfo culture;

	private string id;

	private string etag;

	private bool fileRequiresCheckout;

	private bool fileReadOnly;

	private bool fileViewOnly;

	private bool refreshWarning;

	private HashSet<long> commentedShapes;

	private readonly ShapeInfo[] path = new ShapeInfo[3];

	private int pathLength;

	private int depth;

	private ShapeInfo first;

	private ShapeInfo last;

	private List<ShapeInfo>[] bands;

	private double perBandHeight;

	private Bounds contentBounds;

	public Page Page => page;

	public string ID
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

	public string ETag
	{
		get
		{
			return etag;
		}
		set
		{
			etag = value;
		}
	}

	public bool FileRequiresCheckout
	{
		get
		{
			return fileRequiresCheckout;
		}
		set
		{
			fileRequiresCheckout = value;
		}
	}

	public bool FileReadOnly
	{
		get
		{
			return fileReadOnly;
		}
		set
		{
			fileReadOnly = value;
		}
	}

	public bool FileViewOnly
	{
		get
		{
			return fileViewOnly;
		}
		set
		{
			fileViewOnly = value;
		}
	}

	public bool RefreshWarning
	{
		get
		{
			return refreshWarning;
		}
		set
		{
			refreshWarning = value;
		}
	}

	public ShapeInfo First => first;

	public ShapeInfo Last => last;

	public Bounds ContentBounds
	{
		get
		{
			return contentBounds;
		}
		set
		{
			contentBounds = value;
		}
	}

	private SimpleDocument(Page page)
	{
		if (page.IsBackground)
		{
			Logger.Current.LogMessageTag(1415203u, LogCategory.RDM, LogTraceLevel.Medium, "The given page is a background page. {0}. Is throwing an exception now.", page.Name);
			throw new ArgumentException(null, "page");
		}
		this.page = page;
		commentedShapes = new HashSet<long>();
		bands = new List<ShapeInfo>[6];
		perBandHeight = page.Properties.Height * (double)RenderingPage.PixelPerInch / 6.0;
	}

	public static SimpleDocument Create(Page page)
	{
		SimpleDocument simpleDocument = new SimpleDocument(page);
		simpleDocument.culture = Helper.GetCultureInfoForDocument(page.OwnerDocument);
		return simpleDocument;
	}

	public void RegisterComment(Comment comment)
	{
		if (comment.PageID == page.ID)
		{
			commentedShapes.Add(comment.ShapeID);
		}
	}

	void IRenderingObserver.OnShapeBegin(ShapeInfo current)
	{
		checked
		{
			if (pathLength < 3)
			{
				if (pathLength == 0)
				{
					current.Selectable = !Helper.SelectionDisabled(current.Shape);
				}
				else
				{
					ShapeInfo shapeInfo = path[pathLength - 1];
					current.Selectable = shapeInfo.Selectable && shapeInfo.GroupSelectMode != GroupSelectModes.GroupSelectOnly && !Helper.SelectionDisabled(current.Shape);
				}
				if (current.Selectable)
				{
					current.ProcessHyperlinks(culture);
					current.ProcessDataItems(culture);
					current.HasPointsOfInterest = current.Hyperlinks != null || current.DataItems != null || commentedShapes.Contains(current.Shape.ID);
				}
				current.Previous = last;
				Push(current);
			}
			depth++;
		}
	}

	void IRenderingObserver.OnShapeComplete()
	{
		if (depth < pathLength)
		{
			Logger.Current.LogMessageTag(1415232u, LogCategory.RDM, LogTraceLevel.Medium, "The path length {0} does not match depth {1}. Is throwing an exception now.", depth, pathLength);
			throw new InvalidOperationException();
		}
		if (depth == pathLength)
		{
			ShapeInfo shapeInfo = Pop();
			if (shapeInfo.Accessible)
			{
				InsertInZOrder(shapeInfo);
				AssignToBand(shapeInfo);
			}
		}
		checked
		{
			depth--;
		}
	}

	void IRenderingObserver.OnPageComplete(Rect renderFrameBounds, float drawingScale)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UpdateOutlineAndBounds(renderFrameBounds, drawingScale);
		SortBands();
		bands = null;
	}

	private void Push(ShapeInfo current)
	{
		path[pathLength] = current;
		checked
		{
			pathLength++;
		}
	}

	private ShapeInfo Pop()
	{
		checked
		{
			pathLength--;
			ShapeInfo result = path[pathLength];
			path[pathLength] = null;
			return result;
		}
	}

	private void InsertInZOrder(ShapeInfo current)
	{
		ShapeInfo previous = current.Previous;
		if (previous != null)
		{
			ShapeInfo next = previous.Next;
			previous.Next = current;
			if (next != null)
			{
				current.Next = next;
				next.Previous = current;
			}
			else
			{
				last = current;
			}
			return;
		}
		if (first != null)
		{
			first.Previous = current;
			current.Next = first;
		}
		first = current;
		if (last == null)
		{
			last = first;
		}
	}

	private void AssignToBand(ShapeInfo current)
	{
		Bounds bounds = current.Bounds;
		checked
		{
			double num = unchecked(checked(bounds.Bottom - bounds.Top) / 2) + bounds.Top;
			int num2 = (int)Math.Floor(num / perBandHeight);
			if (num2 >= 6)
			{
				num2 = 5;
			}
			else if (num2 < 0)
			{
				num2 = 0;
			}
			if (bands[num2] != null)
			{
				bands[num2].Add(current);
				return;
			}
			bands[num2] = new List<ShapeInfo>();
			bands[num2].Add(current);
		}
	}

	private void SortBands()
	{
		int i = 0;
		int num = -1;
		checked
		{
			for (; i < bands.Length; i++)
			{
				List<ShapeInfo> list = bands[i];
				if (list != null)
				{
					num++;
					list.Sort(BoundsComparer.Instance);
					for (int j = 0; j < list.Count; j++)
					{
						ShapeInfo shapeInfo = list[j];
						shapeInfo.TabYIndex = num;
						shapeInfo.TabXIndex = j;
					}
				}
			}
		}
	}

	private void UpdateOutlineAndBounds(Rect pageRenderFrameBounds, float drawingScale)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		float num = (0f - pageRenderFrameBounds.Top) * (float)RenderingPage.PixelPerInch;
		float num2 = (0f - pageRenderFrameBounds.Left) * (float)RenderingPage.PixelPerInch;
		checked
		{
			for (ShapeInfo next = first; next != null; next = next.Next)
			{
				List<Point2D> outline = next.Outline;
				for (int i = 0; i < outline.Count; i++)
				{
					Point2D value = outline[i];
					value.Y += num;
					value.Y *= drawingScale;
					value.X += num2;
					value.X *= drawingScale;
					outline[i] = value;
				}
				next.Bounds = new Bounds
				{
					Left = (int)(((float)next.Bounds.Left + num2) * drawingScale),
					Right = (int)(((float)next.Bounds.Right + num2) * drawingScale),
					Top = (int)(((float)next.Bounds.Top + num) * drawingScale),
					Bottom = (int)(((float)next.Bounds.Bottom + num) * drawingScale)
				};
				if (next.Draw1DSelection)
				{
					float num3 = 0f - pageRenderFrameBounds.Top;
					float num4 = 0f - pageRenderFrameBounds.Left;
					for (int j = 0; j < 2; j++)
					{
						next.OneDEndPoints[j].Y = num3 - next.OneDEndPoints[j].Y;
						ref Point2D reference = ref next.OneDEndPoints[j];
						reference.X += num4;
						ref Point2D reference2 = ref next.OneDEndPoints[j];
						reference2 = next.OneDEndPoints[j] * (float)RenderingPage.PixelPerInch * drawingScale;
						ref Point2D reference3 = ref next.OneDEndPoints[j];
						reference3.X += -2f;
						ref Point2D reference4 = ref next.OneDEndPoints[j];
						reference4.Y += -2f;
					}
				}
			}
		}
	}
}
