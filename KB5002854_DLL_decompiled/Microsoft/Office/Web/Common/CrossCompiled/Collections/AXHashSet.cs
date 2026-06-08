namespace Microsoft.Office.Web.Common.CrossCompiled.Collections;

public abstract class AXHashSet<T> : IXHashSet<T>
{
	public abstract int Count { get; protected set; }

	public abstract void Add(T val);

	public abstract void Remove(T val);

	public abstract bool Contains(T val);

	public bool ContainsAll(IXList<T> val)
	{
		if (val == null)
		{
			return true;
		}
		bool result = true;
		val.ForEach(delegate(T item)
		{
			result = Contains(item);
			return result;
		});
		return result;
	}
}
