using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Office.Project.Server.Library;

public class PartiallyOrderedSet<T> : IEnumerable<T>, IEnumerable where T : IEquatable<T>
{
	private HashSet<T> _items;

	private HashSet<T> _nonleafItems;

	private Dictionary<T, HashSet<T>> _relation;

	private Dictionary<T, HashSet<T>> _reverseRelation;

	private bool _dependentsAreReferencedEntities;

	private IEqualityComparer<T> _comparer;

	public PartiallyOrderedSet(bool dependentsAreReferencedEntities)
		: this(dependentsAreReferencedEntities, (IEqualityComparer<T>)EqualityComparer<T>.Default)
	{
	}

	public PartiallyOrderedSet(bool dependentsAreReferencedEntities, IEqualityComparer<T> comparer)
	{
		_dependentsAreReferencedEntities = dependentsAreReferencedEntities;
		_comparer = comparer;
		_items = new HashSet<T>(_comparer);
		_nonleafItems = new HashSet<T>(_comparer);
		_relation = new Dictionary<T, HashSet<T>>(_comparer);
		_reverseRelation = new Dictionary<T, HashSet<T>>(_comparer);
	}

	public void Add(T item, IEnumerable<T> dependents)
	{
		_items.Add(item);
		if (dependents == null)
		{
			return;
		}
		foreach (T dependent in dependents)
		{
			if (!_comparer.Equals(item, dependent))
			{
				_items.Add(dependent);
				if (_dependentsAreReferencedEntities)
				{
					AddToRelation(item, dependent, _relation);
					AddToRelation(dependent, item, _reverseRelation);
					_nonleafItems.Add(dependent);
				}
				else
				{
					AddToRelation(item, dependent, _reverseRelation);
					AddToRelation(dependent, item, _relation);
					_nonleafItems.Add(item);
				}
			}
		}
	}

	public IEnumerator<T> GetEnumerator()
	{
		Queue<T> leafItems = new Queue<T>(_items.Except(_nonleafItems));
		Dictionary<T, HashSet<T>> reverseRelation = new Dictionary<T, HashSet<T>>(_comparer);
		foreach (KeyValuePair<T, HashSet<T>> item2 in _reverseRelation)
		{
			T key = item2.Key;
			HashSet<T> value = item2.Value;
			HashSet<T> value2 = new HashSet<T>(value, _comparer);
			reverseRelation.Add(key, value2);
		}
		while (leafItems.Count > 0)
		{
			T item = leafItems.Dequeue();
			if (_relation.TryGetValue(item, out var dependents))
			{
				foreach (T item3 in dependents)
				{
					RemoveFromRelation(item3, item, reverseRelation);
					if (IsLeaf(item3, reverseRelation))
					{
						leafItems.Enqueue(item3);
					}
				}
			}
			yield return item;
		}
		StringBuilder messageBuilder = new StringBuilder();
		messageBuilder.AppendFormat("specified relation has circular dependencies: ");
		bool circularDependencyDetected = false;
		foreach (KeyValuePair<T, HashSet<T>> item4 in reverseRelation)
		{
			if (item4.Value.Count != 0)
			{
				circularDependencyDetected = true;
				messageBuilder.AppendFormat("{{ item {0}, unresolved reverse dependency on items: {1} }}", item4.Key, string.Join(", ", item4.Value));
			}
		}
		if (circularDependencyDetected)
		{
			string message = messageBuilder.ToString();
			throw new InvalidOperationException(message);
		}
	}

	private static bool IsLeaf(T item, Dictionary<T, HashSet<T>> reverseRelation)
	{
		bool result = false;
		if (reverseRelation.TryGetValue(item, out var value))
		{
			result = value.Count == 0;
		}
		return result;
	}

	private static void AddToRelation(T item, T dependent, Dictionary<T, HashSet<T>> relation)
	{
		if (!relation.TryGetValue(item, out var value))
		{
			value = (relation[item] = new HashSet<T>(relation.Comparer));
		}
		value.Add(dependent);
	}

	private static void RemoveFromRelation(T item, T dependent, Dictionary<T, HashSet<T>> relation)
	{
		if (relation.TryGetValue(item, out var value))
		{
			value.Remove(dependent);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
