using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public interface IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	int Count { get; }

	int CountOfLoaded { get; }

	bool AreAllLoaded { get; }

	IEnumerable<TId> ElementIds { get; }

	IEnumerable<TElement> LoadedElements { get; }

	IDelayLoadedListElementAccessor<TElement, TId> GetAccessor(int index);

	IEnumerable<IDelayLoadedListElementAccessor<TElement, TId>> GetAccessors();

	int IndexOf(TId id);

	int IndexOf(TElement element);

	TId GetElementId(int index);

	TElement GetLoadedElement(int index);

	bool IsLoaded(int index);

	void SetLoaded(int index, TElement element);

	void SetElement(int index, TElement element);

	void Add(TElement element);

	void Add(TId id);

	void Insert(int index, TElement element);

	void Insert(int index, TId id);

	void RemoveAt(int index);

	void RemoveRange(int index, int count);

	IDelayLoadedList<TElement, TId> Clone();
}
