using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class ContentCodingAgent
{
	private struct ContentCodingInfo
	{
		private string _contentCodingAsString;

		private ContentCoding _contentCodingAsEnumeratedValue;

		public string ContentCodingAsString => _contentCodingAsString;

		public ContentCoding ContentCodingAsEnumeratedValue => _contentCodingAsEnumeratedValue;

		public ContentCodingInfo(string contentCodingAsString, ContentCoding contentCodingAsEnumeratedValue)
		{
			_contentCodingAsString = contentCodingAsString;
			_contentCodingAsEnumeratedValue = contentCodingAsEnumeratedValue;
		}
	}

	private const string AcceptEncodingRequestHeaderFieldKey = "Accept-Encoding";

	private const string ContentEncodingEntityHeaderFieldName = "Content-Encoding";

	private const string IdentityContentCoding = "identity";

	private const string GZipContentCoding = "gzip";

	private const string XGZipContentCoding = "x-gzip";

	private const string WildcardContentCoding = "*";

	private static readonly ContentCodingInfo[] KnownContentCodingsInPreferredOrder = new ContentCodingInfo[3]
	{
		new ContentCodingInfo("gzip", ContentCoding.GZip),
		new ContentCodingInfo("x-gzip", ContentCoding.XGZip),
		new ContentCodingInfo("identity", ContentCoding.Identity)
	};

	private readonly string _rawFieldValue;

	private bool _parsingSucceeded;

	private bool _acceptEncodingHeaderNotSpecified;

	private Dictionary<string, float?> _contentCodingsAndQualityValues;

	private ContentCoding _preferredContentCoding;

	internal ContentCoding PreferredContentCoding => _preferredContentCoding;

	internal ContentCodingAgent(HttpRequest request)
	{
		_rawFieldValue = request.Headers["Accept-Encoding"];
		_parsingSucceeded = TryParse();
		if (_parsingSucceeded)
		{
			DeterminePreferredContentCoding();
		}
		else
		{
			_preferredContentCoding = ContentCoding.Identity;
		}
	}

	private bool TryParse()
	{
		if (string.IsNullOrEmpty(_rawFieldValue))
		{
			_acceptEncodingHeaderNotSpecified = true;
			return true;
		}
		_contentCodingsAndQualityValues = new Dictionary<string, float?>(StringComparer.Ordinal);
		string[] array = _rawFieldValue.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			if (array3.Length > 2)
			{
				return false;
			}
			string key = array3[0].Trim();
			if (array3.Length == 2)
			{
				string text2 = array3[1].Trim();
				if (!text2.StartsWith("q=", StringComparison.Ordinal) || text2.Length < 3)
				{
					return false;
				}
				float value = float.Parse(text2.Substring(2), CultureInfo.InvariantCulture);
				if (!_contentCodingsAndQualityValues.ContainsKey(key))
				{
					_contentCodingsAndQualityValues.Add(key, value);
				}
			}
			else if (!_contentCodingsAndQualityValues.ContainsKey(key))
			{
				_contentCodingsAndQualityValues.Add(key, null);
			}
		}
		return true;
	}

	private void DeterminePreferredContentCoding()
	{
		string text = null;
		float num = 0f;
		string text2 = null;
		if (_acceptEncodingHeaderNotSpecified)
		{
			_preferredContentCoding = ContentCoding.Identity;
			return;
		}
		List<string> list = new List<string>(KnownContentCodingsInPreferredOrder.Length);
		ContentCodingInfo[] knownContentCodingsInPreferredOrder = KnownContentCodingsInPreferredOrder;
		foreach (ContentCodingInfo contentCodingInfo in knownContentCodingsInPreferredOrder)
		{
			list.Add(contentCodingInfo.ContentCodingAsString);
		}
		foreach (KeyValuePair<string, float?> contentCodingsAndQualityValue in _contentCodingsAndQualityValues)
		{
			ContentCodingInfo[] knownContentCodingsInPreferredOrder2 = KnownContentCodingsInPreferredOrder;
			foreach (ContentCodingInfo contentCodingInfo2 in knownContentCodingsInPreferredOrder2)
			{
				string contentCodingAsString = contentCodingInfo2.ContentCodingAsString;
				if (!contentCodingAsString.Equals(contentCodingsAndQualityValue.Key, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}
				if (contentCodingsAndQualityValue.Value.HasValue)
				{
					float value = contentCodingsAndQualityValue.Value.Value;
					if (value == 0f)
					{
						list.Remove(contentCodingAsString);
					}
					else if (value > num)
					{
						text = contentCodingAsString;
						num = value;
					}
				}
				else if (text2 == null)
				{
					text2 = contentCodingAsString;
				}
				break;
			}
		}
		if (text == null)
		{
			float? value2;
			if (text2 != null)
			{
				text = text2;
				num = float.NaN;
			}
			else if (_contentCodingsAndQualityValues.TryGetValue("*", out value2))
			{
				if (value2.HasValue)
				{
					if (value2.Value > 0f && list.Count > 0)
					{
						text = list[0];
						num = value2.Value;
					}
				}
				else if (list.Count > 0)
				{
					text = list[0];
					num = float.NaN;
				}
			}
			else if (list.Contains("identity"))
			{
				text = "identity";
				num = float.NaN;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			_preferredContentCoding = ContentCoding.NotSupported;
		}
		else
		{
			_preferredContentCoding = TranslateToKnownContentCoding(text);
		}
	}

	private static ContentCoding TranslateToKnownContentCoding(string contentCoding)
	{
		ContentCodingInfo[] knownContentCodingsInPreferredOrder = KnownContentCodingsInPreferredOrder;
		for (int i = 0; i < knownContentCodingsInPreferredOrder.Length; i++)
		{
			ContentCodingInfo contentCodingInfo = knownContentCodingsInPreferredOrder[i];
			if (contentCoding.Equals(contentCodingInfo.ContentCodingAsString, StringComparison.OrdinalIgnoreCase))
			{
				return contentCodingInfo.ContentCodingAsEnumeratedValue;
			}
		}
		return ContentCoding.NotSupported;
	}

	internal void AddContentEncodingHeader(HttpResponse response)
	{
		string value = null;
		switch (PreferredContentCoding)
		{
		case ContentCoding.GZip:
			value = "gzip";
			break;
		case ContentCoding.XGZip:
			value = "x-gzip";
			break;
		case ContentCoding.Identity:
			return;
		case ContentCoding.NotSupported:
			throw new InvalidOperationException();
		}
		response.AppendHeader("Content-Encoding", value);
	}
}
