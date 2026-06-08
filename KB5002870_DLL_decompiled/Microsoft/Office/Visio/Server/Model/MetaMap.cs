namespace Microsoft.Office.Visio.Server.Model;

internal abstract class MetaMap<T> : MetaList<T> where T : MetaObject
{
	public T this[string name] => (T)GetValue(name);

	internal MetaMap(Entry entry)
		: base(entry)
	{
	}

	public object GetValue(string name)
	{
		MetaProperty indexer = GetIndexer();
		Entry entryByName = base.ValueEntry.GetEntryByName(name);
		if (entryByName == null)
		{
			return null;
		}
		if (indexer.IsComposite)
		{
			if (entryByName.Value is ValueNode valueNode)
			{
				return MetaType.FromTypeId(valueNode.GetMetaType().TypeId).CreateObject(entryByName);
			}
			return null;
		}
		return entryByName.Value;
	}
}
