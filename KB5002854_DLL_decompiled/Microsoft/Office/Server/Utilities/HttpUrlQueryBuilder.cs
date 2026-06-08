using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class HttpUrlQueryBuilder : IMonitoredCollectionOwner<KeyValuePair<string, string>>
{
	private readonly HttpUrlBuilder ownerUrlBuilder;

	private string queryString;

	private List<KeyValuePair<string, string>> internalPairs;

	private readonly MonitoredCollection<KeyValuePair<string, string>> pairs;

	public IList<KeyValuePair<string, string>> Pairs => pairs;

	public string AsString
	{
		get
		{
			EnsureQueryStringValid();
			return queryString;
		}
		set
		{
			AssignFrom(value);
		}
	}

	public string this[string key]
	{
		get
		{
			foreach (KeyValuePair<string, string> pair in pairs)
			{
				if (pair.Key.Equals(key, StringComparison.OrdinalIgnoreCase))
				{
					return pair.Value;
				}
			}
			return null;
		}
	}

	IList<KeyValuePair<string, string>> IMonitoredCollectionOwner<KeyValuePair<string, string>>.InternalList
	{
		get
		{
			EnsurePairsValid();
			return internalPairs;
		}
	}

	public HttpUrlQueryBuilder()
	{
		queryString = string.Empty;
		internalPairs = null;
		pairs = new MonitoredCollection<KeyValuePair<string, string>>(this);
	}

	internal HttpUrlQueryBuilder(HttpUrlBuilder ownerUrlBuilder, string queryString)
	{
		this.ownerUrlBuilder = ownerUrlBuilder;
		this.queryString = queryString;
		internalPairs = null;
		pairs = new MonitoredCollection<KeyValuePair<string, string>>(this);
	}

	public HttpUrlQueryBuilder(string queryString)
		: this()
	{
		AssignFrom(queryString);
	}

	public HttpUrlQueryBuilder(HttpUrlQueryBuilder source)
		: this()
	{
		AssignFrom(source);
	}

	public HttpUrlQueryBuilder(NameValueCollection legacyQueryObject)
		: this()
	{
		AssignFrom(legacyQueryObject);
	}

	public static HttpUrlQueryBuilder FromStringWithNull(string queryString)
	{
		if (string.IsNullOrEmpty(queryString))
		{
			return null;
		}
		return new HttpUrlQueryBuilder(queryString);
	}

	public void AssignFrom(string sourceQueryString)
	{
		if (sourceQueryString == null)
		{
			throw new ArgumentNullException("sourceQueryString");
		}
		queryString = HttpUrlEncoder.ConvertUrlPart(sourceQueryString, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.IriToLax);
		internalPairs = null;
		NotifyChanged();
	}

	public void AssignFrom(HttpUrlQueryBuilder source)
	{
		queryString = source.queryString;
		if (source.internalPairs != null)
		{
			internalPairs = new List<KeyValuePair<string, string>>(source.internalPairs);
		}
		else
		{
			internalPairs = null;
		}
		NotifyChanged();
	}

	public void AssignFrom(NameValueCollection legacyQueryObject)
	{
		int count = legacyQueryObject.Count;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			string key = legacyQueryObject.GetKey(i);
			string[] values = legacyQueryObject.GetValues(i);
			string[] array = values;
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(key))
				{
					AddPair(key, text ?? string.Empty);
				}
			}
		}
	}

	private void EnsurePairsValid()
	{
		if (internalPairs != null)
		{
			return;
		}
		if (string.IsNullOrEmpty(queryString))
		{
			internalPairs = new List<KeyValuePair<string, string>>(0);
			return;
		}
		if (!queryString.StartsWith("?", StringComparison.Ordinal))
		{
			throw new ArgumentException(StringResourceManager.GetString("HttpUrlQueryMissingQmark"));
		}
		string text = queryString.Substring(1);
		string[] array = text.Split('&');
		internalPairs = new List<KeyValuePair<string, string>>(array.Length);
		foreach (string text2 in array)
		{
			if (text2.Length != 0)
			{
				int num = text2.IndexOf('=');
				string input;
				string input2;
				if (num >= 0)
				{
					input = text2.Substring(0, num);
					input2 = text2.Substring(checked(num + 1));
				}
				else
				{
					input = text2;
					input2 = null;
				}
				string key = HttpUrlEncoder.ConvertUrlPart(input, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.LaxToNone);
				string value = HttpUrlEncoder.ConvertUrlPart(input2, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.LaxToNone);
				internalPairs.Add(new KeyValuePair<string, string>(key, value));
			}
		}
	}

	private void EnsureQueryStringValid()
	{
		if (queryString != null)
		{
			return;
		}
		if (internalPairs.Count == 0)
		{
			queryString = string.Empty;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, string> pair in Pairs)
		{
			stringBuilder.Append((stringBuilder.Length == 0) ? '?' : '&');
			string value = HttpUrlEncoder.ConvertUrlPart(pair.Key, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.NoneToLax);
			stringBuilder.Append(value);
			if (pair.Value != null)
			{
				stringBuilder.Append('=');
				string value2 = HttpUrlEncoder.ConvertUrlPart(pair.Value, HttpUrlEncoder.UrlPart.Query, HttpUrlEncoder.UrlConversion.NoneToLax);
				stringBuilder.Append(value2);
			}
		}
		queryString = stringBuilder.ToString();
	}

	private void NotifyChanged()
	{
		if (ownerUrlBuilder != null)
		{
			ownerUrlBuilder.OnQueryStringBuilderChanged();
		}
	}

	void IMonitoredCollectionOwner<KeyValuePair<string, string>>.OnMonitoredCollectionChanged(IList<KeyValuePair<string, string>> list)
	{
		queryString = null;
		NotifyChanged();
	}

	void IMonitoredCollectionOwner<KeyValuePair<string, string>>.OnMonitoredCollectionValidateItem(IList<KeyValuePair<string, string>> list, KeyValuePair<string, string> item)
	{
		if (item.Key == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item.Key.Length == 0)
		{
			throw new ArgumentException(StringResourceManager.GetString("HttpUrlQueryKeyCannotBeEmpty"), "item");
		}
		if (item.Value == null)
		{
			throw new ArgumentNullException("item");
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		return ToString(HttpUrlEncoding.Iri);
	}

	public string ToString(HttpUrlEncoding encoding)
	{
		return HttpUrlEncoder.ConvertUrlPart(conversion: encoding switch
		{
			HttpUrlEncoding.Iri => HttpUrlEncoder.UrlConversion.LaxToIri, 
			HttpUrlEncoding.Uri => HttpUrlEncoder.UrlConversion.LaxToUri, 
			HttpUrlEncoding.Lax => HttpUrlEncoder.UrlConversion.None, 
			_ => throw new NotSupportedException(StringResourceManager.GetString("HttpUrlEncodingNotSupported")), 
		}, input: AsString, part: HttpUrlEncoder.UrlPart.Query);
	}

	public void AppendFrom(HttpUrlQueryBuilder source)
	{
		foreach (KeyValuePair<string, string> pair in source.Pairs)
		{
			Pairs.Add(pair);
		}
	}

	public void AppendFrom(string sourceQueryString)
	{
		AppendFrom(new HttpUrlQueryBuilder(sourceQueryString));
	}

	public void MergeFrom(HttpUrlQueryBuilder source)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		checked
		{
			foreach (KeyValuePair<string, string> pair in source.Pairs)
			{
				if (!hashSet.Contains(pair.Key))
				{
					for (int num = Pairs.Count - 1; num >= 0; num--)
					{
						if (string.Equals(internalPairs[num].Key, pair.Key, StringComparison.OrdinalIgnoreCase))
						{
							Pairs.RemoveAt(num);
						}
					}
					hashSet.Add(pair.Key);
				}
				Pairs.Add(new KeyValuePair<string, string>(pair.Key, pair.Value));
			}
		}
	}

	public void MergeFrom(string sourceQueryString)
	{
		MergeFrom(new HttpUrlQueryBuilder(sourceQueryString));
	}

	public void AddPair(string key, string value)
	{
		Pairs.Add(new KeyValuePair<string, string>(key, value));
	}

	public string GetPairAndRemove(string key)
	{
		string text = null;
		int num = 0;
		while (num < Pairs.Count)
		{
			if (Pairs[num].Key.Equals(key, StringComparison.OrdinalIgnoreCase))
			{
				if (text == null)
				{
					text = pairs[num].Value;
				}
				pairs.RemoveAt(num);
			}
			else
			{
				num = checked(num + 1);
			}
		}
		return text;
	}
}
