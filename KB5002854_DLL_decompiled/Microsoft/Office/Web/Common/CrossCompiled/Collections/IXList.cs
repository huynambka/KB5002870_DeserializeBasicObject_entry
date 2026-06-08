namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public interface IXList<T>
{
	int Length { get; }

	T this[int index] { get; }

	bool Any(XListCallback<T> predicate);

	T Last();

	IXList<T> ShallowClone();

	bool Contains(T desiredValue, Comparer<T> comparer);

	T GetItemAt(int index);

	void Insert(int index, T item);

	void InsertRange(int index, IXList<T> list);

	void DeleteAt(int index);

	void Add(T item);

	void ForEach(XListCallback<T> callback);

	bool AreEqual(IXList<T> other, Comparer<T> comparer);

	T[] ToArray();

	IXHashSet<T> ToHashSet();

	void Reverse();

	void Clear();

	string LogString(string delimiter = " ");
}
