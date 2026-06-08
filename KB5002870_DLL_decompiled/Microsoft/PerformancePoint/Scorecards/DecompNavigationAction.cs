using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompNavigationAction
{
	private string _name;

	private string _caption;

	private bool _enabled;

	private string _parentCaption;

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

	public string ParentCaption
	{
		get
		{
			return _parentCaption;
		}
		set
		{
			_parentCaption = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
		}
	}
}
