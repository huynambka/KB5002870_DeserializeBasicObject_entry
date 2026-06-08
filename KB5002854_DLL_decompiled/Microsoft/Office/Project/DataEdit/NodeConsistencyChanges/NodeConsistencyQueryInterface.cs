using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyQueryInterface : INodeConsistencyQueryInterface
{
	private ISvrDocEdit docEdit;

	private ISvrDataAccess dataAccess;

	private Guid projUid;

	internal NodeConsistencyQueryInterface(Guid projUid, ISvrDocEdit docEdit, ISvrDataAccess dataAccess)
	{
		this.docEdit = docEdit;
		this.dataAccess = dataAccess;
		this.projUid = projUid;
	}

	public object GetValue(int entityType, Guid entityKey, uint propertyId)
	{
		switch (entityType)
		{
		case 1:
		{
			ITaskData dataForTask = docEdit.GetDataForTask(entityKey);
			if (dataForTask != null)
			{
				return NodeConsistencyChanges.GetTaskPropertyValue(dataForTask, propertyId);
			}
			break;
		}
		case 2:
		{
			IRscData dataForResource = docEdit.GetDataForResource(entityKey);
			if (dataForResource != null)
			{
				return NodeConsistencyChanges.GetResourcePropertyValue(dataForResource, propertyId);
			}
			break;
		}
		case 3:
		{
			IAssnData dataForAssignment = docEdit.GetDataForAssignment(entityKey);
			if (dataForAssignment != null)
			{
				return NodeConsistencyChanges.GetAssignmentPropertyValue(dataForAssignment, propertyId);
			}
			break;
		}
		}
		return null;
	}

	public IEnumerable<LinkData> GetAllLinksOnTask(Guid taskUid)
	{
		return (from data in dataAccess.GetLinksWhereTaskIsSuccessor(projUid, taskUid)?.Select((Guid g) => docEdit.GetDataForLink(g))
			where data != null
			select new LinkData
			{
				Uid = data.linkGuid,
				Type = data.linkType,
				Lag = data.linkLag,
				LagFormat = data.linkLagFormat,
				PredTaskUid = data.predecessorTaskGuid,
				SuccTaskUid = data.successorTaskGuid
			}).ToList();
	}

	public IEnumerable<Guid> GetAllAssnForTask(Guid taskUid)
	{
		return dataAccess.GetAllAssnForTask(projUid, taskUid);
	}
}
