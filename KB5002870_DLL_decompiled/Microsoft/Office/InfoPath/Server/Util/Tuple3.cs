namespace Microsoft.Office.InfoPath.Server.Util;

internal class Tuple3<FirstType, SecondType, ThirdType>
{
	private FirstType _first;

	private SecondType _second;

	private ThirdType _third;

	internal FirstType First
	{
		get
		{
			return _first;
		}
		set
		{
			_first = value;
		}
	}

	internal SecondType Second
	{
		get
		{
			return _second;
		}
		set
		{
			_second = value;
		}
	}

	internal ThirdType Third
	{
		get
		{
			return _third;
		}
		set
		{
			_third = value;
		}
	}

	internal Tuple3(FirstType first, SecondType second, ThirdType third)
	{
		_first = first;
		_second = second;
		_third = third;
	}
}
