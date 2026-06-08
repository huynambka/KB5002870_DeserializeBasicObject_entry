using System.IO;
using System.Linq;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssKeyframeRule : CssRule, ICssKeyframeRule, ICssRule, ICssNode, IStyleFormattable
{
	public string KeyText
	{
		get
		{
			return Key.Text;
		}
		set
		{
			IKeyframeSelector keyframeSelector = base.Parser.ParseKeyframeSelector(value);
			if (keyframeSelector == null)
			{
				throw new DomException(DomError.Syntax);
			}
			Key = keyframeSelector;
		}
	}

	public IKeyframeSelector Key
	{
		get
		{
			return base.Children.OfType<IKeyframeSelector>().FirstOrDefault();
		}
		set
		{
			ReplaceSingle(Key, value);
		}
	}

	ICssStyleDeclaration ICssKeyframeRule.Style => Style;

	public CssStyleDeclaration Style => base.Children.OfType<CssStyleDeclaration>().FirstOrDefault();

	internal CssKeyframeRule(CssParser parser)
		: base(CssRuleType.Keyframe, parser)
	{
		AppendChild(new CssStyleDeclaration(this));
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		writer.Write(formatter.Style(KeyText, Style));
	}
}
