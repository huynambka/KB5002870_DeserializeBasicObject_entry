using System;
using System.Windows.Forms;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public abstract class DashboardElement : SecondClassElement, IEquatable<DashboardElement>
{
	private DashboardElementSize height;

	private DashboardElementSize width;

	public DashboardElementSize Height
	{
		get
		{
			return height;
		}
		set
		{
			height = value;
		}
	}

	public DashboardElementSize Width
	{
		get
		{
			return width;
		}
		set
		{
			width = value;
		}
	}

	protected DashboardElement()
	{
		height = new DashboardElementSize();
		height.Measurement = 100;
		height.Units = SizeType.Percent;
		width = new DashboardElementSize();
		width.Measurement = 100;
		width.Units = SizeType.Percent;
	}

	public override void CopyFrom(Element element)
	{
		base.CopyFrom(element);
		if (element is DashboardElement dashboardElement)
		{
			Height = null;
			if (dashboardElement.Height != null)
			{
				Height = dashboardElement.Height.Clone() as DashboardElementSize;
			}
			Width = null;
			if (dashboardElement.Width != null)
			{
				Width = dashboardElement.Width.Clone() as DashboardElementSize;
			}
		}
	}

	public override DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is DashboardElement dashboardElement))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = base.Diff(oldValue);
		if (Height != null)
		{
			diffCollection.AddRange(Height.Diff(dashboardElement.Height));
		}
		if (Width != null)
		{
			diffCollection.AddRange(Width.Diff(dashboardElement.Width));
		}
		return diffCollection;
	}

	public bool Equals(DashboardElement other)
	{
		if (other != null)
		{
			return Equals((Element)other);
		}
		return false;
	}
}
