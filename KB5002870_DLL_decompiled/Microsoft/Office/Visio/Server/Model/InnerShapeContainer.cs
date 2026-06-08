namespace Microsoft.Office.Visio.Server.Model;

internal sealed class InnerShapeContainer : VObjectList<Shape>, INameContext
{
	private NameLookupTable<Shape> nameTable;

	public NameLookupTable<Shape> NameTable => nameTable;

	ILookupTable INameContext.LookupTable => nameTable;

	internal InnerShapeContainer()
	{
	}

	internal InnerShapeContainer(InnerShapeContainer source)
		: base(source.Count)
	{
		if (source.nameTable != null)
		{
			nameTable = new NameLookupTable<Shape>(source.nameTable.Count);
		}
	}

	ILookupTable INameContext.EnsureLookupTable()
	{
		if (nameTable == null)
		{
			nameTable = new NameLookupTable<Shape>();
		}
		return nameTable;
	}

	internal static void CloneShapes(InnerShapeContainer source, Shape parent)
	{
		if (source == null)
		{
			return;
		}
		for (int i = 0; i < source.Count; i = checked(i + 1))
		{
			Shape shape = Shape.Clone(source[i], parent);
			parent.Shapes.Add(shape);
			parent.IdContext.EnsureLookupTable().Add(shape.ID, shape);
			if (shape.Guid != null)
			{
				parent.GuidContext.EnsureLookupTable().Add(shape.Guid, shape);
			}
		}
	}

	internal override void Add(Shape shape)
	{
		base.Add(shape);
		if (shape != null && shape.InternalName != null)
		{
			((INameContext)this).EnsureLookupTable().Add(shape.InternalName, shape);
		}
	}
}
