using System;
using System.Collections;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public abstract class ItemManagedStack : ICloneable
{
	public abstract object Clone();
}
public class ItemManagedStack<T> : ItemManagedStack, IEnumerable<T>, IEnumerable where T : StackItem<T>
{
	private StackItem<T> _top;

	public T Top => (T)_top;

	public ItemManagedStack<T> CloneStack()
	{
		ItemManagedStack<T> itemManagedStack = new ItemManagedStack<T>();
		Stack<T> stack = new Stack<T>(this);
		while (stack.Count > 0)
		{
			T val = stack.Pop();
			val.Clone(itemManagedStack);
		}
		return itemManagedStack;
	}

	public override object Clone()
	{
		return CloneStack();
	}

	public IEnumerator<T> GetEnumerator()
	{
		for (StackItem<T> item = _top; item != null; item = item.Previous)
		{
			yield return (T)item;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal StackItem<T> Push(StackItem<T> newTop)
	{
		StackItem<T> top = _top;
		_top = newTop;
		return top;
	}

	internal void Pop(StackItem<T> currentTop, StackItem<T> previousTop)
	{
		if (!object.ReferenceEquals(_top, currentTop))
		{
			throw new InvalidOperationException($"Nesting failure of {GetType().FullName}");
		}
		_top = previousTop;
	}
}
