using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal abstract class XmlElementParser
{
	private readonly Dictionary<string, XmlElementParser> childParsers;

	internal string ElementName { get; private set; }

	protected XmlElementParser(string elementName, Dictionary<string, XmlElementParser> children)
	{
		ElementName = elementName;
		childParsers = children;
	}

	public void AddChildParser(XmlElementParser child)
	{
		childParsers[child.ElementName] = child;
	}

	internal static XmlElementParser<TResult> Create<TResult>(string elementName, Func<XmlElementInfo, XmlElementValueCollection, TResult> parserFunc, IEnumerable<XmlElementParser> childParsers, IEnumerable<XmlElementParser> descendantParsers)
	{
		Dictionary<string, XmlElementParser> children = null;
		if (childParsers != null)
		{
			children = childParsers.ToDictionary((XmlElementParser p) => p.ElementName);
		}
		return new XmlElementParser<TResult>(elementName, children, parserFunc);
	}

	internal abstract XmlElementValue Parse(XmlElementInfo element, IList<XmlElementValue> children);

	internal bool TryGetChildElementParser(string elementName, out XmlElementParser elementParser)
	{
		elementParser = null;
		if (childParsers != null)
		{
			return childParsers.TryGetValue(elementName, out elementParser);
		}
		return false;
	}
}
internal class XmlElementParser<TResult> : XmlElementParser
{
	private readonly Func<XmlElementInfo, XmlElementValueCollection, TResult> parserFunc;

	internal XmlElementParser(string elementName, Dictionary<string, XmlElementParser> children, Func<XmlElementInfo, XmlElementValueCollection, TResult> parser)
		: base(elementName, children)
	{
		parserFunc = parser;
	}

	internal override XmlElementValue Parse(XmlElementInfo element, IList<XmlElementValue> children)
	{
		TResult newValue = parserFunc(element, XmlElementValueCollection.FromList(children));
		return new XmlElementValue<TResult>(element.Name, element.Location, newValue);
	}
}
