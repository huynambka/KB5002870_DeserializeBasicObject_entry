using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA.ProjectDetailPagesCore;

internal class PDPTitleRetriever
{
	private readonly SPList PDPList;

	private SPListItemCollection pdpListItems;

	private Dictionary<Guid, string> previouslyAccessedPDPs = new Dictionary<Guid, string>();

	public static PDPTitleRetriever GetInstance(SPList pdpList)
	{
		return new PDPTitleRetriever(pdpList);
	}

	protected PDPTitleRetriever(SPList pdpList)
	{
		PDPList = pdpList;
		if (PDPList != null)
		{
			pdpListItems = PDPList.Items;
		}
	}

	public string GetDisplayName(Guid pdpUniqueId)
	{
		string text = null;
		if (previouslyAccessedPDPs.ContainsKey(pdpUniqueId))
		{
			text = previouslyAccessedPDPs[pdpUniqueId];
		}
		else
		{
			PDPListItem instance = PDPListItem.GetInstance(pdpListItems, pdpUniqueId);
			if (instance != null)
			{
				text = instance.DisplayName;
			}
			previouslyAccessedPDPs.Add(pdpUniqueId, text);
		}
		return text;
	}
}
