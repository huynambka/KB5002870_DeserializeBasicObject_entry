using System;
using System.Collections.Generic;

namespace Cobalt.Base.Collections;

public class ListInByteArray<T> : ListBase<T>
{
	private readonly ByteArray _byteArray = new ByteArray(4096);

	private readonly int _bytesPerEntry;

	private readonly Func<byte[], int, T> _readEntryFunc;

	private readonly Action<T, byte[], int> _writeEntryFunc;

	public override int Count => _byteArray.Length / _bytesPerEntry;

	public override T this[int index]
	{
		get
		{
			return _readEntryFunc(_byteArray.Array, checked(index * _bytesPerEntry));
		}
		set
		{
			_writeEntryFunc(value, _byteArray.Array, checked(index * _bytesPerEntry));
		}
	}

	public ListInByteArray(int bytesPerEntry, Func<byte[], int, T> readEntryFunc, Action<T, byte[], int> writeEntryFunc, byte[] initialGenerations = null)
	{
		_bytesPerEntry = bytesPerEntry;
		_readEntryFunc = readEntryFunc;
		_writeEntryFunc = writeEntryFunc;
		if (initialGenerations != null && initialGenerations.Length % bytesPerEntry != 0)
		{
			throw new ArgumentException("Input array is not the correct length", "initialGenerations");
		}
		_byteArray = new ByteArray(initialGenerations);
	}

	public ListInByteArray(ListInByteArray<T> copyFrom)
	{
		_bytesPerEntry = copyFrom._bytesPerEntry;
		_readEntryFunc = copyFrom._readEntryFunc;
		_writeEntryFunc = copyFrom._writeEntryFunc;
		byte[] array = new byte[copyFrom._byteArray.Length];
		Array.Copy(copyFrom._byteArray.Array, 0, array, 0, copyFrom._byteArray.Length);
		_byteArray = new ByteArray(array);
	}

	public override IEnumerator<T> GetEnumerator()
	{
		for (int i = 0; i < Count; i = checked(i + 1))
		{
			yield return this[i];
		}
	}

	public override void Add(T item)
	{
		int count = Count;
		_byteArray.Length = checked((count + 1) * _bytesPerEntry);
		this[count] = item;
	}

	public byte[] GetBytes(int index, int count)
	{
		checked
		{
			byte[] array = new byte[count * _bytesPerEntry];
			Buffer.BlockCopy(_byteArray.Array, index * _bytesPerEntry, array, 0, count * _bytesPerEntry);
			return array;
		}
	}
}
