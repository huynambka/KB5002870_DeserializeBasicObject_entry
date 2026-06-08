using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompMemberProperty
{
	private string _name;

	private string _caption;

	private string _value;

	public string Name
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

	public string Value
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
}
