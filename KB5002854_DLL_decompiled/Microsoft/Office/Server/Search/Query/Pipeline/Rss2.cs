using System;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal sealed class Rss2 : OpenSearchReaderProducerResultParser
{
	private static readonly XName RootName = "rss";

	private static readonly XName VersionName = "version";

	private static readonly string VersionValue = "2.0";

	private static readonly XName ResultRootName = "item";

	private static readonly XName ResultTitleName = "title";

	private static readonly XName ResultPathName = "link";

	private static readonly XName ResultSummaryName = "description";

	private static readonly XName ResultWriteDateName = "pubDate";

	private static readonly XName ResultSharePointSummaryName = XName.Get("hithighlightedsummary", "http://schemas.microsoft.com/SharePoint/Search/RSS");

	public Rss2(XElement root)
		: base(root)
	{
		base.EnumerableResults = base.Root.Descendants(ResultRootName);
	}

	public static bool IsParsable(XElement root)
	{
		if (root != null && root.Name == RootName)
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
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultPathName);
	}

	protected override string ReadSummary(XElement from)
	{
		return OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultSharePointSummaryName) ?? OpenSearchReaderProducerResultParser.DefaultReadStringValue(from, ResultSummaryName);
	}

	protected override DateTime? ReadWriteDate(XElement from)
	{
		return OpenSearchReaderProducerResultParser.DefaultReadDateTimeValue(from, ResultWriteDateName);
	}
}
