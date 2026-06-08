using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DecompRenderResultNode
{
	private string _name;

	private string _caption;

	private double _value;

	private string _formattedValue;

	private bool _hasChildren;

	private double _bottomSumValue;

	private string _bottomSumFormattedValue;

	private double _topSumValue;

	private string _topSumFormattedValue;

	public double Value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
		}
	}

	public string FormattedValue
	{
		get
		{
			return _formattedValue;
		}
		set
		{
			_formattedValue = value;
		}
	}

	public bool HasChildren
	{
		get
		{
			return _hasChildren;
		}
		set
		{
			_hasChildren = value;
		}
	}

	public string UniqueName
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	public string Caption
	{
		get
		{
			return _caption;
		}
		set
		{
			_caption = value;
		}
	}

	public double BottomSumValue
	{
		get
		{
			return _bottomSumValue;
		}
		set
		{
			_bottomSumValue = value;
		}
	}

	public string BottomSumFormattedValue
	{
		get
		{
			return _bottomSumFormattedValue;
		}
		set
		{
			_bottomSumFormattedValue = value;
		}
	}

	public double TopSumValue
	{
		get
		{
			return _topSumValue;
		}
		set
		{
			_topSumValue = value;
		}
	}

	public string TopSumFormattedValue
	{
		get
		{
			return _topSumFormattedValue;
		}
		set
		{
			_topSumFormattedValue = value;
		}
	}

	public void Validate()
	{
	}
}
