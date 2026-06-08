using System;
using System.Collections.Specialized;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Search.Query.Gateway;

internal class AAMUtil
{
	public delegate Uri AlternateUriLookupDelegate(Uri uriPath, SPUrlZone zone);

	internal static StringCollection ParseAAMString(string alternateAccessMapProperties)
	{
		StringCollection stringCollection = null;
		if (!string.IsNullOrEmpty(alternateAccessMapProperties))
		{
			stringCollection = new StringCollection();
			string[] array = alternateAccessMapProperties.Split(',');
			foreach (string text in array)
			{
				stringCollection.Add(text.Trim());
			}
		}
		return stringCollection;
	}

	internal static bool InAlternateAccessMapProperties(string property, StringCollection alternateAccessMapProperties)
	{
		if (string.IsNullOrEmpty(property) || alternateAccessMapProperties == null)
		{
			return false;
		}
		StringEnumerator enumerator = alternateAccessMapProperties.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				if (current.ToUpperInvariant().Equals(property.ToUpperInvariant()))
				{
					return true;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return false;
	}

	internal static bool IsQueryWithAAMRestrictions(string query, StringCollection aam)
	{
		bool result = false;
		if (aam == null || aam.Count == 0 || string.IsNullOrEmpty(query))
		{
			return result;
		}
		string text = query.ToUpperInvariant();
		StringEnumerator enumerator = aam.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				string text2 = current + ":";
				if (text.Contains(text2.ToUpperInvariant()))
				{
					result = true;
					break;
				}
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		return result;
	}

	internal static string UpdateQueryAAMPropertyRestrictions(string originalQuery, StringCollection aamProps)
	{
		return UpdateQueryAAMPropertyRestrictions(originalQuery, aamProps, LookupAlternateUri);
	}

	internal static string UpdateQueryAAMPropertyRestrictions(string originalQuery, StringCollection aamProps, AlternateUriLookupDelegate AlternateUriLookupFunction)
	{
		string text = originalQuery;
		if (aamProps != null && originalQuery != null)
		{
			StringEnumerator enumerator = aamProps.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					text = ReplaceURLPropertyRestriction(text, current, AlternateUriLookupFunction);
				}
			}
			finally
			{
				if (enumerator is IDisposable disposable)
				{
					disposable.Dispose();
				}
			}
		}
		return text;
	}

	internal static string ReplaceURLPropertyRestriction(string originalQuery, string property, AlternateUriLookupDelegate AlternateUriLookupFunction)
	{
		string text = originalQuery;
		Regex regex = new Regex(property + ":(\\S+)", RegexOptions.IgnoreCase);
		MatchCollection matchCollection = regex.Matches(originalQuery);
		int num = 0;
		foreach (Match item in matchCollection)
		{
			for (int i = 0; i < item.Groups.Count; i++)
			{
				if (i != 1)
				{
					continue;
				}
				string text2 = item.Groups[i].Value;
				if (!string.IsNullOrEmpty(text2))
				{
					if (text2.StartsWith("\"") && text2.EndsWith("\""))
					{
						text2 = text2.Replace("\"", "");
					}
					int num2 = text.IndexOf(text2);
					if (num2 >= 0)
					{
						string alternateMappedValue = GetAlternateMappedValue(text2, (SPUrlZone)0, AlternateUriLookupFunction);
						string oldValue = originalQuery.Substring(num2, text2.Length);
						text = text.Replace(oldValue, alternateMappedValue);
					}
				}
			}
			num++;
		}
		return text;
	}

	internal static StringCollection UpdateRefinementAAMPropertyRestrictions(StringCollection refinementTokens, StringCollection aamProps)
	{
		return UpdateRefinementAAMPropertyRestrictions(refinementTokens, aamProps, LookupAlternateUri);
	}

	internal static StringCollection UpdateRefinementAAMPropertyRestrictions(StringCollection refinementTokens, StringCollection aamProps, AlternateUriLookupDelegate alternateUriLookupFunction)
	{
		if (refinementTokens == null)
		{
			return null;
		}
		StringCollection stringCollection = new StringCollection();
		StringEnumerator enumerator = refinementTokens.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				RefinementUtil.GetRefinementTokenData(current, out var label, out var property, out var value);
				if (InAlternateAccessMapProperties(property, aamProps))
				{
					string label2 = ((alternateUriLookupFunction == null) ? GetAlternateMappedValue(label, (SPUrlZone)0) : GetAlternateMappedValue(label, (SPUrlZone)0, alternateUriLookupFunction));
					string value2 = ((alternateUriLookupFunction == null) ? GetAlternateMappedValue(value, (SPUrlZone)0) : GetAlternateMappedValue(label, (SPUrlZone)0, alternateUriLookupFunction));
					stringCollection.Add(RefinementUtil.GetRefinementToken(label2, property, value2));
					ULS.SendTraceTag(1718903858u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "AAMUtil::UpdateRefinementAAMPropertyRestrictions: Refinement name/value '{0}'/'{1}' has mapped name/value '{2}'/'{3}'", "<PII name>", "<PII value>", "<PII mappedName>", "<PII mappedValue>");
				}
				else
				{
					stringCollection.Add(current);
				}
			}
			return stringCollection;
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
	}

	internal static Uri LookupAlternateUri(Uri uriPath, SPUrlZone zone)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		SPAlternateUrl val = SPAlternateUrl.Lookup(uriPath);
		SPAlternateUrl val2 = null;
		if (val != null)
		{
			val2 = val.Collection.GetResponseUrl(zone);
		}
		Uri result = null;
		if (val2 != null)
		{
			result = val2.Uri;
		}
		return result;
	}

	internal static string GetAlternateMappedValue(string strValue, SPUrlZone zone)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return GetAlternateMappedValue(strValue, zone, LookupAlternateUri);
	}

	internal static string GetAlternateMappedValue(string strValue, SPUrlZone zone, AlternateUriLookupDelegate AlternateUriLookupFunction)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		DateTime now = DateTime.Now;
		if (string.IsNullOrEmpty(strValue))
		{
			return strValue;
		}
		int length = strValue.Length;
		bool flag = length > 0 && strValue[strValue.Length - 1] != '/';
		string uriString = strValue;
		int num = strValue.IndexOf('?');
		if (num > 0)
		{
			uriString = strValue.Substring(0, num);
		}
		if (Uri.TryCreate(uriString, UriKind.Absolute, out var result))
		{
			Uri uri = AlternateUriLookupFunction(result, zone);
			if (uri != null)
			{
				UriBuilder uriBuilder = new UriBuilder(result);
				uriBuilder.Scheme = uri.Scheme;
				uriBuilder.Host = uri.Host;
				uriBuilder.Port = uri.Port;
				strValue = UpdateUriPathAndQuery(uriBuilder.Uri, strValue);
			}
		}
		if (flag && strValue.Length > 0 && strValue[strValue.Length - 1] == '/')
		{
			strValue = strValue.Substring(0, strValue.Length - 1);
		}
		DateTime now2 = DateTime.Now;
		TimeSpan timeSpan = now2 - now;
		ULS.SendTraceTag(1717922358u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "AAMUtil::GetAlternateMappedValue took {0} ms", timeSpan.TotalMilliseconds);
		return strValue;
	}

	internal static string UpdateUriPathAndQuery(Uri uri, string newPathAndQuery)
	{
		string components = uri.GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
		string text = uri.ToString();
		string result = text;
		if (!string.IsNullOrEmpty(components) && Uri.TryCreate(newPathAndQuery, UriKind.Absolute, out var result2))
		{
			string components2 = result2.GetComponents(UriComponents.PathAndQuery, UriFormat.Unescaped);
			if (!string.IsNullOrEmpty(components2))
			{
				string text2 = result2.ToString();
				int num = text2.LastIndexOf(components2);
				int num2 = text.LastIndexOf(components);
				if (num2 <= 0 || num <= 0)
				{
					ULS.SendTraceTag(1717922359u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "AAMUtil::UpdateUriPathAndQuery--Unable to combine original url {0} and target url {0} {1}", "<PII originalUrl>", "<PII targetUrl>");
				}
				else
				{
					string text3 = text.Substring(0, num2);
					string text4 = newPathAndQuery.Substring(num);
					result = text3 + text4;
				}
			}
		}
		return result;
	}
}
