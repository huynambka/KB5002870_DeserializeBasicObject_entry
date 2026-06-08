using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.FileServices;

internal class ManualSkipToken
{
	public int Index { get; set; }

	public int? Top { get; set; }

	public ManualSkipToken(int index, int? top = null)
	{
		Index = index;
		Top = top;
	}

	private ManualSkipToken()
	{
	}

	public static ManualSkipToken FromQuery(RESTfulQuery query)
	{
		if (query == null)
		{
			throw new ArgumentNullException("query");
		}
		ManualSkipToken manualSkipToken = null;
		manualSkipToken = ((query.QueryableExpression != null && query.QueryableExpression.SkipToken != null) ? FromEncodedString(query.QueryableExpression.SkipToken) : new ManualSkipToken(0));
		int value = query.Top ?? 200;
		manualSkipToken.Top = value;
		return manualSkipToken;
	}

	public static ManualSkipToken FromEncodedString(string encodedToken)
	{
		string text = SPHttpUtility.Base64UrlDecode(encodedToken);
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			ManualSkipToken manualSkipToken = new ManualSkipToken();
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				string[] array3 = text2.Split('=');
				try
				{
					string text3;
					if ((text3 = array3[0]) != null && text3 == "index")
					{
						manualSkipToken.Index = int.Parse(array3[1]);
					}
				}
				catch (FormatException)
				{
					throw new InvalidDataException("The provided skip token is malformed or invalid.");
				}
			}
			return manualSkipToken;
		}
		return null;
	}

	public RESTfulQueryResult<T> ApplyToList<T>(IEnumerable<T> enumerable, int? indexOverride = null, int? topOverride = null) where T : class
	{
		int num = topOverride ?? Top ?? 200;
		List<T> list = enumerable.ToList();
		List<T> list2 = list.Skip(indexOverride ?? Index).Take(num).ToList();
		RESTfulQueryResult<T> rESTfulQueryResult = new RESTfulQueryResult<T>(list2);
		if (list2.Count == num && Index + num < list.Count)
		{
			Index += num;
			rESTfulQueryResult.NextPageSkipToken = ToEncodedString();
		}
		return rESTfulQueryResult;
	}

	public override string ToString()
	{
		return $"index={Index}";
	}

	public string ToEncodedString()
	{
		return SPHttpUtility.Base64UrlEncode(ToString());
	}
}
