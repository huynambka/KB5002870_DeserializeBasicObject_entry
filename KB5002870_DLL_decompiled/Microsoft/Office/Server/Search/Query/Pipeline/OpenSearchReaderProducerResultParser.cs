using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace Microsoft.Office.Server.Search.Query.Pipeline;

internal abstract class OpenSearchReaderProducerResultParser
{
	private XElement singleResult;

	private string title;

	private string path;

	private string summary;

	private DateTime? writeDate = null;

	private string singleResultRawXml;

	private static readonly string DEFAULT_TITLE = string.Empty;

	private static readonly string DEFAULT_PATH = string.Empty;

	private static readonly string DEFAULT_SUMMARY = string.Empty;

	private static readonly DateTime DEFAULT_WRITE_DATE = DateTime.MinValue;

	protected XElement Root { get; private set; }

	public IEnumerable<XElement> EnumerableResults { get; protected set; }

	private XElement SingleResult
	{
		get
		{
			return singleResult;
		}
		set
		{
			singleResult = value;
			title = null;
			path = null;
			summary = null;
			writeDate = null;
			singleResultRawXml = null;
		}
	}

	public string Title
	{
		get
		{
			if (title == null)
			{
				title = ValueOrDefault(ReadTitle(SingleResult), DEFAULT_TITLE);
			}
			return title;
		}
	}

	public string Path
	{
		get
		{
			if (path == null)
			{
				path = ValueOrDefault(ReadPath(SingleResult), DEFAULT_PATH);
			}
			return path;
		}
	}

	public string Summary
	{
		get
		{
			if (summary == null)
			{
				summary = ValueOrDefault(ReadSummary(SingleResult), DEFAULT_SUMMARY);
			}
			return summary;
		}
	}

	public DateTime WriteDate
	{
		get
		{
			if (!writeDate.HasValue)
			{
				writeDate = ValueOrDefault(ReadWriteDate(SingleResult), DEFAULT_WRITE_DATE);
			}
			return writeDate.Value;
		}
	}

	public string SingleResultRawXml
	{
		get
		{
			if (singleResultRawXml == null)
			{
				singleResultRawXml = SingleResult.ToString();
			}
			return singleResultRawXml;
		}
	}

	protected abstract string ReadTitle(XElement from);

	protected abstract string ReadPath(XElement from);

	protected abstract string ReadSummary(XElement from);

	protected abstract DateTime? ReadWriteDate(XElement from);

	protected OpenSearchReaderProducerResultParser(XElement root)
	{
		Root = root;
	}

	public static OpenSearchReaderProducerResultParser GetParser(XDocument document)
	{
		if (document == null)
		{
			throw new ArgumentNullException("document");
		}
		return GetParser(document.Root);
	}

	public static OpenSearchReaderProducerResultParser GetParser(XElement root)
	{
		if (root == null)
		{
			throw new ArgumentNullException("root");
		}
		if (Rss2.IsParsable(root))
		{
			return new Rss2(root);
		}
		if (Atom1Dot0.IsParsable(root))
		{
			return new Atom1Dot0(root);
		}
		if (Atom0Dot3.IsParsable(root))
		{
			return new Atom0Dot3(root);
		}
		if (Rss1.IsParsable(root))
		{
			return new Rss1(root);
		}
		throw new FormatException($"Unsupported format for root: [{root}]");
	}

	public virtual void PopulateForNewSingleResult(XElement element)
	{
		SingleResult = element;
	}

	protected static string DefaultReadStringValue(XElement from, XName name)
	{
		return from.Element(name)?.Value;
	}

	protected static DateTime? DefaultReadDateTimeValue(XElement from, XName name)
	{
		string s = DefaultReadStringValue(from, name);
		if (DateTime.TryParse(s, out var result))
		{
			return result;
		}
		return null;
	}

	private static T ValueOrDefault<T>(T value, T defaultValue)
	{
		if (value == null)
		{
			return defaultValue;
		}
		return value;
	}
}
