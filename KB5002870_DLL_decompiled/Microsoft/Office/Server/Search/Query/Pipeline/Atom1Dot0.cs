using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class Atom1Dot0 : OpenSearchReaderProducerResultParser
{
	private static readonly string RootDefaultXmlNamespaceName = "http://www.w3.org/2005/Atom";

	private static readonly XName RootName = XName.Get("feed", RootDefaultXmlNamespaceName);

	private static readonly XName ResultRootName = XName.Get("entry", RootDefaultXmlNamespaceName);

	private static readonly XName ResultTitleName = XName.Get("title", RootDefaultXmlNamespaceName);

	private static readonly XName ResultPathName = XName.Get("link", RootDefaultXmlNamespaceName);

	private static readonly XName ResultPathHrefAttributeName = "href";

	private static readonly XName ResultSummaryName = XName.Get("summary", RootDefaultXmlNamespaceName);

	private static readonly XName ResultSummaryAlternativeName = XName.Get("content", RootDefaultXmlNamespaceName);

	private static readonly XName ResultSummaryAlternativeTypeAttributeName = "type";

	private static readonly string ResultSummaryAlternativeTypeAttributeValue = "text";

	private static readonly XName ResultWriteDateName = XName.Get("updated", RootDefaultXmlNamespaceName);

	public Atom1Dot0(XElement root)
		: base(root)
	{
		base.EnumerableResults = base.Root.Descendants(ResultRootName);
	}

	public static bool IsParsable(XElement root)
	{
		if (root != null && root.GetDefaultNamespace() == RootDefaultXmlNamespaceName)
		{
			return root.Name == RootName;
		}
		return false;
	}

	protected override string ReadTitle(XElement from)
	{
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultTitleName);
	}

	protected override string ReadPath(XElement from)
	{
		XElement xElement = from.Element(ResultPathName);
		if (xElement != null)
		{
			XAttribute xAttribute = xElement.Attribute(ResultPathHrefAttributeName);
			if (xAttribute != null)
			{
				return xAttribute.Value;
			}
		}
		return null;
	}

	protected override string ReadSummary(XElement from)
	{
		string text = OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultSummaryName);
		if (text != null)
		{
			return text;
		}
		IEnumerable<XElement> enumerable = from.Elements(ResultSummaryAlternativeName);
		foreach (XElement item in enumerable)
		{
			if (item.HasAttributes)
			{
				XAttribute xAttribute = item.Attribute(ResultSummaryAlternativeTypeAttributeName);
				if (xAttribute != null && string.Equals(ResultSummaryAlternativeTypeAttributeValue, xAttribute.Value))
				{
					return item.Value;
				}
			}
		}
		return null;
	}

	protected override DateTime? ReadWriteDate(XElement from)
	{
		return OpenSearchReaderProducerResultParser.DefaultReadDateTimeValue(from, ResultWriteDateName);
	}
}
