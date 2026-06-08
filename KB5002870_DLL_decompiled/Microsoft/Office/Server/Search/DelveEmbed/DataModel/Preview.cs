using System;

namespace Microsoft.Office.Server.Search.DelveEmbed.DataModel;

internal sealed class Preview
{
	public Uri Url { get; set; }

	public string ImageInBase64 { get; set; }

	public string ContentType { get; set; }

	public Preview()
	{
		Url = null;
		ImageInBase64 = string.Empty;
		ContentType = string.Empty;
	}
}
