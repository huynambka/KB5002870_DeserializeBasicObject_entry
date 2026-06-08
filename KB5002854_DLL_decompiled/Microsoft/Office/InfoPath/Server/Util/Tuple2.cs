namespace Microsoft.Office.InfoPath.Server.Util;

internal class Tuple2<FirstType, SecondType>
{
	private FirstType _first;

	private SecondType _second;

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

	internal Tuple2(FirstType first, SecondType second)
	{
		_first = first;
		_second = second;
	}
}
