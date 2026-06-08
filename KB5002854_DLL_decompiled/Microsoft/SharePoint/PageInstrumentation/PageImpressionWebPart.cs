using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.PageInstrumentation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageImpressionWebPart
{
	private PageImpressionManager piMgr;

	private List<PageImpressionList> lists;

	public int PageImpressionWebPartIndex { get; protected set; }

	public string Id { get; protected set; }

	public string WebPartType { get; set; }

	public string ZoneId { get; set; }

	public string ZoneDisplayTitle { get; set; }

	public int ZoneIndex { get; set; }

	public List<PageImpressionList> Lists
	{
		get
		{
			if (lists == null)
			{
				lists = new List<PageImpressionList>();
			}
			return lists;
		}
	}

	internal PageImpressionWebPart(PageImpressionManager mgr, string webPartId, string webPartType, int webPartIndex)
	{
		piMgr = mgr;
		PageImpressionWebPartIndex = webPartIndex;
		Id = webPartId;
		WebPartType = webPartType;
	}

	public PageImpressionList AddList(Guid listId, bool trackReferenceToClickInfoMap)
	{
		PageImpressionList pageImpressionList = piMgr.CreateList(Id, listId);
		pageImpressionList.TrackReferenceMapping = trackReferenceToClickInfoMap;
		Lists.Add(pageImpressionList);
		return pageImpressionList;
	}
}
