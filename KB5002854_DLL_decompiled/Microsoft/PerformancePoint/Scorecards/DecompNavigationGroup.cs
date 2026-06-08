using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompNavigationGroup
{
	private string _name;

	private string _caption;

	private readonly List<DecompNavigationAction> _actions;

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

	public List<DecompNavigationAction> Actions => _actions;

	public DecompNavigationGroup()
	{
		_actions = new List<DecompNavigationAction>();
	}
}
