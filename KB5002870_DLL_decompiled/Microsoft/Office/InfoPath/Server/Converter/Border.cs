using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class Border : ICssComponent
{
	private Thickness _width;

	private SideValues<Color> _color;

	private SideValues<BorderStyle> _style;

	private bool _important;

	internal Thickness Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	internal SideValues<Color> Color
	{
		get
		{
			return _color;
		}
		set
		{
			_color = value;
		}
	}

	internal SideValues<BorderStyle> Style
	{
		get
		{
			return _style;
		}
		set
		{
			_style = value;
		}
	}

	internal bool Important
	{
		get
		{
			return _important;
		}
		set
		{
			_important = value;
		}
	}

	public bool Initialized
	{
		get
		{
			if (!_width.Initialized && !_style.Initialized)
			{
				return _color.Initialized;
			}
			return true;
		}
	}

	internal Border()
	{
		_width = new Thickness();
		_color = new SideValues<Color>();
		_style = new SideValues<BorderStyle>();
		_important = false;
	}

	public void Render(TextWriter writer)
	{
		if ((Color.Initialized && (!Color.AllValuesInitialized || !Color.AllValuesEqual)) || (Style.Initialized && (!Style.AllValuesInitialized || !Style.AllValuesEqual)) || (Width.Initialized && (!Width.AllValuesInitialized || !Width.AllValuesEqual)))
		{
			BorderRender(writer, "border-left", Color.LeftInitialized, Width.LeftInitialized, Style.LeftInitialized, Color.Left, Width.Left, Style.Left, Important);
			BorderRender(writer, "border-top", Color.TopInitialized, Width.TopInitialized, Style.TopInitialized, Color.Top, Width.Top, Style.Top, Important);
			BorderRender(writer, "border-right", Color.RightInitialized, Width.RightInitialized, Style.RightInitialized, Color.Right, Width.Right, Style.Right, Important);
			BorderRender(writer, "border-bottom", Color.BottomInitialized, Width.BottomInitialized, Style.BottomInitialized, Color.Bottom, Width.Bottom, Style.Bottom, Important);
		}
		else
		{
			if (!Color.Initialized && !Style.Initialized && !Width.Initialized)
			{
				return;
			}
			bool flag = false;
			writer.Write("border");
			writer.Write(":");
			if (Width.Initialized && Width.AllValuesInitialized && Width.AllValuesEqual)
			{
				Width.Render(writer);
				flag = true;
			}
			if (Style.Initialized && Style.AllValuesInitialized && Style.AllValuesEqual)
			{
				if (flag)
				{
					writer.Write(" ");
				}
				Style.Render(writer);
				flag = true;
			}
			if (Color.Initialized && Color.AllValuesInitialized && Color.AllValuesEqual)
			{
				if (flag)
				{
					writer.Write(" ");
				}
				Color.Render(writer);
				flag = true;
			}
			if (Important)
			{
				if (flag)
				{
					writer.Write(" ");
				}
				writer.Write("!important");
			}
			writer.Write(";");
		}
	}

	private static void BorderRender(TextWriter writer, string stylename, bool fcolorInit, bool fwidthInit, bool fstyleInit, Color color, Length length, BorderStyle borderStyle, bool important)
	{
		if (!fcolorInit && !fwidthInit && !fstyleInit)
		{
			return;
		}
		writer.Write(stylename);
		writer.Write(":");
		bool flag = false;
		if (fcolorInit)
		{
			color.Render(writer);
			flag = true;
		}
		if (fwidthInit)
		{
			if (flag)
			{
				writer.Write(" ");
			}
			length.Render(writer);
			flag = true;
		}
		if (fstyleInit)
		{
			if (flag)
			{
				writer.Write(" ");
			}
			borderStyle.Render(writer);
			flag = true;
		}
		if (important)
		{
			if (flag)
			{
				writer.Write(" ");
			}
			writer.Write("!important");
		}
		writer.Write(";");
	}

	public void Parse(CssScanner scanner)
	{
		ParseTrippleValue(scanner, out var width, out var style, out var color);
		if (width.Initialized)
		{
			Width.AllSides = width;
			Width.Initialized = true;
		}
		if (style.Initialized)
		{
			Style.AllSides = style;
			Style.Initialized = true;
		}
		if (color.Initialized)
		{
			Color.AllSides = color;
			Color.Initialized = true;
		}
	}

	internal void ParseBorderLeft(CssScanner scanner)
	{
		ParseTrippleValue(scanner, out var width, out var style, out var color);
		if (width.Initialized)
		{
			Width.Left = width;
			Width.Initialized = true;
		}
		if (style.Initialized)
		{
			Style.Left = style;
			Style.Initialized = true;
		}
		if (color.Initialized)
		{
			Color.Left = color;
			Color.Initialized = true;
		}
	}

	internal void ParseBorderRight(CssScanner scanner)
	{
		ParseTrippleValue(scanner, out var width, out var style, out var color);
		if (width.Initialized)
		{
			Width.Right = width;
			Width.Initialized = true;
		}
		if (style.Initialized)
		{
			Style.Right = style;
			Style.Initialized = true;
		}
		if (color.Initialized)
		{
			Color.Right = color;
			Color.Initialized = true;
		}
	}

	internal void ParseBorderTop(CssScanner scanner)
	{
		ParseTrippleValue(scanner, out var width, out var style, out var color);
		if (width.Initialized)
		{
			Width.Top = width;
			Width.Initialized = true;
		}
		if (style.Initialized)
		{
			Style.Top = style;
			Style.Initialized = true;
		}
		if (color.Initialized)
		{
			Color.Top = color;
			Color.Initialized = true;
		}
	}

	internal void ParseBorderBottom(CssScanner scanner)
	{
		ParseTrippleValue(scanner, out var width, out var style, out var color);
		if (width.Initialized)
		{
			Width.Bottom = width;
			Width.Initialized = true;
		}
		if (style.Initialized)
		{
			Style.Bottom = style;
			Style.Initialized = true;
		}
		if (color.Initialized)
		{
			Color.Bottom = color;
			Color.Initialized = true;
		}
	}

	internal static void ParseTrippleValue(CssScanner scanner, out Length width, out BorderStyle style, out Color color)
	{
		width = new Length();
		style = new BorderStyle();
		color = new Color();
		if (!CssStyle.IsEndOfRuleSet(scanner))
		{
			if (CssParserUtils.TryParse(scanner, width) && !CssStyle.IsEndOfRuleSet(scanner))
			{
				if (CssParserUtils.TryParse(scanner, style))
				{
					if (!CssStyle.IsEndOfRuleSet(scanner))
					{
						color.Parse(scanner);
					}
				}
				else if (CssParserUtils.TryParse(scanner, color) && !CssStyle.IsEndOfRuleSet(scanner))
				{
					style.Parse(scanner);
				}
			}
			else if (CssParserUtils.TryParse(scanner, style) && !CssStyle.IsEndOfRuleSet(scanner))
			{
				if (CssParserUtils.TryParse(scanner, color) && !CssStyle.IsEndOfRuleSet(scanner))
				{
					width.Parse(scanner);
				}
				else if (CssParserUtils.TryParse(scanner, width) && !CssStyle.IsEndOfRuleSet(scanner))
				{
					color.Parse(scanner);
				}
			}
			else if (CssParserUtils.TryParse(scanner, color) && !CssStyle.IsEndOfRuleSet(scanner))
			{
				if (CssParserUtils.TryParse(scanner, style) && !CssStyle.IsEndOfRuleSet(scanner))
				{
					width.Parse(scanner);
				}
				else if (CssParserUtils.TryParse(scanner, width) && !CssStyle.IsEndOfRuleSet(scanner))
				{
					style.Parse(scanner);
				}
			}
		}
		if (!width.Initialized)
		{
			width = new Length(3.0, Length.LengthType.Pixel);
		}
		if (!style.Initialized)
		{
			style = new BorderStyle(BorderStyle.StyleType.Hidden);
			width = new Length(0.0, Length.LengthType.Pixel);
		}
		CssStyle.SkipToEndOfRuleSet(scanner);
	}

	internal Border Clone()
	{
		Border border = new Border();
		border.Width = Width.Clone();
		border.Color = Color.Clone();
		border.Style = Style.Clone();
		border.Important = Important;
		return border;
	}
}
