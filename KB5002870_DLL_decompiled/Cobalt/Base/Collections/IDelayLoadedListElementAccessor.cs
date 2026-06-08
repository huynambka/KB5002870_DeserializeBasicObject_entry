using System;

namespace Cobalt.Base.Collections;

public interface IDelayLoadedListElementAccessor<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	TId Id { get; }

	TElement LoadedElement { get; }

	void SetLoaded(TElement loadedElement);
}
