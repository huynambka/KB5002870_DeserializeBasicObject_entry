using System;
using System.Collections;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class AdjacencyManager : IAdjacencyManager
{
	private class AdjacencyList : IEnumerable
	{
		private Hashtable _adjacencyList;

		public AdjacencyList()
		{
			_adjacencyList = new Hashtable();
		}

		public RelationshipType Relationship(Guid item)
		{
			if (_adjacencyList.ContainsKey(item))
			{
				return (RelationshipType)_adjacencyList[item];
			}
			return RelationshipType.None;
		}

		public void Add(Guid item, RelationshipType relationship)
		{
			_adjacencyList[item] = relationship;
		}

		public void Remove(Guid item)
		{
			_adjacencyList.Remove(item);
		}

		public IEnumerator GetEnumerator()
		{
			return _adjacencyList.Keys.GetEnumerator();
		}
	}

	private Hashtable _adjacencyLists;

	public AdjacencyManager()
	{
		_adjacencyLists = new Hashtable();
	}

	public void AddLink(Guid item1, Guid item2, RelationshipType relationship)
	{
		if (_adjacencyLists[item1] == null)
		{
			AdjacencyList adjacencyList = new AdjacencyList();
			adjacencyList.Add(item2, relationship);
			_adjacencyLists[item1] = adjacencyList;
		}
		else
		{
			((AdjacencyList)_adjacencyLists[item1]).Add(item2, relationship);
		}
		if (_adjacencyLists[item2] == null)
		{
			AdjacencyList adjacencyList2 = new AdjacencyList();
			adjacencyList2.Add(item1, relationship);
			_adjacencyLists[item2] = adjacencyList2;
		}
		else
		{
			((AdjacencyList)_adjacencyLists[item2]).Add(item1, relationship);
		}
	}

	public void RemoveLink(Guid item1, Guid item2)
	{
		if (_adjacencyLists[item1] != null)
		{
			((AdjacencyList)_adjacencyLists[item1]).Remove(item2);
		}
		if (_adjacencyLists[item2] != null)
		{
			((AdjacencyList)_adjacencyLists[item2]).Remove(item1);
		}
	}

	private void GetContext(ScheduleContextHelper context, System.Collections.Queue itemQueue, int level)
	{
		System.Collections.Queue queue = new System.Collections.Queue();
		if (itemQueue.Count == 0)
		{
			return;
		}
		while (itemQueue.Count > 0)
		{
			RelationshipData relationshipData = (RelationshipData)itemQueue.Dequeue();
			if (context.Contains(relationshipData.ProjectID))
			{
				continue;
			}
			RelationshipType relationshipType = relationshipData.Relationship;
			if (relationshipType == RelationshipType.CrossProject && level > 1)
			{
				relationshipType = RelationshipType.Indirect;
			}
			else if (level >= 2)
			{
				relationshipType = ((level == 2) ? RelationshipType.Shared : RelationshipType.Indirect);
			}
			context.Add(relationshipData.ProjectID, relationshipType);
			AdjacencyList adjacencyList = (AdjacencyList)_adjacencyLists[relationshipData.ProjectID];
			if (adjacencyList == null)
			{
				continue;
			}
			foreach (Guid item in adjacencyList)
			{
				if (!context.Contains(item))
				{
					queue.Enqueue(new RelationshipData(item, adjacencyList.Relationship(item)));
				}
			}
		}
		GetContext(context, queue, level + 1);
	}

	public ScheduleContext GetContext(ICollection projectIDs, Hashtable allProjectIDs)
	{
		ScheduleContext scheduleContext = new ScheduleContext();
		System.Collections.Queue queue = new System.Collections.Queue();
		Hashtable hashtable = new Hashtable();
		foreach (Guid projectID2 in projectIDs)
		{
			hashtable[projectID2] = string.Empty;
		}
		foreach (Guid projectID3 in projectIDs)
		{
			queue.Enqueue(new RelationshipData(projectID3, RelationshipType.Direct));
			ScheduleContextHelper scheduleContextHelper = new ScheduleContextHelper();
			GetContext(scheduleContextHelper, queue, 0);
			foreach (RelationshipData item in scheduleContextHelper)
			{
				if (!hashtable.ContainsKey(item.ProjectID))
				{
					scheduleContext.Add(projectID3, item.ProjectID, item.Relationship);
				}
			}
		}
		scheduleContext.FilterForProjects(allProjectIDs);
		return scheduleContext;
	}
}
