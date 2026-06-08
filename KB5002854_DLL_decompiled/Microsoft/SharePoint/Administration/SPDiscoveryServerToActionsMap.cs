using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.OpenWebApplication;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPDiscoveryServerToActionsMap : ConcurrentDictionary<string, List<ActionEntry>>
{
	internal int CountAll
	{
		get
		{
			if (base.Count == 0)
			{
				return 0;
			}
			int num = 0;
			foreach (string key in base.Keys)
			{
				num += base[key].Count;
			}
			return num;
		}
	}

	internal SPDiscoveryServerToActionsMap()
		: base((IEqualityComparer<string>)StringComparer.OrdinalIgnoreCase)
	{
	}

	internal SPDiscoveryServerToActionsMap FindAll(string app, WopiZone zone, WopiAction action, string extension, string progId, string server = null)
	{
		SPDiscoveryServerToActionsMap sPDiscoveryServerToActionsMap = new SPDiscoveryServerToActionsMap();
		if (base.Count == 0)
		{
			return sPDiscoveryServerToActionsMap;
		}
		if (string.IsNullOrEmpty(server))
		{
			foreach (string key in base.Keys)
			{
				List<ActionEntry> list = base[key];
				List<ActionEntry> list2 = list.FindAll(ActionEntry.FindActionEntry(app, zone, action, extension, progId, WopiCapability.Invalid));
				if (list2.Count > 0)
				{
					sPDiscoveryServerToActionsMap[key] = list2;
				}
			}
		}
		else
		{
			if (!ContainsKey(server))
			{
				return sPDiscoveryServerToActionsMap;
			}
			List<ActionEntry> list3 = base[server].FindAll(ActionEntry.FindActionEntry(app, zone, action, extension, progId, WopiCapability.Invalid));
			if (list3.Count > 0)
			{
				sPDiscoveryServerToActionsMap[server] = list3;
			}
		}
		return sPDiscoveryServerToActionsMap;
	}

	internal ActionEntry Find(WopiZone zone, WopiAction action, string extension, string progId, ref string foundServer)
	{
		foundServer = string.Empty;
		if (base.Count == 0)
		{
			return null;
		}
		foreach (string key in base.Keys)
		{
			List<ActionEntry> list = base[key];
			ActionEntry actionEntry = list.Find(ActionEntry.FindActionEntry(string.Empty, zone, action, extension, progId, WopiCapability.Invalid));
			if (actionEntry != null)
			{
				foundServer = key;
				return actionEntry;
			}
		}
		return null;
	}

	internal List<ActionEntry> ToDiscoveryActions()
	{
		List<ActionEntry> list = new List<ActionEntry>();
		foreach (string key in base.Keys)
		{
			list.AddRange(base[key]);
		}
		return list;
	}
}
