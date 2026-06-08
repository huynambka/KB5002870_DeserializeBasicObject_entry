namespace Microsoft.Office.Visio.Server.Render;

internal class WorldCoordinatesRectangle
{
	private const double Infinity = 1E+30;

	private const double RectangleLeftLimit = -1E+30;

	private const double RectangleTopLimit = 1E+30;

	private const double RectangleRightLimit = 1E+30;

	private const double RectangleBottomLimit = -1E+30;

	private double left;

	private double top;

	private double right;

	private double bottom;

	internal double Left
	{
		get
		{
			return left;
		}
		set
		{
			left = value;
		}
	}

	internal double Top
	{
		get
		{
			return top;
		}
		set
		{
			top = value;
		}
	}

	internal double Right
	{
		get
		{
			return right;
		}
		set
		{
			right = value;
		}
	}

	internal double Bottom
	{
		get
		{
			return bottom;
		}
		set
		{
			bottom = value;
		}
	}

	internal WorldCoordinatesRectangle()
	{
		left = -1E+30;
		top = 1E+30;
		right = 1E+30;
		bottom = -1E+30;
	}

	internal WorldCoordinatesRectangle(double left, double top, double right, double bottom)
	{
		this.left = left;
		this.top = top;
		this.right = right;
		this.bottom = bottom;
	}

	internal void Inflate(double leftValue, double topValue, double rightValue, double bottomValue)
	{
		if (!IsMaximal())
		{
			top += topValue;
			left -= leftValue;
			bottom -= bottomValue;
			right += rightValue;
		}
	}

	internal bool IsMaximal()
	{
		if (left == -1E+30 && top == 1E+30 && right == 1E+30)
		{
			return bottom == -1E+30;
		}
		return false;
	}

	internal double Width()
	{
		if (!(right >= left))
		{
			return left - right;
		}
		return right - left;
	}

	internal double Height()
	{
		if (!(bottom < top))
		{
			return bottom - top;
		}
		return top - bottom;
	}
}
