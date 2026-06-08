using System;
using System.Collections.Generic;

namespace Microsoft.OData;

internal sealed class ODataBatchPayloadUriConverter : IODataPayloadUriConverter
{
	private readonly IODataPayloadUriConverter batchMessagePayloadUriConverter;

	private HashSet<string> contentIdCache;

	internal IODataPayloadUriConverter BatchMessagePayloadUriConverter => batchMessagePayloadUriConverter;

	internal ODataBatchPayloadUriConverter(IODataPayloadUriConverter batchMessagePayloadUriConverter)
	{
		this.batchMessagePayloadUriConverter = batchMessagePayloadUriConverter;
	}

	Uri IODataPayloadUriConverter.ConvertPayloadUri(Uri baseUri, Uri payloadUri)
	{
		ExceptionUtils.CheckArgumentNotNull(payloadUri, "payloadUri");
		if (contentIdCache != null && !payloadUri.IsAbsoluteUri)
		{
			string text = UriUtils.UriToString(payloadUri);
			if (text.Length > 0 && text[0] == '$')
			{
				int num = text.IndexOf('/', 1);
				string item = ((num <= 0) ? text.Substring(1) : text.Substring(1, num - 1));
				if (contentIdCache.Contains(item))
				{
					return payloadUri;
				}
			}
		}
		if (batchMessagePayloadUriConverter != null)
		{
			return batchMessagePayloadUriConverter.ConvertPayloadUri(baseUri, payloadUri);
		}
		return null;
	}

	internal void AddContentId(string contentId)
	{
		if (contentIdCache == null)
		{
			contentIdCache = new HashSet<string>(StringComparer.Ordinal);
		}
		contentIdCache.Add(contentId);
	}

	internal bool ContainsContentId(string contentId)
	{
		if (contentIdCache == null)
		{
			return false;
		}
		return contentIdCache.Contains(contentId);
	}

	internal void Reset()
	{
		if (contentIdCache != null)
		{
			contentIdCache.Clear();
		}
	}
}
