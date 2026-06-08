using System;
using System.Collections.Generic;

namespace Microsoft.Office.OpenWebApplication;

internal class DiscoveryData
{
	private class ZoneAppSort : IComparer<ActionEntry>
	{
		public int Compare(ActionEntry x, ActionEntry y)
		{
			if (x.Zone > y.Zone)
			{
				return 1;
			}
			if (x.Zone < y.Zone)
			{
				return -1;
			}
			int num = string.Compare(x.App, y.App, StringComparison.InvariantCultureIgnoreCase);
			if (num != 0)
			{
				return num;
			}
			if (x.Action > y.Action)
			{
				return 1;
			}
			if (x.Action < y.Action)
			{
				return -1;
			}
			num = string.Compare(x.Extension, y.Extension, StringComparison.InvariantCultureIgnoreCase);
			if (num != 0)
			{
				return num;
			}
			num = string.Compare(x.ProgId, y.ProgId, StringComparison.InvariantCultureIgnoreCase);
			if (num != 0)
			{
				return num;
			}
			return string.Compare(x.UrlSrc, y.UrlSrc);
		}
	}

	public List<ActionEntry> Actions { get; private set; }

	public ProofKeySet ProofKeys { get; set; }

	public DiscoveryData(List<ActionEntry> actions = null, ProofKeySet proofKeys = null)
	{
		Actions = actions ?? new List<ActionEntry>();
		ProofKeys = proofKeys;
	}

	public bool ContainsDataTypes(DiscoveryDataTypes dataTypesToCheck)
	{
		if ((dataTypesToCheck & DiscoveryDataTypes.Actions) != DiscoveryDataTypes.None && Actions.Count == 0)
		{
			return false;
		}
		if ((dataTypesToCheck & DiscoveryDataTypes.ProofKeys) != DiscoveryDataTypes.None && ProofKeys == null)
		{
			return false;
		}
		return true;
	}

	internal void SortActions()
	{
		Actions.Sort(new ZoneAppSort());
	}
}
