using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class Container<T> : VObjectList<T>, IIdContext, INameContext, IGuidContext where T : VObject
{
	private readonly LookupTable<long, T> idTable;

	private NameLookupTable<T> nameTable;

	private LookupTable<Guid, T> guidTable;

	[Browsable(false)]
	public LookupTable<long, T> IdTable => idTable;

	[Browsable(false)]
	public NameLookupTable<T> NameTable => nameTable;

	[Browsable(false)]
	public LookupTable<Guid, T> GuidTable => guidTable;

	ILookupTable INameContext.LookupTable => nameTable;

	internal Container()
	{
		idTable = new LookupTable<long, T>();
	}

	internal Container(Container<T> source)
		: base(source.Count)
	{
		idTable = new LookupTable<long, T>(source.Count);
		if (source.nameTable != null)
		{
			nameTable = new NameLookupTable<T>(source.nameTable.Count);
		}
		if (source.guidTable != null)
		{
			guidTable = new LookupTable<Guid, T>(source.guidTable.Count);
		}
	}

	ILookupTable IIdContext.EnsureLookupTable()
	{
		return idTable;
	}

	ILookupTable INameContext.EnsureLookupTable()
	{
		if (nameTable == null)
		{
			nameTable = new NameLookupTable<T>();
		}
		return nameTable;
	}

	ILookupTable IGuidContext.EnsureLookupTable()
	{
		if (guidTable == null)
		{
			guidTable = new LookupTable<Guid, T>();
		}
		return guidTable;
	}

	internal override void Add(T item)
	{
		base.Add(item);
		((ILookupTable)idTable).Add((object)item.ID, (object)item);
		if (item.InternalName != null)
		{
			((INameContext)this).EnsureLookupTable().Add(item.InternalName, item);
		}
		if (item.Guid != null)
		{
			((IGuidContext)this).EnsureLookupTable().Add(item.Guid, item);
		}
	}
}
