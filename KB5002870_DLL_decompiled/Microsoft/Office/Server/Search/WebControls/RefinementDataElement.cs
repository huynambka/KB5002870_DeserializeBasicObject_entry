namespace Microsoft.Office.Server.Search.WebControls;

public class RefinementDataElement
{
	private string _FilterDisplayValue;

	private string _FilterTooltip;

	private long _FilterValueCount;

	private float _FilterValuePercentage = -1f;

	private int _Indentation;

	public string FilterDisplayValue
	{
		get
		{
			return _FilterDisplayValue;
		}
		set
		{
			_FilterDisplayValue = value;
		}
	}

	public string FilterTooltip
	{
		get
		{
			return _FilterTooltip;
		}
		set
		{
			_FilterTooltip = value;
		}
	}

	public long FilterValueCount
	{
		get
		{
			return _FilterValueCount;
		}
		set
		{
			_FilterValueCount = value;
		}
	}

	public float FilterValuePercentage
	{
		get
		{
			return _FilterValuePercentage;
		}
		set
		{
			_FilterValuePercentage = value;
		}
	}

	public int Indentation
	{
		get
		{
			return _Indentation;
		}
		set
		{
			_Indentation = value;
		}
	}

	public RefinementDataElement(string filterDisplayName, long filterValueCount, float filterValuePercentage)
	{
		_FilterDisplayValue = filterDisplayName;
		_FilterValueCount = filterValueCount;
		_FilterValuePercentage = filterValuePercentage;
	}
}
