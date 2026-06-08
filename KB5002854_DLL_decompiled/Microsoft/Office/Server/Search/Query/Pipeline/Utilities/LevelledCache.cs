using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

internal class LevelledCache<TPayload> where TPayload : class
{
	private class Node
	{
		public Guid LocalId;

		public Node Parent;

		public ConcurrentDictionary<Guid, Node> Children;

		public TPayload Payload { get; set; }

		public Node(Guid localId, bool withChildren)
		{
			LocalId = localId;
			Parent = null;
			Payload = null;
			if (withChildren)
			{
				Children = new ConcurrentDictionary<Guid, Node>();
			}
			else
			{
				Children = null;
			}
		}

		public Node GetChild(Guid childId)
		{
			if (Children == null)
			{
				return null;
			}
			if (Children.TryGetValue(childId, out var value))
			{
				return value;
			}
			return null;
		}

		public void AddChild(Node child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (Children == null)
			{
				throw new ArgumentNullException("This node does not have children", (Exception)null);
			}
			Children.AddOrUpdate(child.LocalId, child, (Guid key, Node oldValue) => child);
			child.Parent = this;
		}

		public void DelChild(Node child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (Children == null)
			{
				throw new ArgumentNullException("This node does not have children", (Exception)null);
			}
			Children.TryRemove(child.LocalId, out var value);
			if (Children.Count == 0 && Parent != null)
			{
				Parent.DelChild(this);
			}
			if (value != null)
			{
				value.Parent = null;
			}
		}

		private string ToString(int indent)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n");
			for (int i = 0; i < indent; i++)
			{
				stringBuilder.Append("    ");
			}
			stringBuilder.AppendFormat("{0}: ", LocalId);
			object value;
			if (Payload != null)
			{
				TPayload payload = Payload;
				value = payload.ToString();
			}
			else
			{
				value = "null";
			}
			stringBuilder.Append((string)value);
			if (Children != null)
			{
				foreach (KeyValuePair<Guid, Node> child in Children)
				{
					stringBuilder.Append(child.Value.ToString(indent + 1));
				}
			}
			return stringBuilder.ToString();
		}

		public override string ToString()
		{
			return ToString(0);
		}
	}

	private Node _Root;

	private readonly int _NumLevels;

	public LevelledCache(int nLevels)
	{
		_NumLevels = nLevels;
		_Root = null;
	}

	public override string ToString()
	{
		if (_Root != null)
		{
			return _Root.ToString();
		}
		return "Empty";
	}

	public bool Find(IList<Guid> localIds, out List<TPayload> payloads, out int numFoundLevels)
	{
		if (localIds.Count != _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Ids count");
		}
		uint num = 0u;
		uint num2 = 1u;
		int num3 = 1;
		Node node = _Root;
		payloads = new List<TPayload>();
		while (node != null)
		{
			payloads.Add(node.Payload);
			if (num3 >= _NumLevels)
			{
				break;
			}
			node = node.GetChild(localIds[num3]);
			num |= num2;
			num2 <<= 1;
			num3++;
		}
		numFoundLevels = payloads.Count;
		bool result = _NumLevels == payloads.Count;
		while (payloads.Count < _NumLevels)
		{
			payloads.Add(null);
		}
		return result;
	}

	public bool Find(IList<Guid> localIds, int numLevels, out TPayload payload)
	{
		if (localIds.Count < numLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Ids count");
		}
		if (numLevels > _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong number of levels");
		}
		payload = null;
		Node node = _Root;
		for (int i = 1; i < numLevels; i++)
		{
			if (node == null)
			{
				break;
			}
			node = node.GetChild(localIds[i]);
		}
		if (node == null)
		{
			return false;
		}
		payload = node.Payload;
		return true;
	}

	public void Add(IList<Guid> localIds, IList<TPayload> payloads)
	{
		if (localIds.Count != _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Ids count");
		}
		if (payloads.Count != _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Payloads count");
		}
		if (_Root == null)
		{
			Node node = new Node(localIds[0], withChildren: true);
			node.Payload = payloads[0];
			_Root = node;
		}
		Node node2 = _Root;
		for (int i = 1; i < _NumLevels; i++)
		{
			Node node3 = node2.GetChild(localIds[i]);
			if (node3 == null)
			{
				node3 = new Node(localIds[i], i < _NumLevels - 1);
				node3.Payload = payloads[i];
				node2.AddChild(node3);
			}
			node2 = node3;
		}
	}

	public bool Update(IList<Guid> localIds, int numLevels, TPayload payload)
	{
		if (localIds.Count < numLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Ids count");
		}
		if (numLevels > _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong number of levels");
		}
		Node node = _Root;
		for (int i = 1; i < numLevels; i++)
		{
			if (node == null)
			{
				break;
			}
			node = node.GetChild(localIds[i]);
		}
		if (node != null)
		{
			node.Payload = payload;
		}
		return node != null;
	}

	public bool Delete(IList<Guid> localIds, int numLevels, bool deleteChildren)
	{
		bool result = false;
		if (localIds.Count < numLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong Ids count");
		}
		if (numLevels > _NumLevels)
		{
			throw new ArgumentOutOfRangeException("Wrong number of levels");
		}
		Node node = _Root;
		for (int i = 1; i < numLevels; i++)
		{
			if (node == null)
			{
				break;
			}
			node = node.GetChild(localIds[i]);
		}
		if (node != null)
		{
			if (node.Children == null || node.Children.Count() == 0 || deleteChildren)
			{
				Node parent = node.Parent;
				if (parent != null)
				{
					parent.DelChild(node);
				}
				else
				{
					node.Payload = null;
				}
				result = true;
			}
			else
			{
				node.Payload = null;
				result = true;
			}
		}
		return result;
	}
}
