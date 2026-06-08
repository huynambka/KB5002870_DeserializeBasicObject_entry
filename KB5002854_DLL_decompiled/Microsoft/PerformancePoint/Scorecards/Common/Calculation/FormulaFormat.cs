using System.Drawing;

namespace Microsoft.PerformancePoint.Scorecards.Common.Calculation;

public class FormulaFormat
{
	public Color Color { get; set; }

	public bool Underline { get; set; }

	public bool Bold { get; set; }

	public string Text { get; set; }

	public FormulaFormat(string text, Color color, bool underline, bool bold)
	{
		Text = text;
		Color = color;
		Underline = underline;
		Bold = bold;
	}
}
