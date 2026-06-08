using System;
using System.Collections.Generic;

namespace Microsoft.OData.UriParser;

public class UriPathParser
{
	private readonly int maxSegments;

	public UriPathParser(ODataUriParserSettings settings)
	{
		maxSegments = settings.PathLimit;
	}

	public virtual ICollection<string> ParsePathIntoSegments(Uri fullUri, Uri serviceBaseUri)
	{
		if (serviceBaseUri == null)
		{
			serviceBaseUri = UriUtils.CreateMockAbsoluteUri();
			fullUri = UriUtils.CreateMockAbsoluteUri(fullUri);
		}
		if (!UriUtils.UriInvariantInsensitiveIsBaseOf(serviceBaseUri, fullUri))
		{
			throw new ODataException(Strings.UriQueryPathParser_RequestUriDoesNotHaveTheCorrectBaseUri(fullUri, serviceBaseUri));
		}
		try
		{
			Uri uri = fullUri;
			int num = 0;
			num = serviceBaseUri.AbsolutePath.Split('/').Length - 1;
			string[] array = uri.AbsolutePath.Split('/');
			List<string> list = new List<string>();
			for (int i = num; i < array.Length; i++)
			{
				string text = array[i];
				if (text.Length != 0 && text != "/")
				{
					if (text[text.Length - 1] == '/')
					{
						text = text.Substring(0, text.Length - 1);
					}
					if (list.Count == maxSegments)
					{
						throw new ODataException(Strings.UriQueryPathParser_TooManySegments);
					}
					list.Add(Uri.UnescapeDataString(text));
				}
			}
			return list.ToArray();
		}
		catch (FormatException innerException)
		{
			throw new ODataException(Strings.UriQueryPathParser_SyntaxError, innerException);
		}
	}
}
