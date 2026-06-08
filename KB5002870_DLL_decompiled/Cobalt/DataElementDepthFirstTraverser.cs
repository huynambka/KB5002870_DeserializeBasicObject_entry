using System.Collections.Generic;
using System.Linq;
using Cobalt.Base.Collections;

namespace Cobalt;

public static class DataElementDepthFirstTraverser
{
	public class Position
	{
		public DataElementGraphNodeId Id { get; private set; }

		public Position(DataElementGraphNodeId id)
		{
			Id = id;
		}
	}

	public class PositionAsDataElement : Position
	{
		public DataElement DataElement { get; private set; }

		public PositionAsDataElement(DataElement dataElement)
			: base(dataElement.DataElementGraphNodeId)
		{
			DataElement = dataElement;
		}
	}

	public class PositionAsIndexNode : Position
	{
		public IndexNodeType Type { get; private set; }

		public PositionAsIndexNode(DataElementGraphNodeId id, IndexNodeType type)
			: base(id)
		{
			Type = type;
		}
	}

	public class TraverseInfo
	{
		public int UnresolvedReferences { get; set; }
	}

	public static IEnumerable<Position> Traverse(DataElementCollection dataElementCollection, StorageIndex storageIndex, DataElementGraphNodeId? root = null, TraverseInfo traverseInfo = null, bool throwIfUnresolved = false)
	{
		storageIndex = storageIndex ?? StorageIndex.Empty;
		HashSet<DataElementGraphNodeId> visitedNodes = new HashSet<DataElementGraphNodeId>();
		Stack<DataElementGraphNodeId> stack = new Stack<DataElementGraphNodeId>();
		if (root.HasValue)
		{
			stack.Push(root.Value);
		}
		else if (storageIndex.RootEdge.HasValue)
		{
			stack.Push(storageIndex.RootEdge.Value.TargetNodeId);
		}
		checked
		{
			while (stack.Count > 0)
			{
				DataElementGraphNodeId nodeId = stack.Pop();
				DataElement dataElement;
				if (storageIndex.ContainsEntriesFor(nodeId))
				{
					IndexNodeType indexNodeType = storageIndex.GetIndexNodeType(nodeId);
					List<IndexNodeEdge> values = storageIndex.GetEdgesEnumeration(nodeId).ToList();
					values.Sort((IndexNodeEdge a, IndexNodeEdge b) => a.EdgeId.CompareTo(b.EdgeId));
					yield return new PositionAsIndexNode(nodeId, indexNodeType);
					foreach (IndexNodeEdge item in values)
					{
						stack.Push(item.TargetNodeId);
					}
				}
				else if (dataElementCollection.TryGetDataElement(nodeId, out dataElement))
				{
					yield return new PositionAsDataElement(dataElement);
					foreach (DataElementGraphNodeId item2 in dataElement.References.Where((DataElementGraphNodeId x) => !visitedNodes.Contains(x)))
					{
						visitedNodes.Add(item2);
						stack.Push(item2);
					}
				}
				else
				{
					if (traverseInfo != null)
					{
						traverseInfo.UnresolvedReferences++;
					}
					if (throwIfUnresolved)
					{
						Log.WriteTag(36828355u, ComponentId.DataElementGraph, Log.Level.Error, "Data element graph node {0} not found", nodeId.Value.AsExtendedGuid);
						throw new ErrorExceptionTag(25473927u, ErrorValue.ReferencedDataElementNotFound);
					}
				}
			}
		}
	}

	public static Dictionary<DataElementGraphNodeId, int> BuildRefCounts(DataElementCollection dataElements, StorageIndex storageIndex)
	{
		Dictionary<DataElementGraphNodeId, int> dictionary = new Dictionary<DataElementGraphNodeId, int>();
		foreach (Position item in Traverse(dataElements, storageIndex))
		{
			dictionary[item.Id] = checked(dictionary.GetAddIfNot(item.Id) + 1);
		}
		return dictionary;
	}
}
