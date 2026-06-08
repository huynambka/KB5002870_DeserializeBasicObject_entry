using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Deployment;

internal class ListItemMvl : ListItemLookup
{
	private string m_strMvl;

	private List<Guid> m_docIds;

	internal string Mvl => m_strMvl;

	internal List<Guid> DocIds => m_docIds;

	internal ListItemMvl(Guid webId, Guid listId, int itemId, string fieldInternalName, Guid sourceLookupListId, int sourceLookupItemId, bool isUserLookup, string mvl)
		: base(webId, listId, itemId, fieldInternalName, sourceLookupListId, sourceLookupItemId, isUserLookup, null)
	{
		m_strMvl = mvl;
	}

	internal void InitDocIds(SPFieldLookupValueCollection mvl, Dictionary<Guid, DeploymentLookupList> lookupListMap)
	{
		if (m_docIds != null)
		{
			return;
		}
		m_docIds = new List<Guid>(mvl.Count);
		foreach (SPFieldLookupValue item in mvl)
		{
			DeploymentLookupItem deploymentLookupItem = lookupListMap[base.LookupListId].Items[item.LookupId];
			if (deploymentLookupItem != null)
			{
				m_docIds.Add(deploymentLookupItem.DocId);
			}
		}
	}
}
