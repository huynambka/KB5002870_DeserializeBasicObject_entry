using System.Collections.Generic;
using System.IO;
using System.Linq;
using AngleSharp.Extensions;
using AngleSharp.Parser.Css;

namespace AngleSharp.Dom.Css;

internal sealed class CssDocumentRule : CssGroupingRule, ICssDocumentRule, ICssConditionRule, ICssGroupingRule, ICssRule, ICssNode, IStyleFormattable, ICssRuleCreator
{
	public string ConditionText
	{
		get
		{
			IEnumerable<string> values = Conditions.Select((IDocumentFunction m) => m.ToCss());
			return string.Join(", ", values);
		}
		set
		{
			List<DocumentFunction> obj = base.Parser.ParseDocumentRules(value) ?? throw new DomException(DomError.Syntax);
			Clear();
			foreach (DocumentFunction item in obj)
			{
				AppendChild(item);
			}
		}
	}

	public IEnumerable<IDocumentFunction> Conditions => base.Children.OfType<IDocumentFunction>();

	internal CssDocumentRule(CssParser parser)
		: base(CssRuleType.Document, parser)
	{
	}

	internal bool IsValid(Url url)
	{
		return Conditions.Any((IDocumentFunction m) => m.Matches(url));
	}

	public override void ToCss(TextWriter writer, IStyleFormatter formatter)
	{
		string rules = formatter.Block(base.Rules);
		writer.Write(formatter.Rule("@document", ConditionText, rules));
	}
}
