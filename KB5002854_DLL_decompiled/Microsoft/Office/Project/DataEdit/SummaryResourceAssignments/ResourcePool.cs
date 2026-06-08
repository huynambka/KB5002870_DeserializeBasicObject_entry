using System;
using Microsoft.Office.Project.DataEdit.Calendars;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Resources;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.SummaryResourceAssignments;

internal class ResourcePool : SvrDoc
{
	public ResourcePool(Guid docGuid, ISvrDataAccess dataAccess, SvrDoc global)
		: base(docGuid, dataAccess, global)
	{
	}

	public ResourcePool()
	{
	}

	public void AttachToPool(SvrDoc svrDoc)
	{
		if (GetRscCntr() == null)
		{
			SetContainers(null, svrDoc.GetRscCntr(), svrDoc.GetCalCntr());
			GetRscCntr().doc = this;
			GetCalCntr().doc = this;
			return;
		}
		for (int i = 0; i < svrDoc.GetCalCntr().NumHelems(); i++)
		{
			CalNode node = svrDoc.GetCalCntr().GetNode(i);
			if (node.fIsBase)
			{
				CalNode calNode = (CalNode)GetCalCntr().FindProjNode(node.guid);
				if (calNode == null)
				{
					calNode = node;
					CalHelem helem = new CalHelem(calNode);
					GetCalCntr().AddElement(-1, helem);
				}
			}
		}
		for (int j = 0; j < svrDoc.GetCalCntr().NumHelems(); j++)
		{
			CalNode node2 = svrDoc.GetCalCntr().GetNode(j);
			if (!node2.fIsBase)
			{
				CalNode calNode2 = (CalNode)GetCalCntr().FindProjNode(node2.guid);
				if (calNode2 == null)
				{
					calNode2 = node2;
					CalHelem helem2 = new CalHelem(calNode2);
					GetCalCntr().AddElement(-1, helem2);
				}
			}
		}
		for (int k = 0; k < svrDoc.GetRscCntr().NumHelems(); k++)
		{
			RscNode node3 = svrDoc.GetRscCntr().GetNode(k);
			RscNode rscNode = (RscNode)GetRscCntr().FindProjNode(node3.guid);
			if (rscNode == null)
			{
				rscNode = node3;
				RscHelem helem3 = new RscHelem(rscNode);
				GetRscCntr().AddElement(-1, helem3);
			}
		}
		svrDoc.SetContainers(svrDoc.GetTaskCntr(), GetRscCntr(), GetCalCntr(), svrDoc.GetAssnCntr(), svrDoc.GetLinkCntr(), svrDoc.GetDocCntr(), svrDoc.GetEngagementContainer());
	}
}
