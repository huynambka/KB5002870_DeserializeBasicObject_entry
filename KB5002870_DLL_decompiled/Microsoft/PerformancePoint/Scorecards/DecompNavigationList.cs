using System;
using System.Collections.Generic;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public sealed class DecompNavigationList
{
	private readonly List<DecompNavigationGroup> _groups;

	public List<DecompNavigationGroup> Groups => _groups;

	public DecompNavigationList()
	{
		_groups = new List<DecompNavigationGroup>();
	}
}
