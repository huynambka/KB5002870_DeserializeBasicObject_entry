using System.ComponentModel;
using System.Net.Http.Headers;

namespace System.Net.Http.Formatting;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class MediaTypeFormatterExtensions
{
	public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, MediaTypeHeaderValue mediaType)
	{
		if (formatter == null)
		{
			throw new ArgumentNullException("formatter");
		}
		UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
		formatter.MediaTypeMappings.Add((MediaTypeMapping)(object)item);
	}

	public static void AddUriPathExtensionMapping(this MediaTypeFormatter formatter, string uriPathExtension, string mediaType)
	{
		if (formatter == null)
		{
			throw new ArgumentNullException("formatter");
		}
		UriPathExtensionMapping item = new UriPathExtensionMapping(uriPathExtension, mediaType);
		formatter.MediaTypeMappings.Add((MediaTypeMapping)(object)item);
	}
}
