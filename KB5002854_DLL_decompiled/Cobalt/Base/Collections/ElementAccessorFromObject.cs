using System;

namespace Cobalt.Base.Collections;

public struct ElementAccessorFromObject<TElement, TId> : IDelayLoadedListElementAccessor<TElement, TId> where TElement : class, IObjectWithId<TId> where TId : IEquatable<TId>
{
	private object _element;

	private readonly Action<TElement> _setLoaded;

	public TId Id
	{
		get
		{
			if (_element is TId)
			{
				return (TId)_element;
			}
			TElement val = (TElement)_element;
			return val.Id;
		}
	}

	public TElement LoadedElement => _element as TElement;

	public ElementAccessorFromObject(object element, Action<TElement> setLoaded)
	{
		_element = element;
		_setLoaded = setLoaded;
	}

	public void SetLoaded(TElement loadedElement)
	{
		_setLoaded(loadedElement);
		_element = loadedElement;
	}
}
