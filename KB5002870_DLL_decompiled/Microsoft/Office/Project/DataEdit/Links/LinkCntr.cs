using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.DataEdit.Obj;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.Links;

[Serializable]
internal class LinkCntr : ProjCntr
{
	public LinkCntr(SvrDoc doc, SvrDoc global)
		: base(doc, global, LinkConst.s_rg_linkprops, 7, 234881024u)
	{
	}

	public LinkNode LoadNode(Guid guid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			ULS.SendTraceTag(1768319341u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "dataAccess is null");
			return null;
		}
		ULS.SendTraceTag(1768319342u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Node Consistency Message: Link Load. Uid={0}", guid);
		ILinkData linkData = null;
		try
		{
			linkData = dataAccess.GetDataForLink(base.doc.docGuid, guid);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1768319343u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "Node Consistency Error: Exception loading Link. Uid={0}", guid);
			ULS.SendTraceTag(1768319344u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Unexpected, "{0}", ex);
			throw;
		}
		if (linkData == null)
		{
			ULS.SendTraceTag(1768319345u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Node Consistency Error: Failed to load Link. Uid={0}", guid);
			return null;
		}
		LinkNode linkNode = new LinkNode(linkData);
		AddElement(-1, new LinkHelem(linkNode));
		linkNode.fnew = false;
		return linkNode;
	}

	public LinkNode FindLinkNode(Guid guid)
	{
		LinkNode linkNode = (LinkNode)FindProjNode(guid);
		if (linkNode == null)
		{
			linkNode = LoadNode(guid);
		}
		return linkNode;
	}

	public LinkNode GetNode(int indx)
	{
		return (LinkNode)GetHelem(indx).node;
	}

	public LinkNode GetLinkNode(Guid guid)
	{
		LinkNode result = null;
		int index = GetIndex(guid);
		if (index != -1)
		{
			result = GetNode(index);
		}
		return result;
	}

	public int SetLinkType(Guid guid, short linkType)
	{
		if (!Enum.IsDefined(typeof(DependencyType), (int)linkType))
		{
			return 134217759;
		}
		int result = 0;
		LinkNode linkNode = FindLinkNode(guid);
		if (linkNode == null)
		{
			return 134217756;
		}
		if (linkNode.linkType == linkType)
		{
			return result;
		}
		linkNode.linkType = linkType;
		SetNodeDirty(linkNode, fDirty: true);
		return result;
	}

	public int SetLinkLag(Guid guid, int lag)
	{
		int result = 0;
		LinkNode linkNode = FindLinkNode(guid);
		if (linkNode == null)
		{
			return 134217756;
		}
		if (linkNode.linkLag == lag)
		{
			return result;
		}
		linkNode.linkLag = lag;
		SetNodeDirty(linkNode, fDirty: true);
		return result;
	}

	public int SetLinkLagFormat(Guid guid, short lagFormat)
	{
		int result = 0;
		LinkNode linkNode = FindLinkNode(guid);
		if (linkNode == null)
		{
			return 134217756;
		}
		if (linkNode.linkLagFormat == lagFormat)
		{
			return result;
		}
		linkNode.linkLagFormat = lagFormat;
		SetNodeDirty(linkNode, fDirty: true);
		return result;
	}

	public int SetLinkPredecessorTaskGuid(Guid guid, Guid predecessorTaskGuid)
	{
		int result = 0;
		LinkNode linkNode = FindLinkNode(guid);
		if (linkNode == null)
		{
			return 134217756;
		}
		if (linkNode.predecessorTaskGuid == predecessorTaskGuid)
		{
			return result;
		}
		linkNode.predecessorTaskGuid = predecessorTaskGuid;
		SetNodeDirty(linkNode, fDirty: true);
		return result;
	}

	public int SetLinkSuccessorTaskGuid(Guid guid, Guid successorTaskGuid)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		LinkNode linkNode = FindLinkNode(guid);
		if (linkNode == null)
		{
			return 134217756;
		}
		if (linkNode.successorTaskGuid == successorTaskGuid)
		{
			return result;
		}
		linkNode.successorTaskGuid = successorTaskGuid;
		SetNodeDirty(linkNode, fDirty: true);
		base.doc.GetTaskCntr().SetTaskDelay(successorTaskGuid, WinConst.s_zero_duration);
		return result;
	}

	public LinkNode CreateLink(Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid)
	{
		LinkNode[] taskPredecessors = GetTaskPredecessors(successorTaskGuid);
		if (taskPredecessors != null)
		{
			for (int i = 0; i < taskPredecessors.Length; i++)
			{
				if (taskPredecessors[i].predecessorTaskGuid == predecessorTaskGuid)
				{
					return null;
				}
			}
		}
		LinkNode linkNode = new LinkNode(linkGuid, predecessorTaskGuid, successorTaskGuid);
		linkNode.SetDirtyAll(fset: true);
		return linkNode;
	}

	internal LinkNode[] GetTaskDependencies(Guid taskGuid)
	{
		LinkNode[] taskPredecessors = GetTaskPredecessors(taskGuid);
		LinkNode[] taskSuccessors = getTaskSuccessors(taskGuid);
		if (taskPredecessors == null || taskPredecessors.Length <= 0)
		{
			return taskSuccessors;
		}
		if (taskSuccessors == null || taskSuccessors.Length <= 0)
		{
			return taskPredecessors;
		}
		LinkNode[] array = new LinkNode[taskPredecessors.Length + taskSuccessors.Length];
		taskPredecessors.CopyTo(array, 0);
		taskSuccessors.CopyTo(array, taskPredecessors.Length);
		return array;
	}

	internal LinkNode[] GetTaskPredecessors(Guid taskGuid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		Guid[] linksWhereTaskIsSuccessor = dataAccess.GetLinksWhereTaskIsSuccessor(base.doc.docGuid, taskGuid);
		if (linksWhereTaskIsSuccessor == null || linksWhereTaskIsSuccessor.Length <= 0)
		{
			return null;
		}
		List<LinkNode> list = new List<LinkNode>(linksWhereTaskIsSuccessor.Length);
		for (int i = 0; i < linksWhereTaskIsSuccessor.Length; i++)
		{
			LinkNode linkNode = FindLinkNode(linksWhereTaskIsSuccessor[i]);
			if (linkNode != null)
			{
				list.Add(linkNode);
			}
		}
		return list.ToArray();
	}

	internal LinkNode[] getTaskSuccessors(Guid taskGuid)
	{
		ISvrDataAccess dataAccess = base.doc.dataAccess;
		if (dataAccess == null)
		{
			return null;
		}
		Guid[] linksWhereTaskIsPredecessor = dataAccess.GetLinksWhereTaskIsPredecessor(base.doc.docGuid, taskGuid);
		if (linksWhereTaskIsPredecessor == null || linksWhereTaskIsPredecessor.Length <= 0)
		{
			return null;
		}
		List<LinkNode> list = new List<LinkNode>(linksWhereTaskIsPredecessor.Length);
		for (int i = 0; i < linksWhereTaskIsPredecessor.Length; i++)
		{
			LinkNode linkNode = FindLinkNode(linksWhereTaskIsPredecessor[i]);
			if (linkNode != null)
			{
				list.Add(linkNode);
			}
		}
		return list.ToArray();
	}
}
