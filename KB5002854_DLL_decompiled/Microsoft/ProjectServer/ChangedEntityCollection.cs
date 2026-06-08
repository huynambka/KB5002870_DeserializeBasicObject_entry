using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.ProjectServer;

public abstract class ChangedEntityCollection<T> : IEnumerable<T>, IEnumerable where T : ChangedEntity
{
	private List<T> elements;

	internal void Add(T element)
	{
		elements.Add(element);
	}

	internal void AddRange(IEnumerable<T> items)
	{
		elements.AddRange(items);
	}

	protected ChangedEntityCollection()
	{
		elements = new List<T>();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return elements.GetEnumerator();
	}

	public T GetById(string id)
	{
		if (Guid.TryParse(id, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	public T GetByGuid(Guid id)
	{
		return elements.First((T elem) => elem.ClientId == id);
	}
}
