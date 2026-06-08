using System;
using System.ComponentModel;

namespace Microsoft.Office.Visio.Server.Model;

internal abstract class PageBase : VObject
{
	private string etag;

	private ShapeContainer shapes;

	[Category("Hierarchy")]
	public override Document OwnerDocument => (Document)base.Parent;

	[Browsable(false)]
	public ShapeContainer Shapes
	{
		get
		{
			return shapes;
		}
		internal set
		{
			shapes = value;
		}
	}

	[Browsable(false)]
	public PageProperties Properties
	{
		get
		{
			return (PageProperties)GetCoreValue(PageCore.PagePropsProperty);
		}
		set
		{
			SetCoreValue(PageCore.PagePropsProperty, value);
		}
	}

	[Browsable(false)]
	public RulerAndGrid RulerAndGrid
	{
		get
		{
			return (RulerAndGrid)GetCoreValue(PageCore.RulerAndGridProperty);
		}
		set
		{
			SetCoreValue(PageCore.RulerAndGridProperty, value);
		}
	}

	[Browsable(false)]
	public PageLayout Layout
	{
		get
		{
			return (PageLayout)GetCoreValue(PageCore.PageLayoutProperty);
		}
		set
		{
			SetCoreValue(PageCore.PageLayoutProperty, value);
		}
	}

	[Browsable(false)]
	public PrintProperties PrintProperties
	{
		get
		{
			return (PrintProperties)GetCoreValue(PageCore.PrintPropsProperty);
		}
		set
		{
			SetCoreValue(PageCore.PrintPropsProperty, value);
		}
	}

	[Browsable(false)]
	public ThemeProperties ThemeProperties
	{
		get
		{
			return (ThemeProperties)GetCoreValue(PageCore.ThemePropsProperty);
		}
		set
		{
			SetCoreValue(PageCore.ThemePropsProperty, value);
		}
	}

	internal string ETag
	{
		get
		{
			return etag;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (etag != null)
			{
				throw new InvalidOperationException();
			}
			etag = value;
		}
	}

	internal PageBase(long id, Document document)
		: base(id, null, document)
	{
		shapes = ShapeContainer.Empty;
	}

	internal PageBase(PageBase source, Document document)
		: base(source, document)
	{
		if (object.ReferenceEquals(source.Shapes, ShapeContainer.Empty))
		{
			shapes = ShapeContainer.Empty;
		}
		else
		{
			shapes = new ShapeContainer(source.Shapes);
		}
	}

	public bool TryGetShapeByName(string name, out Shape shape)
	{
		if (!string.IsNullOrEmpty(name))
		{
			if (shapes.NameTable != null && shapes.NameTable.TryGetItem(name, out shape))
			{
				return true;
			}
			int num = name.LastIndexOf(".", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				string s = name.Substring(checked(num + 1));
				if (long.TryParse(s, out var result) && shapes.IdTable.TryGetItem(result, out shape) && string.Compare(shape.Name, name, StringComparison.Ordinal) == 0)
				{
					return true;
				}
			}
		}
		shape = null;
		return false;
	}

	internal void Clear()
	{
		shapes = ShapeContainer.Empty;
	}
}
