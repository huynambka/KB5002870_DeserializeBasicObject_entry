using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001774 RID: 6004
	internal class ListItemMvl : ListItemLookup
	{
		// Token: 0x0600F8CA RID: 63690 RVA: 0x006117AC File Offset: 0x0060F9AC
		internal ListItemMvl(Guid webId, Guid listId, int itemId, string fieldInternalName, Guid sourceLookupListId, int sourceLookupItemId, bool isUserLookup, string mvl)
			: base(webId, listId, itemId, fieldInternalName, sourceLookupListId, sourceLookupItemId, isUserLookup, null)
		{
			this.m_strMvl = mvl;
		}

		// Token: 0x17004CE3 RID: 19683
		// (get) Token: 0x0600F8CB RID: 63691 RVA: 0x006117D3 File Offset: 0x0060F9D3
		internal string Mvl
		{
			get
			{
				return this.m_strMvl;
			}
		}

		// Token: 0x0600F8CC RID: 63692 RVA: 0x006117DC File Offset: 0x0060F9DC
		internal void InitDocIds(SPFieldLookupValueCollection mvl, Dictionary<Guid, DeploymentLookupList> lookupListMap)
		{
			if (this.m_docIds != null)
			{
				return;
			}
			this.m_docIds = new List<Guid>(mvl.Count);
			foreach (SPFieldLookupValue spfieldLookupValue in mvl)
			{
				DeploymentLookupItem deploymentLookupItem = lookupListMap[base.LookupListId].Items[spfieldLookupValue.LookupId];
				if (deploymentLookupItem != null)
				{
					this.m_docIds.Add(deploymentLookupItem.DocId);
				}
			}
		}

		// Token: 0x17004CE4 RID: 19684
		// (get) Token: 0x0600F8CD RID: 63693 RVA: 0x00611870 File Offset: 0x0060FA70
		internal List<Guid> DocIds
		{
			get
			{
				return this.m_docIds;
			}
		}

		// Token: 0x04009A5C RID: 39516
		private string m_strMvl;

		// Token: 0x04009A5D RID: 39517
		private List<Guid> m_docIds;
	}
}
