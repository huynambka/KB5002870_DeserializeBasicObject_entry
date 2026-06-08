using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DashboardElementContainer : DashboardElement
{
	private DashboardElementCollection dashboardElements = new DashboardElementCollection();

	private LayoutOrientation orientation;

	[XmlArray]
	public DashboardElementCollection DashboardElements => dashboardElements;

	[XmlAttribute]
	public LayoutOrientation Orientation
	{
		get
		{
			return orientation;
		}
		set
		{
			orientation = value;
		}
	}

	public override object Clone()
	{
		DashboardElementContainer dashboardElementContainer = new DashboardElementContainer();
		dashboardElementContainer.CopyFrom(this);
		return dashboardElementContainer;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is DashboardElementContainer dashboardElementContainer)
		{
			Orientation = dashboardElementContainer.Orientation;
			dashboardElements.Clear();
			CollectionUtils.DeepCopyList(dashboardElementContainer.DashboardElements, dashboardElements);
		}
	}

	public List<DashboardItem> GetDashboardItems()
	{
		List<DashboardItem> list = new List<DashboardItem>();
		foreach (DashboardElement dashboardElement in dashboardElements)
		{
			if (dashboardElement is DashboardElementContainer)
			{
				DashboardElementContainer dashboardElementContainer = (DashboardElementContainer)dashboardElement;
				list.AddRange(dashboardElementContainer.GetDashboardItems());
			}
			else if (dashboardElement is DashboardItem item)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DashboardElementContainer dashboardElementContainer))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		Helper.CheckDiff(diffCollection, Helper.GetString("DashboardElementContainer_Orientation", Helper.GetCurrentUICulture()), Orientation, dashboardElementContainer.Orientation);
		diffCollection.AddRange(dashboardElements.Diff(dashboardElementContainer.DashboardElements));
		return diffCollection;
	}

	public override void Validate()
	{
		base.Validate();
		foreach (DashboardElement dashboardElement in DashboardElements)
		{
			dashboardElement.Validate();
		}
	}

	public bool IsHorizontal()
	{
		if (Orientation == LayoutOrientation.HorizontalLeftJustified || Orientation == LayoutOrientation.HorizontalRightJustified)
		{
			return true;
		}
		return false;
	}

	public bool IsVertical()
	{
		if (Orientation == LayoutOrientation.VerticalTopJustified || Orientation == LayoutOrientation.VerticalBottomJustified || Orientation == LayoutOrientation.Stacked || Orientation == LayoutOrientation.Hidden)
		{
			return true;
		}
		return false;
	}
}
