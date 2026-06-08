using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace Microsoft.Office.InfoPath.Server.Util;

[ComVisible(false)]
[DebuggerDisplay("Count = {Count}")]
[Serializable]
internal class StackEx<T> : IEnumerable<T>, ICollection, IEnumerable
{
	[Serializable]
	public struct Enumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private StackEx<T> _stack;

		private int _index;

		private int _version;

		private T currentElement;

		public T Current
		{
			get
			{
				if (_index == -2)
				{
					throw new InvalidOperationException("EnumNotStarted");
				}
				if (_index == -1)
				{
					throw new InvalidOperationException("EnumEnded");
				}
				return currentElement;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_index == -2)
				{
					throw new InvalidOperationException("EnumNotStarted");
				}
				if (_index == -1)
				{
					throw new InvalidOperationException("EnumEnded");
				}
				return currentElement;
			}
		}

		internal Enumerator(StackEx<T> stack)
		{
			_stack = stack;
			_version = _stack._version;
			_index = -2;
			currentElement = default(T);
		}

		public void Dispose()
		{
			_index = -1;
		}

		public bool MoveNext()
		{
			if (_version != _stack._version)
			{
				throw new InvalidOperationException("EnumFailedVersion");
			}
			bool flag;
			if (_index == -2)
			{
				_index = _stack._size - 1;
				flag = _index >= 0;
				if (flag)
				{
					currentElement = _stack._array[_index];
				}
				return flag;
			}
			if (_index == -1)
			{
				return false;
			}
			flag = --_index >= 0;
			if (flag)
			{
				currentElement = _stack._array[_index];
				return flag;
			}
			currentElement = default(T);
			return flag;
		}

		void IEnumerator.Reset()
		{
			if (_version != _stack._version)
			{
				throw new InvalidOperationException("EnumFailedVersion");
			}
			_index = -2;
			currentElement = default(T);
		}
	}

	[Serializable]
	public struct ReverseEnumerator : IEnumerator<T>, IDisposable, IEnumerator
	{
		private StackEx<T> _stack;

		private int _index;

		private int _version;

		private T currentElement;

		public T Current
		{
			get
			{
				if (_index == -2)
				{
					throw new InvalidOperationException("EnumNotStarted");
				}
				if (_index == -1)
				{
					throw new InvalidOperationException("EnumEnded");
				}
				return currentElement;
			}
		}

		object IEnumerator.Current
		{
			get
			{
				if (_index == -2)
				{
					throw new InvalidOperationException("EnumNotStarted");
				}
				if (_index == -1)
				{
					throw new InvalidOperationException("EnumEnded");
				}
				return currentElement;
			}
		}

		internal ReverseEnumerator(StackEx<T> stack)
		{
			_stack = stack;
			_version = _stack._version;
			_index = -2;
			currentElement = default(T);
		}

		public void Dispose()
		{
			_index = -1;
		}

		public bool MoveNext()
		{
			if (_version != _stack._version)
			{
				throw new InvalidOperationException("EnumFailedVersion");
			}
			bool flag;
			if (_index == -2)
			{
				_index = 0;
				flag = _index < _stack._size;
				if (flag)
				{
					currentElement = _stack._array[_index];
				}
				return flag;
			}
			if (_index == -1)
			{
				return false;
			}
			flag = ++_index < _stack._size;
			if (flag)
			{
				currentElement = _stack._array[_index];
				return flag;
			}
			_index = -1;
			currentElement = default(T);
			return flag;
		}

		void IEnumerator.Reset()
		{
			if (_version != _stack._version)
			{
				throw new InvalidOperationException("EnumFailedVersion");
			}
			_index = -2;
			currentElement = default(T);
		}
	}

	private const int _defaultCapacity = 4;

	private T[] _array;

	private static T[] _emptyArray = new T[0];

	private int _size;

	[NonSerialized]
	private object _syncRoot;

	private int _version;

	public int Count => _size;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot
	{
		get
		{
			if (_syncRoot == null)
			{
				Interlocked.CompareExchange(ref _syncRoot, new object(), null);
			}
			return _syncRoot;
		}
	}

	public T this[int index]
	{
		get
		{
			if (index >= _size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return _array[index];
		}
	}

	public StackEx()
	{
		_array = _emptyArray;
		_size = 0;
		_version = 0;
	}

	public StackEx(IEnumerable<T> collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (collection is ICollection<T> { Count: var count } collection2)
		{
			_array = new T[count];
			collection2.CopyTo(_array, 0);
			_size = count;
			return;
		}
		_size = 0;
		_array = new T[4];
		foreach (T item in collection)
		{
			Push(item);
		}
	}

	public StackEx(StackEx<T> other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		_size = other._size;
		_array = new T[_size];
		Array.Copy(other._array, 0, _array, 0, _size);
		_version = 0;
	}

	public void Add(T item)
	{
		if (_size == _array.Length)
		{
			T[] array = new T[(_array.Length == 0) ? 4 : (2 * _array.Length)];
			Array.Copy(_array, 0, array, 1, _size);
			_array = array;
		}
		else
		{
			Array.Copy(_array, 0, _array, 1, _size);
		}
		_array[0] = item;
		_size++;
		_version++;
	}

	public StackEx(int capacity)
	{
		if (capacity < 0)
		{
			throw new ArgumentException("ArgumentOutOfRange_NeedNonNegNum");
		}
		_array = new T[capacity];
		_size = 0;
		_version = 0;
	}

	public void Clear()
	{
		Array.Clear(_array, 0, _size);
		_size = 0;
		_version++;
	}

	public bool Contains(T item)
	{
		int size = _size;
		EqualityComparer<T> equalityComparer = EqualityComparer<T>.Default;
		while (size-- > 0)
		{
			if (item == null)
			{
				if (_array[size] == null)
				{
					return true;
				}
			}
			else if (_array[size] != null && equalityComparer.Equals(_array[size], item))
			{
				return true;
			}
		}
		return false;
	}

	public void CopyTo(T[] array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (arrayIndex < 0 || arrayIndex > array.Length)
		{
			throw new ArgumentException("ArgumentOutOfRange_NeedNonNegNum");
		}
		if (array.Length - arrayIndex < _size)
		{
			throw new ArgumentException("InvalidOffLen");
		}
		Array.Copy(_array, 0, array, arrayIndex, _size);
		Array.Reverse(array, arrayIndex, _size);
	}

	void ICollection.CopyTo(Array array, int arrayIndex)
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		if (array.Rank != 1)
		{
			throw new ArgumentException("Argument_RankMultiDimNotSupported");
		}
		if (array.GetLowerBound(0) != 0)
		{
			throw new ArgumentException("Argument_NonZeroLowerBound");
		}
		if (arrayIndex < 0 || arrayIndex > array.Length)
		{
			throw new ArgumentException("ArgumentOutOfRange_NeedNonNegNum");
		}
		if (array.Length - arrayIndex < _size)
		{
			throw new ArgumentException("InvalidOffLen");
		}
		try
		{
			Array.Copy(_array, 0, array, arrayIndex, _size);
			Array.Reverse(array, arrayIndex, _size);
		}
		catch (ArrayTypeMismatchException)
		{
			throw new ArgumentException("InvalidArrayType");
		}
	}

	public override bool Equals(object otherObj)
	{
		if (!(otherObj is StackEx<T> stackEx) || _size != stackEx._size)
		{
			return false;
		}
		for (int i = 0; i < _size; i++)
		{
			ref readonly T reference = ref _array[i];
			object obj = stackEx._array[i];
			if (!reference.Equals(obj))
			{
				return false;
			}
		}
		return true;
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	public override int GetHashCode()
	{
		int num = 352654597;
		for (int i = 0; i < _size; i++)
		{
			num += _array[i].GetHashCode() * 13;
		}
		return num;
	}

	public T Peek()
	{
		if (_size == 0)
		{
			throw new InvalidOperationException("EmptyStack");
		}
		return _array[_size - 1];
	}

	public T Pop()
	{
		if (_size == 0)
		{
			throw new InvalidOperationException("EmptyStack");
		}
		_version++;
		T result = _array[--_size];
		_array[_size] = default(T);
		return result;
	}

	public void Push(T item)
	{
		if (_size == _array.Length)
		{
			T[] array = new T[(_array.Length == 0) ? 4 : (2 * _array.Length)];
			Array.Copy(_array, 0, array, 0, _size);
			_array = array;
		}
		_array[_size++] = item;
		_version++;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		return new Enumerator(this);
	}

	public IEnumerator<T> GetReverseEnumerator()
	{
		return new ReverseEnumerator(this);
	}

	public T[] ToArray()
	{
		T[] array = new T[_size];
		for (int i = 0; i < _size; i++)
		{
			array[i] = _array[_size - i - 1];
		}
		return array;
	}

	public void TrimExcess()
	{
		int num = (int)((double)_array.Length * 0.9);
		if (_size < num)
		{
			T[] array = new T[_size];
			Array.Copy(_array, 0, array, 0, _size);
			_array = array;
			_version++;
		}
	}
}
