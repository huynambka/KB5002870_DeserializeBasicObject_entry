using System;
using System.Collections.Generic;
using System.Net.Mime;
using System.Text;
using System.Xml;
using Cobalt.Base.IO;

namespace Cobalt;

public class XmlProtocolReaderNew : ProtocolReaderNew
{
	private const string XopIncludeElementName = "Include";

	private const string XopHrefAttributeName = "href";

	private const string XopHrefAttributeValuePrefix = "cid:";

	private const string XopNamespace = "http://www.w3.org/2004/08/xop/include";

	private readonly MultipartMimeReader _multipartMimeReader;

	private string _binaryContentId;

	private uint _binaryContentCellRequestId;

	public static XmlProtocolReaderNew Create(CobaltStream stream, ContentType contentType)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (contentType.MediaType == "multipart/related")
		{
			return new XmlProtocolReaderNew(MultipartMimeReader.Create(stream, contentType.Boundary));
		}
		throw new ArgumentException($"Unknown content type: {contentType}.");
	}

	public static XmlProtocolReaderNew CreateFromEmbeddedHeaders(CobaltStream stream)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		return new XmlProtocolReaderNew(MultipartMimeReader.CreateFromEmbeddedHeaders(stream));
	}

	public static bool IsRequestBatchSupported(RequestBatch requestBatch)
	{
		return requestBatch.RequestCount == 1;
	}

	private XmlProtocolReaderNew(MultipartMimeReader reader)
	{
		_multipartMimeReader = reader;
	}

	public override void ReadRequestBatchOutput(RequestBatch requestBatch, RequestIdTracker requestIdTracker, bool createRequestsIfNecessary = false)
	{
		if (requestBatch == null)
		{
			throw new ArgumentNullException("requestBatch");
		}
		if (requestIdTracker == null)
		{
			throw new ArgumentNullException("requestIdTracker");
		}
		if (!IsRequestBatchSupported(requestBatch))
		{
			throw new NotSupportedException("This RequestBatch is not supported yet by XmlProtocolReaderNew.");
		}
		if (!_multipartMimeReader.NextPart())
		{
			throw new ErrorExceptionTag(36844549u, ErrorValue.InvalidSerialization, "Incomplete RequestBatch output.");
		}
		_multipartMimeReader.ReadPartHeaders();
		using (CobaltStream input = _multipartMimeReader.OpenPartBody())
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			XmlReaderSettings settings = xmlReaderSettings;
			XmlReader xmlReader = XmlReader.Create(input, settings);
			FssHttpProtocol.DeserializeRoundtripOutput(requestBatch, requestIdTracker, xmlReader, ReadBinaryContent, createRequestsIfNecessary);
		}
		if (_binaryContentId == null)
		{
			return;
		}
		if (!_multipartMimeReader.NextPart())
		{
			throw new ErrorExceptionTag(36844550u, ErrorValue.InvalidSerialization, "No binary content in RequestBatch output.");
		}
		Dictionary<string, string> dictionary = _multipartMimeReader.ReadPartHeaders();
		if (!dictionary.TryGetValue("content-id", out var value))
		{
			throw new ErrorExceptionTag(36844551u, ErrorValue.InvalidSerialization, "No Content-ID found for expected binary MIME part.");
		}
		if (value != _binaryContentId)
		{
			throw new NotSupportedException("Found unexpected MIME part.");
		}
		using CobaltStream stream = _multipartMimeReader.OpenPartBody();
		BinaryProtocolReaderNew binaryProtocolReaderNew = BinaryProtocolReaderNew.Create(stream, _binaryContentCellRequestId);
		binaryProtocolReaderNew.ReadRequestBatchOutput(requestBatch, requestIdTracker, createRequestsIfNecessary);
	}

	private Error ReadBinaryContent(RequestBatch requestBatch, RequestIdTracker requestIdTracker, uint cellRequestId, XmlReader xmlReader, bool createRequestsIfNecessary)
	{
		Error result = null;
		if (!xmlReader.ReadToDescendant("Include", "http://www.w3.org/2004/08/xop/include"))
		{
			result = new Error(ErrorValue.InvalidSerialization, "Could not find XOP Include element.");
		}
		if (xmlReader.MoveToAttribute("href"))
		{
			if (!xmlReader.Value.StartsWith("cid:"))
			{
				result = new Error(ErrorValue.InvalidSerialization, "Invalid XOP Include HREF.");
			}
			StringBuilder stringBuilder = new StringBuilder(checked(xmlReader.Value.Length - "cid:".Length + 2));
			stringBuilder.Append("<");
			stringBuilder.Append(xmlReader.Value.Substring("cid:".Length));
			stringBuilder.Append(">");
			_binaryContentId = stringBuilder.ToString();
		}
		else
		{
			result = new Error(ErrorValue.InvalidSerialization, "Could not find XOP Include HREF attribute.");
		}
		_binaryContentCellRequestId = cellRequestId;
		return result;
	}
}
