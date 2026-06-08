using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.SharePoint.Taxonomy.Internal;

internal class SharedUrlStringCollection : ICollection<string>, IEnumerable<string>, IEnumerable
{
	private List<string> urlStringList;

	public int Count => UrlStringList.Count;

	public bool IsReadOnly => false;

	internal List<string> UrlStringList
	{
		get
		{
			if (urlStringList == null)
			{
				urlStringList = new List<string>();
			}
			return urlStringList;
		}
	}

	internal SharedUrlStringCollection()
	{
	}

	public void Add(string urlString)
	{
		string text = ValidateAndNormalize(urlString);
		if (!Contains(text))
		{
			UrlStringList.Add(text);
		}
	}

	public void Clear()
	{
		UrlStringList.Clear();
	}

	public bool Contains(string urlString)
	{
		string value = ValidateAndNormalize(urlString);
		return UrlStringList.Contains(value, StringComparer.OrdinalIgnoreCase);
	}

	public void CopyTo(string[] array, int arrayIndex)
	{
		UrlStringList.CopyTo(array, arrayIndex);
	}

	public bool Remove(string urlString)
	{
		string validUrlString = ValidateAndNormalize(urlString);
		int num = UrlStringList.FindIndex((string s) => s.Equals(validUrlString, StringComparison.OrdinalIgnoreCase));
		bool flag = num >= 0;
		if (flag)
		{
			UrlStringList.RemoveAt(num);
		}
		return flag;
	}

	public IEnumerator<string> GetEnumerator()
	{
		return UrlStringList.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return UrlStringList.GetEnumerator();
	}

	internal static string ValidateAndNormalize(string urlString)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(urlString, "urlString");
		urlString = urlString.Trim().TrimEnd('/');
		Uri uri = new Uri(urlString);
		if (!uri.Scheme.Equals("http", StringComparison.OrdinalIgnoreCase) && !uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(Resources.GetFormattedString("ErrorInvalidSiteUrl", urlString));
		}
		return uri.ToString();
	}
}
