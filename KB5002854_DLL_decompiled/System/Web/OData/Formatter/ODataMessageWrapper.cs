using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using Microsoft.OData;

namespace System.Web.OData.Formatter;

internal class ODataMessageWrapper : IODataRequestMessage, IODataResponseMessage, IODataPayloadUriConverter, IContainerProvider
{
	private Stream _stream;

	private Dictionary<string, string> _headers;

	private IDictionary<string, string> _contentIdMapping;

	private static readonly Regex ContentIdReferencePattern = new Regex("\\$\\d", RegexOptions.Compiled);

	public IEnumerable<KeyValuePair<string, string>> Headers => _headers;

	public string Method
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public Uri Url
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public int StatusCode
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public IServiceProvider Container { get; set; }

	public ODataMessageWrapper()
		: this(null, null)
	{
	}

	public ODataMessageWrapper(Stream stream)
		: this(stream, null)
	{
	}

	public ODataMessageWrapper(Stream stream, HttpHeaders headers)
		: this(stream, headers, null)
	{
	}

	public ODataMessageWrapper(Stream stream, HttpHeaders headers, IDictionary<string, string> contentIdMapping)
	{
		_stream = stream;
		if (headers != null)
		{
			_headers = headers.ToDictionary((KeyValuePair<string, IEnumerable<string>> kvp) => kvp.Key, (KeyValuePair<string, IEnumerable<string>> kvp) => string.Join(";", kvp.Value));
		}
		else
		{
			_headers = new Dictionary<string, string>();
		}
		_contentIdMapping = contentIdMapping ?? new Dictionary<string, string>();
	}

	public string GetHeader(string headerName)
	{
		if (_headers.TryGetValue(headerName, out var value))
		{
			return value;
		}
		return null;
	}

	public Stream GetStream()
	{
		return _stream;
	}

	public void SetHeader(string headerName, string headerValue)
	{
		_headers[headerName] = headerValue;
	}

	public Uri ConvertPayloadUri(Uri baseUri, Uri payloadUri)
	{
		if (payloadUri == null)
		{
			throw new ArgumentNullException("payloadUri");
		}
		string originalString = payloadUri.OriginalString;
		if (ContentIdReferencePattern.IsMatch(originalString))
		{
			string uriString = ContentIdHelpers.ResolveContentId(originalString, _contentIdMapping);
			return new Uri(uriString, UriKind.RelativeOrAbsolute);
		}
		return null;
	}
}
