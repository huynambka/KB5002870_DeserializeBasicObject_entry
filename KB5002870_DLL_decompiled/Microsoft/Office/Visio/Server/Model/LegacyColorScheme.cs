using System;

namespace Microsoft.Office.Visio.Server.Model;

internal class LegacyColorScheme
{
	public const string UserCellName = "msvThemeColors";

	private readonly int ColorEntryCount = Enum.GetValues(typeof(LegacyColorItem)).Length;

	private readonly Color[] colors;

	public string Name { get; private set; }

	public int ColorCount => colors.Length;

	public LegacyColorScheme(string name, Color[] colors)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentException(null, "name");
		}
		if (colors == null)
		{
			throw new ArgumentNullException("colors");
		}
		if (colors.GetLength(0) != ColorEntryCount)
		{
			throw new ArgumentException(null, "colors");
		}
		Name = name;
		this.colors = colors;
	}

	public Color GetColor(LegacyColorItem item, Color defaultColor)
	{
		if ((int)item >= 0 && (int)item < colors.Length)
		{
			return colors[(uint)item];
		}
		return defaultColor;
	}
}
