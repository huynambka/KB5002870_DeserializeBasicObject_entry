using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class DecompRenderResultLevel
{
	private readonly List<DecompRenderResultNode> _levelNodes;

	private string _name;

	private string _caption;

	private int _totalLevelNodeCount;

	private string _hierarchyName;

	private string _sortedBy;

	public string SortedBy
	{
		get
		{
			return _sortedBy;
		}
		set
		{
			_sortedBy = value;
		}
	}

	public string HierarchyName
	{
		get
		{
			return _hierarchyName;
		}
		set
		{
			_hierarchyName = value;
		}
	}

	public int TotalNodeCount
	{
		get
		{
			return _totalLevelNodeCount;
		}
		set
		{
			_totalLevelNodeCount = value;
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

	public List<DecompRenderResultNode> Nodes => _levelNodes;

	public DecompRenderResultLevel()
	{
		_levelNodes = new List<DecompRenderResultNode>();
	}

	public void Validate()
	{
	}
}
