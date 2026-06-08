using System.Collections.Generic;
using AngleSharp.Attributes;

namespace AngleSharp.Dom.Css;

[DomName("CSSDocumentRule")]
public interface ICssDocumentRule : ICssConditionRule, ICssGroupingRule, ICssRule, ICssNode, IStyleFormattable, ICssRuleCreator
{
	IEnumerable<IDocumentFunction> Conditions { get; }
}
