using System;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class VariationColorScheme
{
	internal static readonly byte VariationColorIndexBegin = 100;

	internal static readonly byte VariationColor2IndexBegin = 200;

	private readonly int ColorEntryCount = 7;

	private Color[] colors;

	private bool isMonotone;

	public bool IsMonotone
	{
		get
		{
			return isMonotone;
		}
		set
		{
			isMonotone = value;
		}
	}

	public VariationColorScheme()
	{
		colors = new Color[ColorEntryCount];
		isMonotone = false;
	}

	public void SetColor(int index, Color color)
	{
		if (index < 0 && index >= colors.Length)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		colors[index] = color;
	}

	public bool TryGetColor(int index, out Color color)
	{
		color = Color.Empty;
		if (index >= 0 && index < colors.Length)
		{
			color = colors[index];
			return true;
		}
		return false;
	}
}
