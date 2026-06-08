using System;
using System.Collections.Generic;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x02002179 RID: 8569
	internal class DiscoveryData
	{
		// Token: 0x1700647E RID: 25726
		// (get) Token: 0x06014FA6 RID: 85926 RVA: 0x00816943 File Offset: 0x00814B43
		// (set) Token: 0x06014FA7 RID: 85927 RVA: 0x0081694B File Offset: 0x00814B4B
		public List<ActionEntry> Actions { get; private set; }

		// Token: 0x1700647F RID: 25727
		// (get) Token: 0x06014FA8 RID: 85928 RVA: 0x00816954 File Offset: 0x00814B54
		// (set) Token: 0x06014FA9 RID: 85929 RVA: 0x0081695C File Offset: 0x00814B5C
		public ProofKeySet ProofKeys { get; set; }

		// Token: 0x06014FAA RID: 85930 RVA: 0x00816965 File Offset: 0x00814B65
		public DiscoveryData(List<ActionEntry> actions = null, ProofKeySet proofKeys = null)
		{
			this.Actions = actions ?? new List<ActionEntry>();
			this.ProofKeys = proofKeys;
		}

		// Token: 0x06014FAB RID: 85931 RVA: 0x00816984 File Offset: 0x00814B84
		public bool ContainsDataTypes(DiscoveryDataTypes dataTypesToCheck)
		{
			return ((dataTypesToCheck & DiscoveryDataTypes.Actions) == DiscoveryDataTypes.None || this.Actions.Count != 0) && ((dataTypesToCheck & DiscoveryDataTypes.ProofKeys) == DiscoveryDataTypes.None || this.ProofKeys != null);
		}

		// Token: 0x06014FAC RID: 85932 RVA: 0x008169AA File Offset: 0x00814BAA
		internal void SortActions()
		{
			this.Actions.Sort(new DiscoveryData.ZoneAppSort());
		}

		// Token: 0x0200217A RID: 8570
		private class ZoneAppSort : IComparer<ActionEntry>
		{
			// Token: 0x06014FAD RID: 85933 RVA: 0x008169BC File Offset: 0x00814BBC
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
	}
}
