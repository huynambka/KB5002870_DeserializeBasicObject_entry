using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class VariationStyleScheme
{
	internal static readonly int VariationStyleIndexBegin = 100;

	private List<VariationStyle> variationStyles;

	private ushort embellishment;

	public ushort Embellishment
	{
		get
		{
			return embellishment;
		}
		set
		{
			embellishment = value;
		}
	}

	public VariationStyleScheme()
	{
		variationStyles = new List<VariationStyle>();
	}

	public void AddVariationStyle(VariationStyle varStyle)
	{
		variationStyles.Add(varStyle);
	}

	public VariationStyle GetVariationStyle(int index)
	{
		if (index >= 0 && index < variationStyles.Count)
		{
			return variationStyles[index];
		}
		return null;
	}
}
