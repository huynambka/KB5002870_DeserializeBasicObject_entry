using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ShapeContainer : Container<Shape>
{
	internal static readonly ShapeContainer Empty = new ShapeContainer();

	internal ShapeContainer()
	{
	}

	internal ShapeContainer(ShapeContainer source)
		: base((Container<Shape>)source)
	{
	}

	internal static void CloneShapes(ShapeContainer source, PageBase page)
	{
		for (int i = 0; i < source.Count; i = checked(i + 1))
		{
			Shape item = Shape.Clone(source[i], page);
			page.Shapes.Add(item);
		}
	}

	internal override void Add(Shape shape)
	{
		if (object.ReferenceEquals(this, Empty))
		{
			throw new InvalidOperationException();
		}
		base.Add(shape);
	}
}
