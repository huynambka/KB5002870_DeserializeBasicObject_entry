using System;
using System.Collections.Generic;

namespace Microsoft.OData.Edm;

internal abstract class VersioningDictionary<TKey, TValue>
{
	internal sealed class EmptyVersioningDictionary : VersioningDictionary<TKey, TValue>
	{
		public EmptyVersioningDictionary(Func<TKey, TKey, int> compareFunction)
			: base(compareFunction)
		{
		}

		public override VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue)
		{
			return new OneKeyDictionary(CompareFunction, keyToSet, newValue);
		}

		public override VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove)
		{
			throw new KeyNotFoundException(keyToRemove.ToString());
		}

		public override bool TryGetValue(TKey key, out TValue value)
		{
			value = default(TValue);
			return false;
		}
	}

	internal sealed class OneKeyDictionary : VersioningDictionary<TKey, TValue>
	{
		private readonly TKey key;

		private readonly TValue value;

		public OneKeyDictionary(Func<TKey, TKey, int> compareFunction, TKey key, TValue value)
			: base(compareFunction)
		{
			this.key = key;
			this.value = value;
		}

		public override VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue)
		{
			if (CompareFunction(keyToSet, key) == 0)
			{
				return new OneKeyDictionary(CompareFunction, keyToSet, newValue);
			}
			return new TwoKeyDictionary(CompareFunction, key, value, keyToSet, newValue);
		}

		public override VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove)
		{
			if (CompareFunction(keyToRemove, key) == 0)
			{
				return new EmptyVersioningDictionary(CompareFunction);
			}
			throw new KeyNotFoundException(keyToRemove.ToString());
		}

		public override bool TryGetValue(TKey key, out TValue value)
		{
			if (CompareFunction(key, this.key) == 0)
			{
				value = this.value;
				return true;
			}
			value = default(TValue);
			return false;
		}
	}

	internal sealed class TwoKeyDictionary : VersioningDictionary<TKey, TValue>
	{
		private readonly TKey firstKey;

		private readonly TValue firstValue;

		private readonly TKey secondKey;

		private readonly TValue secondValue;

		public TwoKeyDictionary(Func<TKey, TKey, int> compareFunction, TKey firstKey, TValue firstValue, TKey secondKey, TValue secondValue)
			: base(compareFunction)
		{
			this.firstKey = firstKey;
			this.firstValue = firstValue;
			this.secondKey = secondKey;
			this.secondValue = secondValue;
		}

		public override VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue)
		{
			if (CompareFunction(keyToSet, firstKey) == 0)
			{
				return new TwoKeyDictionary(CompareFunction, keyToSet, newValue, secondKey, secondValue);
			}
			if (CompareFunction(keyToSet, secondKey) == 0)
			{
				return new TwoKeyDictionary(CompareFunction, firstKey, firstValue, keyToSet, newValue);
			}
			return new TreeDictionary(CompareFunction, firstKey, firstValue, secondKey, secondValue, keyToSet, newValue);
		}

		public override VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove)
		{
			if (CompareFunction(keyToRemove, firstKey) == 0)
			{
				return new OneKeyDictionary(CompareFunction, secondKey, secondValue);
			}
			if (CompareFunction(keyToRemove, secondKey) == 0)
			{
				return new OneKeyDictionary(CompareFunction, firstKey, firstValue);
			}
			throw new KeyNotFoundException(keyToRemove.ToString());
		}

		public override bool TryGetValue(TKey key, out TValue value)
		{
			if (CompareFunction(key, firstKey) == 0)
			{
				value = firstValue;
				return true;
			}
			if (CompareFunction(key, secondKey) == 0)
			{
				value = secondValue;
				return true;
			}
			value = default(TValue);
			return false;
		}
	}

	internal sealed class TreeDictionary : VersioningDictionary<TKey, TValue>
	{
		private const int MaxTreeHeight = 10;

		private readonly VersioningTree<TKey, TValue> tree;

		public TreeDictionary(Func<TKey, TKey, int> compareFunction, TKey firstKey, TValue firstValue, TKey secondKey, TValue secondValue, TKey thirdKey, TValue thirdValue)
			: base(compareFunction)
		{
			tree = new VersioningTree<TKey, TValue>(firstKey, firstValue, null, null).SetKeyValue(secondKey, secondValue, CompareFunction).SetKeyValue(thirdKey, thirdValue, CompareFunction);
		}

		public TreeDictionary(Func<TKey, TKey, int> compareFunction, VersioningTree<TKey, TValue> tree)
			: base(compareFunction)
		{
			this.tree = tree;
		}

		public override VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue)
		{
			if (tree.Height > 10)
			{
				return new HashTreeDictionary(CompareFunction, tree, keyToSet, newValue);
			}
			return new TreeDictionary(CompareFunction, tree.SetKeyValue(keyToSet, newValue, CompareFunction));
		}

		public override VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove)
		{
			return new TreeDictionary(CompareFunction, tree.Remove(keyToRemove, CompareFunction));
		}

		public override bool TryGetValue(TKey key, out TValue value)
		{
			if (tree == null)
			{
				value = default(TValue);
				return false;
			}
			return tree.TryGetValue(key, CompareFunction, out value);
		}
	}

	internal sealed class HashTreeDictionary : VersioningDictionary<TKey, TValue>
	{
		private const int HashSize = 17;

		private readonly VersioningTree<TKey, TValue>[] treeBuckets;

		public HashTreeDictionary(Func<TKey, TKey, int> compareFunction, VersioningTree<TKey, TValue> tree, TKey key, TValue value)
			: base(compareFunction)
		{
			treeBuckets = new VersioningTree<TKey, TValue>[17];
			SetKeyValues(tree);
			SetKeyValue(key, value);
		}

		public HashTreeDictionary(Func<TKey, TKey, int> compareFunction, VersioningTree<TKey, TValue>[] trees, TKey key, TValue value)
			: base(compareFunction)
		{
			treeBuckets = (VersioningTree<TKey, TValue>[])trees.Clone();
			SetKeyValue(key, value);
		}

		public HashTreeDictionary(Func<TKey, TKey, int> compareFunction, VersioningTree<TKey, TValue>[] trees, TKey key)
			: base(compareFunction)
		{
			treeBuckets = (VersioningTree<TKey, TValue>[])trees.Clone();
			RemoveKey(key);
		}

		public override VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue)
		{
			return new HashTreeDictionary(CompareFunction, treeBuckets, keyToSet, newValue);
		}

		public override VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove)
		{
			return new HashTreeDictionary(CompareFunction, treeBuckets, keyToRemove);
		}

		public override bool TryGetValue(TKey key, out TValue value)
		{
			VersioningTree<TKey, TValue> versioningTree = treeBuckets[GetBucket(key)];
			if (versioningTree == null)
			{
				value = default(TValue);
				return false;
			}
			return versioningTree.TryGetValue(key, CompareFunction, out value);
		}

		private void SetKeyValue(TKey keyToSet, TValue newValue)
		{
			int bucket = GetBucket(keyToSet);
			if (treeBuckets[bucket] == null)
			{
				treeBuckets[bucket] = new VersioningTree<TKey, TValue>(keyToSet, newValue, null, null);
			}
			else
			{
				treeBuckets[bucket] = treeBuckets[bucket].SetKeyValue(keyToSet, newValue, CompareFunction);
			}
		}

		private void SetKeyValues(VersioningTree<TKey, TValue> tree)
		{
			if (tree != null)
			{
				SetKeyValue(tree.Key, tree.Value);
				SetKeyValues(tree.LeftChild);
				SetKeyValues(tree.RightChild);
			}
		}

		private void RemoveKey(TKey keyToRemove)
		{
			int bucket = GetBucket(keyToRemove);
			if (treeBuckets[bucket] == null)
			{
				throw new KeyNotFoundException(keyToRemove.ToString());
			}
			treeBuckets[bucket] = treeBuckets[bucket].Remove(keyToRemove, CompareFunction);
		}

		private static int GetBucket(TKey key)
		{
			int num = key.GetHashCode();
			if (num < 0)
			{
				num = -num;
			}
			return num % 17;
		}
	}

	protected readonly Func<TKey, TKey, int> CompareFunction;

	protected VersioningDictionary(Func<TKey, TKey, int> compareFunction)
	{
		CompareFunction = compareFunction;
	}

	public static VersioningDictionary<TKey, TValue> Create(Func<TKey, TKey, int> compareFunction)
	{
		return new EmptyVersioningDictionary(compareFunction);
	}

	public abstract VersioningDictionary<TKey, TValue> Set(TKey keyToSet, TValue newValue);

	public abstract VersioningDictionary<TKey, TValue> Remove(TKey keyToRemove);

	public TValue Get(TKey key)
	{
		if (TryGetValue(key, out var value))
		{
			return value;
		}
		throw new KeyNotFoundException(key.ToString());
	}

	public abstract bool TryGetValue(TKey key, out TValue value);
}
