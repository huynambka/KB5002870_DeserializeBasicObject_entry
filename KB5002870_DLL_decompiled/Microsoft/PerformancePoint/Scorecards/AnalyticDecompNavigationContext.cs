using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AnalyticDecompNavigationContext
{
	private string _type;

	private string _navContext;

	private string _title;

	public string Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	public string NavigationContext
	{
		get
		{
			return _navContext;
		}
		set
		{
			_navContext = value;
		}
	}

	public string Title
	{
		get
		{
			return _title;
		}
		set
		{
			_title = value;
		}
	}

	public AnalyticDecompNavigationContext()
	{
	}

	public AnalyticDecompNavigationContext(string type, string navcontext, string title)
	{
		_type = type;
		_navContext = navcontext;
		_title = title;
	}
}
