using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Cobalt.Base.Collections;

public class StackWithFastContains<TElement, TTag> : IEnumerable<TElement>, IEnumerable
{
	private readonly Func<TElement, TTag> _tagFromElement;

	private readonly Stack<TElement> _stack = new Stack<TElement>();

	private readonly Dictionary<TTag, int> _dictionary;

	private int _nullTaggItems;

	public int Count => _stack.Count;

	public StackWithFastContains(Func<TElement, TTag> tagFromElement)
	{
		_tagFromElement = tagFromElement;
		if (_tagFromElement != null)
		{
			_dictionary = new Dictionary<TTag, int>();
		}
	}

	public StackWithFastContains(StackWithFastContains<TElement, TTag> from)
	{
		_tagFromElement = from._tagFromElement;
		_stack = new Stack<TElement>(from._stack);
		_dictionary = _dictionary.ToDictionary((KeyValuePair<TTag, int> kv) => kv.Key, (KeyValuePair<TTag, int> kv) => kv.Value);
	}

	public void Push(TElement element)
	{
		_stack.Push(element);
		if (_dictionary == null)
		{
			return;
		}
		TTag val = _tagFromElement(element);
		checked
		{
			if (val != null)
			{
				if (_dictionary.TryGetValue(val, out var value))
				{
					_dictionary[val] = value + 1;
				}
				else
				{
					_dictionary[val] = 1;
				}
			}
			else
			{
				_nullTaggItems++;
			}
		}
	}

	public TElement Pop()
	{
		TElement val = _stack.Pop();
		checked
		{
			if (_dictionary != null)
			{
				TTag val2 = _tagFromElement(val);
				if (val2 != null)
				{
					int num = _dictionary[val2];
					if (num <= 1)
					{
						_dictionary.Remove(val2);
					}
					else
					{
						_dictionary[val2] = num - 1;
					}
				}
				else
				{
					_nullTaggItems--;
				}
			}
			return val;
		}
	}

	public TElement Peek()
	{
		return _stack.Peek();
	}

	public bool ContainsTag(TTag tag)
	{
		if (_dictionary != null)
		{
			return _dictionary.ContainsKey(tag);
		}
		return false;
	}

	public void Clear()
	{
		_stack.Clear();
		if (_dictionary != null)
		{
			_dictionary.Clear();
		}
	}

	public IEnumerator<TElement> GetEnumerator()
	{
		return _stack.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return _stack.GetEnumerator();
	}
}
