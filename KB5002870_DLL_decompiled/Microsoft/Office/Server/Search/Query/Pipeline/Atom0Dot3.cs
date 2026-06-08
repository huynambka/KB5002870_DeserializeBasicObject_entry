using System;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class Atom0Dot3 : OpenSearchReaderProducerResultParser
{
	private static readonly string RootDefaultXmlNamespaceName = "http://purl.org/atom/ns#";

	private static readonly XName RootName = XName.Get("feed", RootDefaultXmlNamespaceName);

	private static readonly XName VersionName = "version";

	private static readonly string VersionValue = "0.3";

	private static readonly XName ResultRootName = XName.Get("entry", RootDefaultXmlNamespaceName);

	private static readonly XName ResultTitleName = XName.Get("title", RootDefaultXmlNamespaceName);

	private static readonly XName ResultPathName = XName.Get("link", RootDefaultXmlNamespaceName);

	private static readonly XName ResultPathHrefAttributeName = "href";

	private static readonly XName ResultSummaryName = XName.Get("summary", RootDefaultXmlNamespaceName);

	private static readonly XName ResultWriteDateName = XName.Get("modified", RootDefaultXmlNamespaceName);

	private static readonly XName ResultWriteDateAlternativeName = XName.Get("issued", RootDefaultXmlNamespaceName);

	public Atom0Dot3(XElement root)
		: base(root)
	{
		base.EnumerableResults = base.Root.Descendants(ResultRootName);
	}

	public static bool IsParsable(XElement root)
	{
		if (root != null && root.GetDefaultNamespace() == RootDefaultXmlNamespaceName && root.Name == RootName)
		{
			XAttribute xAttribute = root.Attribute(VersionName);
			if (xAttribute != null && string.Equals(VersionValue, xAttribute.Value))
			{
				return true;
			}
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
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultSummaryName);
	}

	protected override DateTime? ReadWriteDate(XElement from)
	{
		DateTime? result = OpenSearchReaderProducerResultParser.DefaultReadDateTimeValue(from, ResultWriteDateName);
		if (!result.HasValue)
		{
			result = OpenSearchReaderProducerResultParser.DefaultReadDateTimeValue(from, ResultWriteDateAlternativeName);
		}
		return result;
	}
}
