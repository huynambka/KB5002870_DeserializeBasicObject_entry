using System.IO;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssUnknownRule : CssRule
{
	private readonly string _name;

	public string Name => _name;

	public CssUnknownRule(string name, CssParser parser)
		: base(CssRuleType.Unknown, parser)
	{
		_name = name;
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		TextView sourceCode = base.SourceCode;
		if (sourceCode != null)
		{
			writer.Write(sourceCode.Text);
		}
	}
}
