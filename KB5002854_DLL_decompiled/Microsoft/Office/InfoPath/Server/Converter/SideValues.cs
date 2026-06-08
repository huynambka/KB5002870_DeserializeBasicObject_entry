using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class SideValues<T> : ICssComponent where T : ICssComponent, ICloneable, new()
{
	private bool _initialized;

	private T _left = default(T);

	private T _right = default(T);

	private T _top = default(T);

	private T _bottom = default(T);

	public bool Initialized
	{
		get
		{
			return _initialized;
		}
		set
		{
			_initialized = value;
		}
	}

	internal bool AllValuesInitialized
	{
		get
		{
			if (Left != null && !Left.Equals(default(T)) && Right != null && !Right.Equals(default(T)) && Top != null && !Top.Equals(default(T)) && Bottom != null)
			{
				return !Bottom.Equals(default(T));
			}
			return false;
		}
	}

	internal bool LeftInitialized
	{
		get
		{
			if (Left != null)
			{
				return Left.Initialized;
			}
			return false;
		}
	}

	internal bool RightInitialized
	{
		get
		{
			if (Right != null)
			{
				return Right.Initialized;
			}
			return false;
		}
	}

	internal bool TopInitialized
	{
		get
		{
			if (Top != null)
			{
				return Top.Initialized;
			}
			return false;
		}
	}

	internal bool BottomInitialized
	{
		get
		{
			if (Bottom != null)
			{
				return Bottom.Initialized;
			}
			return false;
		}
	}

	internal bool AllValuesEqual
	{
		get
		{
			if (AllValuesInitialized && Left.Equals(Right) && Left.Equals(Top))
			{
				return Left.Equals(Bottom);
			}
			return false;
		}
	}

	internal T Left
	{
		get
		{
			return _left;
		}
		set
		{
			_left = value;
		}
	}

	internal T Right
	{
		get
		{
			return _right;
		}
		set
		{
			_right = value;
		}
	}

	internal T Top
	{
		get
		{
			return _top;
		}
		set
		{
			_top = value;
		}
	}

	internal T Bottom
	{
		get
		{
			return _bottom;
		}
		set
		{
			_bottom = value;
		}
	}

	internal T AllSides
	{
		set
		{
			Left = value;
			Right = value;
			Top = value;
			Bottom = value;
		}
	}

	public void Render(string all, string left, string right, string top, string bottom, TextWriter writer, bool important)
	{
		if (Initialized)
		{
			if (AllValuesInitialized)
			{
				CssRenderUtils.WriteCssEntry(writer, all, this, important);
				return;
			}
			CssRenderUtils.WriteCssEntry(writer, left, Left, important);
			CssRenderUtils.WriteCssEntry(writer, right, Right, important);
			CssRenderUtils.WriteCssEntry(writer, top, Top, important);
			CssRenderUtils.WriteCssEntry(writer, bottom, Bottom, important);
		}
	}

	public void Render(TextWriter writer)
	{
		if (Left != null && Right != null && Top != null && Bottom != null)
		{
			if (!Left.Equals(Right))
			{
				Top.Render(writer);
				writer.Write(" ");
				Right.Render(writer);
				writer.Write(" ");
				Bottom.Render(writer);
				writer.Write(" ");
				Left.Render(writer);
			}
			else if (!Bottom.Equals(Top))
			{
				Top.Render(writer);
				writer.Write(" ");
				Right.Render(writer);
				writer.Write(" ");
				Bottom.Render(writer);
			}
			else if (!Top.Equals(Right))
			{
				Top.Render(writer);
				writer.Write(" ");
				Right.Render(writer);
			}
			else
			{
				Top.Render(writer);
			}
		}
		else
		{
			if (Top != null)
			{
				Top.Render(writer);
			}
			else
			{
				writer.Write("0px");
			}
			writer.Write(" ");
			if (Right != null)
			{
				Right.Render(writer);
			}
			else
			{
				writer.Write("0px");
			}
			writer.Write(" ");
			if (Bottom != null)
			{
				Bottom.Render(writer);
			}
			else
			{
				writer.Write("0px");
			}
			writer.Write(" ");
			if (Left != null)
			{
				Left.Render(writer);
			}
			else
			{
				writer.Write("0px");
			}
		}
	}

	public void Parse(CssScanner scanner)
	{
		List<T> list = new List<T>(4);
		while (list.Count <= 4 && scanner.Kind != CssScanner.LexKind.SemiColon && scanner.Kind != CssScanner.LexKind.Eof)
		{
			T item = new T();
			item.Parse(scanner);
			if (!item.Initialized)
			{
				break;
			}
			list.Add(item);
		}
		CssStyle.SkipToEndOfRuleSet(scanner);
		switch (list.Count)
		{
		case 0:
			AllSides = default(T);
			break;
		case 1:
			AllSides = list[0];
			Initialized = true;
			break;
		case 2:
			Top = list[0];
			Right = list[1];
			Bottom = list[0];
			Left = list[1];
			Initialized = true;
			break;
		case 3:
			Top = list[0];
			Right = list[1];
			Bottom = list[2];
			Left = list[1];
			Initialized = true;
			break;
		case 4:
			Top = list[0];
			Right = list[1];
			Bottom = list[2];
			Left = list[3];
			Initialized = true;
			break;
		default:
			AllSides = default(T);
			break;
		}
	}

	internal void ParseTop(CssScanner scanner)
	{
		Top = ParseComponent(scanner);
	}

	internal void ParseLeft(CssScanner scanner)
	{
		Left = ParseComponent(scanner);
	}

	internal void ParseRight(CssScanner scanner)
	{
		Right = ParseComponent(scanner);
	}

	internal void ParseBottom(CssScanner scanner)
	{
		Bottom = ParseComponent(scanner);
	}

	internal T ParseComponent(CssScanner scanner)
	{
		T result = new T();
		result.Parse(scanner);
		if (!CssStyle.IsEndOfRuleSet(scanner))
		{
			result = default(T);
		}
		else if (result.Initialized)
		{
			Initialized = true;
		}
		CssStyle.SkipToEndOfRuleSet(scanner);
		return result;
	}

	internal SideValues<T> Clone()
	{
		SideValues<T> sideValues = new SideValues<T>();
		CopyMembersTo(sideValues);
		return sideValues;
	}

	internal void CopyMembersTo(SideValues<T> copy)
	{
		if (Initialized)
		{
			if (Left != null && !Left.Equals(default(T)))
			{
				copy.Left = (T)Left.Clone();
			}
			if (Right != null && !Right.Equals(default(T)))
			{
				copy.Right = (T)Right.Clone();
			}
			if (Top != null && !Top.Equals(default(T)))
			{
				copy.Top = (T)Top.Clone();
			}
			if (Bottom != null && !Bottom.Equals(default(T)))
			{
				copy.Bottom = (T)Bottom.Clone();
			}
			copy.Initialized = true;
		}
	}
}
