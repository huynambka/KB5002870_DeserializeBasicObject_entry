using System.Collections;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal sealed class EntryPoints : CollectionBase
{
	public string Id { get; set; }

	public EntryPoint this[int index] => (EntryPoint)base.List[index];

	public int Add(EntryPoint entryPoint)
	{
		return base.List.Add(entryPoint);
	}

	public int IndexOf(EntryPoint entryPoint)
	{
		return base.List.IndexOf(entryPoint);
	}

	public void Remove(EntryPoint entryPoint)
	{
		base.List.Remove(entryPoint);
	}

	public void CopyTo(EntryPoint[] entryPoints, int index)
	{
		base.List.CopyTo(entryPoints, index);
	}

	public void Insert(int index, EntryPoint value)
	{
		base.List.Insert(index, value);
	}

	public bool Contains(EntryPoint value)
	{
		return base.List.Contains(value);
	}

	public new EntryPointEnumerator GetEnumerator()
	{
		return new EntryPointEnumerator(this);
	}
}
