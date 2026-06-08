namespace Microsoft.Office.Visio.Server.Model;

internal class VariationStyle
{
	private byte fillIndex;

	private byte lineIndex;

	private byte effectIndex;

	private byte fontIndex;

	internal byte FillIndex
	{
		get
		{
			return fillIndex;
		}
		set
		{
			fillIndex = value;
		}
	}

	internal byte LineIndex
	{
		get
		{
			return lineIndex;
		}
		set
		{
			lineIndex = value;
		}
	}

	internal byte EffectIndex
	{
		get
		{
			return effectIndex;
		}
		set
		{
			effectIndex = value;
		}
	}

	internal byte FontIndex
	{
		get
		{
			return fontIndex;
		}
		set
		{
			fontIndex = value;
		}
	}

	internal VariationStyle()
	{
	}
}
