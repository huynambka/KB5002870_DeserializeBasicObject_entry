using System.Collections.Generic;

namespace Microsoft.Office.Visio.Server.Model;

internal sealed class ThemeScheme
{
	public static ushort DefaultEmbellishment = 2;

	private List<VariationStyleScheme> variationStyleSchemes;

	private int embellishment;

	private int multiformat;

	public int Embellishment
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

	public int Multiformat
	{
		get
		{
			return multiformat;
		}
		set
		{
			multiformat = value;
		}
	}

	public void AddVariationStyleScheme(VariationStyleScheme varStyleScheme)
	{
		if (variationStyleSchemes == null)
		{
			variationStyleSchemes = new List<VariationStyleScheme>();
		}
		variationStyleSchemes.Add(varStyleScheme);
	}

	public VariationStyleScheme GetVariationStyleScheme(int index)
	{
		if (variationStyleSchemes != null && index >= 0 && index < variationStyleSchemes.Count)
		{
			return variationStyleSchemes[index];
		}
		return null;
	}
}
