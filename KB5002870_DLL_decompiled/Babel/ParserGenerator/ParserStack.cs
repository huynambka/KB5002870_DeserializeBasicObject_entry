using System;

namespace Babel.ParserGenerator;

public class ParserStack<T>
{
	public T[] array = new T[1];

	public int top;

	public void Push(T value)
	{
		if (top >= array.Length)
		{
			T[] destinationArray = new T[array.Length * 2];
			Array.Copy(array, destinationArray, top);
			array = destinationArray;
		}
		array[top++] = value;
	}

	public T Pop()
	{
		return array[--top];
	}

	public T Top()
	{
		return array[top - 1];
	}

	public bool IsEmpty()
	{
		return top == 0;
	}
}
