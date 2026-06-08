namespace Microsoft.PerformancePoint.Scorecards;

public class RowColumnSpan
{
	private int rowSpan = 1;

	private int colSpan = 1;

	public int RowSpan
	{
		get
		{
			return rowSpan;
		}
		set
		{
			rowSpan = value;
		}
	}

	public int ColSpan
	{
		get
		{
			return colSpan;
		}
		set
		{
			colSpan = value;
		}
	}

	public void IncrementRowSpan()
	{
		rowSpan++;
	}

	public void IncrementColSpan()
	{
		colSpan++;
	}

	public void DecrementRowSpan()
	{
		rowSpan--;
	}

	public void DecrementColSpan()
	{
		colSpan--;
	}
}
