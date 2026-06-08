using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal class VersioningTree<TKey, TValue>
{
	public readonly TKey Key;

	public readonly TValue Value;

	public readonly int Height;

	public readonly VersioningTree<TKey, TValue> LeftChild;

	public readonly VersioningTree<TKey, TValue> RightChild;

	public VersioningTree(TKey key, TValue value, VersioningTree<TKey, TValue> leftChild, VersioningTree<TKey, TValue> rightChild)
	{
		Key = key;
		Value = value;
		Height = Max(GetHeight(leftChild), GetHeight(rightChild)) + 1;
		LeftChild = leftChild;
		RightChild = rightChild;
	}

	public TValue GetValue(TKey key, Func<TKey, TKey, int> compareFunction)
	{
		if (TryGetValue(key, compareFunction, out var value))
		{
			return value;
		}
		throw new KeyNotFoundException(key.ToString());
	}

	public bool TryGetValue(TKey key, Func<TKey, TKey, int> compareFunction, out TValue value)
	{
		VersioningTree<TKey, TValue> versioningTree = this;
		while (versioningTree != null)
		{
			int num = compareFunction(key, versioningTree.Key);
			if (num == 0)
			{
				value = versioningTree.Value;
				return true;
			}
			versioningTree = ((num < 0) ? (versioningTree = versioningTree.LeftChild) : versioningTree.RightChild);
		}
		value = default(TValue);
		return false;
	}

	public VersioningTree<TKey, TValue> SetKeyValue(TKey key, TValue value, Func<TKey, TKey, int> compareFunction)
	{
		VersioningTree<TKey, TValue> leftChild = LeftChild;
		VersioningTree<TKey, TValue> rightChild = RightChild;
		int num = compareFunction(key, Key);
		if (num < 0)
		{
			if (GetHeight(leftChild) > GetHeight(rightChild))
			{
				int num2 = compareFunction(key, leftChild.Key);
				VersioningTree<TKey, TValue> leftChild2 = ((num2 < 0) ? SetKeyValue(leftChild.LeftChild, key, value, compareFunction) : leftChild.LeftChild);
				VersioningTree<TKey, TValue> rightChild2 = new VersioningTree<TKey, TValue>(Key, Value, (num2 > 0) ? SetKeyValue(leftChild.RightChild, key, value, compareFunction) : leftChild.RightChild, rightChild);
				return new VersioningTree<TKey, TValue>((num2 == 0) ? key : leftChild.Key, (num2 == 0) ? value : leftChild.Value, leftChild2, rightChild2);
			}
			return new VersioningTree<TKey, TValue>(Key, Value, SetKeyValue(leftChild, key, value, compareFunction), rightChild);
		}
		if (num == 0)
		{
			return new VersioningTree<TKey, TValue>(key, value, leftChild, rightChild);
		}
		if (GetHeight(leftChild) < GetHeight(rightChild))
		{
			int num3 = compareFunction(key, rightChild.Key);
			VersioningTree<TKey, TValue> leftChild3 = new VersioningTree<TKey, TValue>(Key, Value, leftChild, (num3 < 0) ? SetKeyValue(rightChild.LeftChild, key, value, compareFunction) : rightChild.LeftChild);
			VersioningTree<TKey, TValue> rightChild3 = ((num3 > 0) ? SetKeyValue(rightChild.RightChild, key, value, compareFunction) : rightChild.RightChild);
			return new VersioningTree<TKey, TValue>((num3 == 0) ? key : rightChild.Key, (num3 == 0) ? value : rightChild.Value, leftChild3, rightChild3);
		}
		return new VersioningTree<TKey, TValue>(Key, Value, leftChild, SetKeyValue(rightChild, key, value, compareFunction));
	}

	public VersioningTree<TKey, TValue> Remove(TKey key, Func<TKey, TKey, int> compareFunction)
	{
		int num = compareFunction(key, Key);
		if (num < 0)
		{
			if (LeftChild == null)
			{
				throw new KeyNotFoundException(key.ToString());
			}
			return new VersioningTree<TKey, TValue>(Key, Value, LeftChild.Remove(key, compareFunction), RightChild);
		}
		if (num == 0)
		{
			if (LeftChild == null)
			{
				return RightChild;
			}
			if (RightChild == null)
			{
				return LeftChild;
			}
			if (LeftChild.Height < RightChild.Height)
			{
				return LeftChild.MakeRightmost(RightChild);
			}
			return RightChild.MakeLeftmost(LeftChild);
		}
		if (RightChild == null)
		{
			throw new KeyNotFoundException(key.ToString());
		}
		return new VersioningTree<TKey, TValue>(Key, Value, LeftChild, RightChild.Remove(key, compareFunction));
	}

	private static VersioningTree<TKey, TValue> SetKeyValue(VersioningTree<TKey, TValue> me, TKey key, TValue value, Func<TKey, TKey, int> compareFunction)
	{
		if (me == null)
		{
			return new VersioningTree<TKey, TValue>(key, value, null, null);
		}
		return me.SetKeyValue(key, value, compareFunction);
	}

	private static int GetHeight(VersioningTree<TKey, TValue> tree)
	{
		return tree?.Height ?? 0;
	}

	private static int Max(int x, int y)
	{
		if (x <= y)
		{
			return y;
		}
		return x;
	}

	private VersioningTree<TKey, TValue> MakeLeftmost(VersioningTree<TKey, TValue> leftmost)
	{
		if (LeftChild == null)
		{
			return new VersioningTree<TKey, TValue>(Key, Value, leftmost, RightChild);
		}
		return new VersioningTree<TKey, TValue>(Key, Value, LeftChild.MakeLeftmost(leftmost), RightChild);
	}

	private VersioningTree<TKey, TValue> MakeRightmost(VersioningTree<TKey, TValue> rightmost)
	{
		if (RightChild == null)
		{
			return new VersioningTree<TKey, TValue>(Key, Value, LeftChild, rightmost);
		}
		return new VersioningTree<TKey, TValue>(Key, Value, LeftChild, RightChild.MakeRightmost(rightmost));
	}
}
