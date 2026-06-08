using System;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class Rss1 : OpenSearchReaderProducerResultParser
{
	private static readonly string RootDefaultXmlNamespaceName = "http://purl.org/rss/1.0/";

	private static readonly string RootRdfXmlNamespaceName = "http://www.w3.org/1999/02/22-rdf-syntax-ns#";

	private static readonly XName RootName = XName.Get("RDF", RootRdfXmlNamespaceName);

	private static readonly XName ResultRootName = XName.Get("item", RootDefaultXmlNamespaceName);

	private static readonly XName ResultTitleName = XName.Get("title", RootDefaultXmlNamespaceName);

	private static readonly XName ResultPathName = XName.Get("link", RootDefaultXmlNamespaceName);

	private static readonly XName ResultSummaryName = XName.Get("description", RootDefaultXmlNamespaceName);

	public Rss1(XElement root)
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
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultPathName);
	}

	protected override string ReadSummary(XElement from)
	{
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultSummaryName);
	}

	protected override DateTime? ReadWriteDate(XElement from)
	{
		return null;
	}
}
