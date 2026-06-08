using System.Globalization;
using System.Text;

namespace Microsoft.SharePoint.WebPartPages;

internal class HttpContentTypeHeader
{
	private string _mimeType;

	private string _encodingName;

	internal string MimeType => _mimeType;

	internal Encoding ContentEncoding
	{
		get
		{
			Encoding result = null;
			if (_encodingName != null && _encodingName.Length > 0)
			{
				try
				{
					result = Encoding.GetEncoding(_encodingName);
				}
				catch
				{
					result = null;
				}
			}
			return result;
		}
	}

	internal HttpContentTypeHeader(string contentType)
	{
		ParseContentType(contentType);
	}

	private void ParseContentType(string contentType)
	{
		HttpHeaderParser httpHeaderParser = new HttpHeaderParser(contentType);
		if (!httpHeaderParser.Next())
		{
			return;
		}
		string name = httpHeaderParser.Name;
		if (name == null || httpHeaderParser.Value != null)
		{
			return;
		}
		_mimeType = name.ToLower(CultureInfo.InvariantCulture);
		int num = 0;
		while (httpHeaderParser.Next() && num < 100)
		{
			string name2 = httpHeaderParser.Name;
			if (name2 != null && "charset" == name2.ToLower(CultureInfo.InvariantCulture))
			{
				_encodingName = httpHeaderParser.Value;
			}
			num++;
		}
	}
}
