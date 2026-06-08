using System;

namespace Cobalt.Base.Collections;

public interface IByTypeDelayLoadedList<TElement, TId> : IDelayLoadedList<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	bool IsElementPresent<TElementType>() where TElementType : TElement;

	TId GetElementId<TElementType>() where TElementType : TElement;

	TElement GetLoadedElement<TElementType>() where TElementType : TElement;

	bool IsLoaded<TElementType>() where TElementType : TElement;

	void SetLoaded<TElementType>(TElementType element) where TElementType : TElement;

	void Set<TElementType>(TElementType element) where TElementType : TElement;

	bool Remove<TElementType>() where TElementType : TElement;
}
