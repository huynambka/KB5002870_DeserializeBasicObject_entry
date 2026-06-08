using System;
using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ColorTable
{
	public const int EmptyColorIndex = 255;

	private readonly List<Color> colors;

	private static ColorTable defaultTable = CreateDefaultColorTable();

	public static ColorTable Default => defaultTable;

	public int Count => colors.Count;

	public Color this[int index] => colors[index];

	private ColorTable()
	{
		colors = new List<Color>();
	}

	private ColorTable(ColorTable source)
	{
		colors = new List<Color>(source.colors);
	}

	public static ColorTable Create()
	{
		return new ColorTable(defaultTable);
	}

	public Color GetColor(int index, Color defaultColor)
	{
		if (index >= 0 && index < colors.Count)
		{
			return colors[index];
		}
		return defaultColor;
	}

	public void SetColor(int index, Color color)
	{
		if (index < colors.Count)
		{
			colors[index] = color;
			return;
		}
		if (index == colors.Count)
		{
			colors.Add(color);
			return;
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public int[] ToArray()
	{
		int[] array = new int[Count];
		for (int i = 0; i < Count; i = checked(i + 1))
		{
			array[i] = colors[i].ToInt32();
		}
		return array;
	}

	private static ColorTable CreateDefaultColorTable()
	{
		ColorTable colorTable = new ColorTable();
		colorTable.SetColor(0, Color.FromRgb(0));
		colorTable.SetColor(1, Color.FromRgb(16777215));
		colorTable.SetColor(2, Color.FromRgb(16711680));
		colorTable.SetColor(3, Color.FromRgb(65280));
		colorTable.SetColor(4, Color.FromRgb(255));
		colorTable.SetColor(5, Color.FromRgb(16776960));
		colorTable.SetColor(6, Color.FromRgb(16711935));
		colorTable.SetColor(7, Color.FromRgb(65535));
		colorTable.SetColor(8, Color.FromRgb(8388608));
		colorTable.SetColor(9, Color.FromRgb(32768));
		colorTable.SetColor(10, Color.FromRgb(128));
		colorTable.SetColor(11, Color.FromRgb(8421376));
		colorTable.SetColor(12, Color.FromRgb(8388736));
		colorTable.SetColor(13, Color.FromRgb(32896));
		colorTable.SetColor(14, Color.FromRgb(12632256));
		colorTable.SetColor(15, Color.FromRgb(15132390));
		colorTable.SetColor(16, Color.FromRgb(13487565));
		colorTable.SetColor(17, Color.FromRgb(11776947));
		colorTable.SetColor(18, Color.FromRgb(10132122));
		colorTable.SetColor(19, Color.FromRgb(8421504));
		colorTable.SetColor(20, Color.FromRgb(6710886));
		colorTable.SetColor(21, Color.FromRgb(5066061));
		colorTable.SetColor(22, Color.FromRgb(3355443));
		colorTable.SetColor(23, Color.FromRgb(1710618));
		return colorTable;
	}
}
