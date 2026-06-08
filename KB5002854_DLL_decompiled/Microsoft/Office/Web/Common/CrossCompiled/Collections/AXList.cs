using System.Text;

namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public abstract class AXList<T> : IXList<T>
{
	public abstract int Length { get; }

	public abstract T this[int index] { get; }

	public abstract IXList<T> ShallowClone();

	public abstract void Insert(int index, T item);

	public abstract void InsertRange(int index, IXList<T> list);

	public abstract void DeleteAt(int index);

	public abstract void Add(T item);

	public abstract T[] ToArray();

	public abstract IXHashSet<T> ToHashSet();

	public abstract void Reverse();

	public abstract void Clear();

	public bool Any(XListCallback<T> callback = null)
	{
		for (int i = 0; i < Length; i = checked(i + 1))
		{
			if (callback == null || callback(this[i]))
			{
				return true;
			}
		}
		return false;
	}

	public bool Contains(T desiredValue, Comparer<T> comparer)
	{
		bool foundMatch = false;
		ForEach(delegate(T actualValue)
		{
			if (comparer(desiredValue, actualValue))
			{
				foundMatch = true;
				return false;
			}
			return true;
		});
		return foundMatch;
	}

	public T GetItemAt(int index)
	{
		return this[index];
	}

	public T Last()
	{
		return this[checked(Length - 1)];
	}

	public void ForEach(XListCallback<T> callback)
	{
		for (int i = 0; i < Length && callback(this[i]); i = checked(i + 1))
		{
		}
	}

	public bool AreEqual(IXList<T> other, Comparer<T> comparer)
	{
		if (other == null)
		{
			return false;
		}
		if (other.Length != Length)
		{
			return false;
		}
		for (int i = 0; i < Length; i = checked(i + 1))
		{
			if (!comparer(this[i], other[i]))
			{
				return false;
			}
		}
		return true;
	}

	protected bool IsInsertionIndexInvalid(int index)
	{
		if (index >= 0)
		{
			return index > Length;
		}
		return true;
	}

	protected void FillHashSet(IXHashSet<T> outputSet)
	{
		ForEach(delegate(T entry)
		{
			outputSet.Add(entry);
			return true;
		});
	}

	public string LogString(string delimiter = " ")
	{
		bool isFirst = true;
		StringBuilder sb = new StringBuilder();
		ForEach(delegate(T item)
		{
			if (isFirst)
			{
				isFirst = false;
			}
			else
			{
				sb.Append(delimiter);
			}
			sb.Append((item == null) ? "" : item.ToString());
			return true;
		});
		return sb.ToString();
	}
}
