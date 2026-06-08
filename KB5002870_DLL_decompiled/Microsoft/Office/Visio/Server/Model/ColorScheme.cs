using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ColorScheme
{
	public static ColorItem FallBackColorItem = ColorItem.Accent1;

	internal static int CustomColorSchemeIndex = 65535;

	private readonly int ColorEntryCount = Enum.GetValues(typeof(ColorItem)).Length;

	private List<VariationColorScheme> variationColorSchemes;

	private string name;

	private Color[] colors;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public int ColorCount => colors.Length;

	public ColorScheme()
	{
		colors = new Color[ColorEntryCount];
		variationColorSchemes = null;
	}

	public ColorScheme(string name, Color[] colors)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(null, "name");
		}
		if (colors == null)
		{
			throw new ArgumentNullException("colors");
		}
		if (colors.Length != ColorEntryCount)
		{
			throw new ArgumentException(null, "colors");
		}
		this.name = name;
		this.colors = colors;
		variationColorSchemes = null;
	}

	public void SetColor(ColorItem item, Color color)
	{
		if ((int)item >= 0 && (int)item < colors.Length)
		{
			colors[(uint)item] = color;
		}
	}

	public Color GetColor(ColorItem item, Color defaultColor)
	{
		if ((int)item >= 0 && (int)item < colors.Length)
		{
			return colors[(uint)item];
		}
		return defaultColor;
	}

	public Color GetColor(ColorItem item, ColorItem defaultColorItem)
	{
		if ((int)item >= 0 && (int)item < colors.Length)
		{
			return colors[(uint)item];
		}
		return colors[(uint)defaultColorItem];
	}

	public void InitializeVariationColorSchemes()
	{
		variationColorSchemes = new List<VariationColorScheme>();
	}

	public void AddVariationColorScheme(VariationColorScheme varClrScheme)
	{
		if (variationColorSchemes != null)
		{
			variationColorSchemes.Add(varClrScheme);
		}
	}

	public VariationColorScheme GetVariationColorScheme(int index)
	{
		if (variationColorSchemes != null && index >= 0 && index < variationColorSchemes.Count)
		{
			return variationColorSchemes[index];
		}
		return null;
	}
}
