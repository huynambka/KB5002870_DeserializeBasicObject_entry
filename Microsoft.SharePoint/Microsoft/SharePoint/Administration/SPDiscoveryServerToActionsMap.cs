using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.Office.OpenWebApplication;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E4 RID: 2276
	internal sealed class SPDiscoveryServerToActionsMap : ConcurrentDictionary<string, List<ActionEntry>>
	{
		// Token: 0x06005E11 RID: 24081 RVA: 0x002CD7BE File Offset: 0x002CB9BE
		internal SPDiscoveryServerToActionsMap()
			: base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x06005E12 RID: 24082 RVA: 0x002CD7CC File Offset: 0x002CB9CC
		internal SPDiscoveryServerToActionsMap FindAll(string app, WopiZone zone, WopiAction action, string extension, string progId, string server = null)
		{
			SPDiscoveryServerToActionsMap spdiscoveryServerToActionsMap = new SPDiscoveryServerToActionsMap();
			if (base.Count == 0)
			{
				return spdiscoveryServerToActionsMap;
			}
			if (string.IsNullOrEmpty(server))
			{
				using (IEnumerator<string> enumerator = base.Keys.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						List<ActionEntry> list = base[text];
						List<ActionEntry> list2 = list.FindAll(ActionEntry.FindActionEntry(app, zone, action, extension, progId, WopiCapability.Invalid));
						if (list2.Count > 0)
						{
							spdiscoveryServerToActionsMap[text] = list2;
						}
					}
					return spdiscoveryServerToActionsMap;
				}
			}
			if (!base.ContainsKey(server))
			{
				return spdiscoveryServerToActionsMap;
			}
			List<ActionEntry> list3 = base[server].FindAll(ActionEntry.FindActionEntry(app, zone, action, extension, progId, WopiCapability.Invalid));
			if (list3.Count > 0)
			{
				spdiscoveryServerToActionsMap[server] = list3;
			}
			return spdiscoveryServerToActionsMap;
		}

		// Token: 0x06005E13 RID: 24083 RVA: 0x002CD89C File Offset: 0x002CBA9C
		internal ActionEntry Find(WopiZone zone, WopiAction action, string extension, string progId, ref string foundServer)
		{
			foundServer = string.Empty;
			if (base.Count == 0)
			{
				return null;
			}
			foreach (string text in base.Keys)
			{
				List<ActionEntry> list = base[text];
				ActionEntry actionEntry = list.Find(ActionEntry.FindActionEntry(string.Empty, zone, action, extension, progId, WopiCapability.Invalid));
				if (actionEntry != null)
				{
					foundServer = text;
					return actionEntry;
				}
			}
			return null;
		}

		// Token: 0x06005E14 RID: 24084 RVA: 0x002CD928 File Offset: 0x002CBB28
		internal List<ActionEntry> ToDiscoveryActions()
		{
			List<ActionEntry> list = new List<ActionEntry>();
			foreach (string text in base.Keys)
			{
				list.AddRange(base[text]);
			}
			return list;
		}

		// Token: 0x17001A58 RID: 6744
		// (get) Token: 0x06005E15 RID: 24085 RVA: 0x002CD984 File Offset: 0x002CBB84
		internal int CountAll
		{
			get
			{
				if (base.Count == 0)
				{
					return 0;
				}
				int num = 0;
				foreach (string text in base.Keys)
				{
					num += base[text].Count;
				}
				return num;
			}
		}
	}
}
