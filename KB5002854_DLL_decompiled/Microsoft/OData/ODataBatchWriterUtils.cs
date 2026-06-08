using System;
using System.Globalization;
using System.IO;

namespace Microsoft.OData;

internal static class ODataBatchWriterUtils
{
	internal static string CreateBatchBoundary(bool isResponse)
	{
		string format = (isResponse ? "batchresponse_{0}" : "batch_{0}");
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { Guid.NewGuid().ToString() });
	}

	internal static string CreateChangeSetBoundary(bool isResponse)
	{
		string format = (isResponse ? "changesetresponse_{0}" : "changeset_{0}");
		return string.Format(CultureInfo.InvariantCulture, format, new object[1] { Guid.NewGuid().ToString() });
	}

	internal static string CreateMultipartMixedContentType(string boundary)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}; {1}={2}", new object[3] { "multipart/mixed", "boundary", boundary });
	}

	internal static void WriteStartBoundary(TextWriter writer, string boundary, bool firstBoundary)
	{
		if (!firstBoundary)
		{
			writer.WriteLine();
		}
		writer.WriteLine("--{0}", new object[1] { boundary });
	}

	internal static void WriteEndBoundary(TextWriter writer, string boundary, bool missingStartBoundary)
	{
		if (!missingStartBoundary)
		{
			writer.WriteLine();
		}
		writer.Write("--{0}--", new object[1] { boundary });
	}

	internal static void WriteRequestPreamble(TextWriter writer, string httpMethod, Uri uri, Uri baseUri, bool inChangeSetBound, string contentId, BatchPayloadUriOption payloadUriOption)
	{
		WriteHeaders(writer, inChangeSetBound, contentId);
		writer.WriteLine();
		WriteRequestUri(writer, httpMethod, uri, baseUri, payloadUriOption);
	}

	internal static void WriteResponsePreamble(TextWriter writer, bool inChangeSetBound, string contentId)
	{
		WriteHeaders(writer, inChangeSetBound, contentId);
		writer.WriteLine();
	}

	internal static void WriteChangeSetPreamble(TextWriter writer, string changeSetBoundary)
	{
		string text = CreateMultipartMixedContentType(changeSetBoundary);
		writer.WriteLine("{0}: {1}", new object[2] { "Content-Type", text });
		writer.WriteLine();
	}

	private static void WriteHeaders(TextWriter writer, bool inChangeSetBound, string contentId)
	{
		writer.WriteLine("{0}: {1}", new object[2] { "Content-Type", "application/http" });
		writer.WriteLine("{0}: {1}", new object[2] { "Content-Transfer-Encoding", "binary" });
		if (inChangeSetBound && contentId != null)
		{
			writer.WriteLine("{0}: {1}", new object[2] { "Content-ID", contentId });
		}
	}

	private static void WriteRequestUri(TextWriter writer, string httpMethod, Uri uri, Uri baseUri, BatchPayloadUriOption payloadUriOption)
	{
		if (uri.IsAbsoluteUri)
		{
			string absoluteUri = uri.AbsoluteUri;
			switch (payloadUriOption)
			{
			case BatchPayloadUriOption.AbsoluteUri:
				writer.WriteLine("{0} {1} {2}", new object[3]
				{
					httpMethod,
					UriUtils.UriToString(uri),
					"HTTP/1.1"
				});
				break;
			case BatchPayloadUriOption.AbsoluteUriUsingHostHeader:
			{
				string text3 = absoluteUri.Substring(absoluteUri.IndexOf('/', absoluteUri.IndexOf("//", StringComparison.Ordinal) + 2));
				writer.WriteLine("{0} {1} {2}", new object[3] { httpMethod, text3, "HTTP/1.1" });
				writer.WriteLine("Host: {0}:{1}", new object[2] { uri.Host, uri.Port });
				break;
			}
			case BatchPayloadUriOption.RelativeUri:
			{
				string text = UriUtils.UriToString(baseUri);
				string text2 = absoluteUri.Substring(text.Length);
				writer.WriteLine("{0} {1} {2}", new object[3] { httpMethod, text2, "HTTP/1.1" });
				break;
			}
			}
		}
		else
		{
			writer.WriteLine("{0} {1} {2}", new object[3]
			{
				httpMethod,
				UriUtils.UriToString(uri),
				"HTTP/1.1"
			});
		}
	}
}
