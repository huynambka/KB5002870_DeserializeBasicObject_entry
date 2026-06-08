namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public interface IXHashSet<T>
{
	int Count { get; }

	void Add(T val);

	void Remove(T val);

	bool Contains(T val);

	bool ContainsAll(IXList<T> val);
}
