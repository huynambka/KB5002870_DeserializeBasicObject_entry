using System;
using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class OutlineNumbering
{
	internal class OutlineLevels
	{
		public int Current;

		public int Next;

		public OutlineLevels(int current, int next)
		{
			Current = current;
			Next = next;
		}
	}

	private Dictionary<Guid, OutlineLevels> _outline;

	public OutlineNumbering(Guid rootParent)
	{
		_outline = new Dictionary<Guid, OutlineLevels>();
		_outline[rootParent] = new OutlineLevels(1, 1);
	}

	public int GetCurrent(Guid current)
	{
		return _outline[current].Current;
	}

	public void Add(Guid current, Guid parent)
	{
		if (!_outline.ContainsKey(parent))
		{
			_outline[parent] = new OutlineLevels(1, 1);
		}
		if (!_outline.ContainsKey(current))
		{
			_outline[current] = new OutlineLevels(_outline[parent].Next, 1);
			_outline[parent].Next++;
		}
	}
}
