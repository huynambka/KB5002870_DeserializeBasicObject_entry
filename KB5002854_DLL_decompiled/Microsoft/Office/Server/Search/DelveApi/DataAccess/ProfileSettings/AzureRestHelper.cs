using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Web;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.ProfileSettings;

internal class AzureRestHelper
{
	public delegate T RetryDelegate<T>();

	public delegate void RetryDelegate();

	private const int retryCount = 3;

	private const int retryIntervalMS = 200;

	protected bool IsTableStorage { get; set; }

	public string Endpoint { get; internal set; }

	public string StorageAccount { get; internal set; }

	public string StorageKey { get; internal set; }

	public AzureRestHelper(string endpoint, string storageAccount, string storageKey)
	{
		Endpoint = endpoint;
		StorageAccount = storageAccount;
		StorageKey = storageKey;
	}

	public HttpWebRequest CreateRESTRequest(string method, string resource, string requestBody = null, SortedList<string, string> headers = null, string ifMatch = "", string md5 = "")
	{
		byte[] array = null;
		DateTime utcNow = DateTime.UtcNow;
		string requestUriString = Endpoint + resource;
		HttpWebRequest httpWebRequest = WebRequest.Create(requestUriString) as HttpWebRequest;
		httpWebRequest.Method = method;
		httpWebRequest.ContentLength = 0L;
		httpWebRequest.Headers.Add("x-ms-date", utcNow.ToString("R", CultureInfo.InvariantCulture));
		httpWebRequest.Headers.Add("x-ms-version", "2009-09-19");
		if (IsTableStorage)
		{
			httpWebRequest.ContentType = "application/atom+xml";
			httpWebRequest.Headers.Add("DataServiceVersion", "1.0;NetFx");
			httpWebRequest.Headers.Add("MaxDataServiceVersion", "1.0;NetFx");
		}
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> header in headers)
			{
				httpWebRequest.Headers.Add(header.Key, header.Value);
			}
		}
		if (!string.IsNullOrEmpty(requestBody))
		{
			httpWebRequest.Headers.Add("Accept-Charset", "UTF-8");
			array = Encoding.UTF8.GetBytes(requestBody);
			httpWebRequest.ContentLength = array.Length;
		}
		httpWebRequest.Headers.Add("Authorization", AuthorizationHeader(method, utcNow, httpWebRequest, ifMatch, md5));
		if (!string.IsNullOrEmpty(requestBody))
		{
			httpWebRequest.GetRequestStream().Write(array, 0, array.Length);
		}
		return httpWebRequest;
	}

	public string AuthorizationHeader(string method, DateTime now, HttpWebRequest request, string ifMatch = "", string md5 = "")
	{
		string s = ((!IsTableStorage) ? string.Format("{0}\n\n\n{1}\n{5}\n\n\n\n{2}\n\n\n\n{3}{4}", method, (method == "GET" || method == "HEAD") ? string.Empty : request.ContentLength.ToString(), ifMatch, GetCanonicalizedHeaders(request), GetCanonicalizedResource(request.RequestUri, StorageAccount), md5) : string.Format("{0}\n\n{1}\n{2}\n{3}", method, "application/atom+xml", now.ToString("R", CultureInfo.InvariantCulture), GetCanonicalizedResource(request.RequestUri, StorageAccount)));
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		HMACSHA256 hMACSHA = new HMACSHA256(Convert.FromBase64String(StorageKey));
		return "SharedKey " + StorageAccount + ":" + Convert.ToBase64String(hMACSHA.ComputeHash(bytes));
	}

	public string GetCanonicalizedHeaders(HttpWebRequest request)
	{
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in request.Headers.Keys)
		{
			if (key.ToLowerInvariant().StartsWith("x-ms-", StringComparison.Ordinal))
			{
				arrayList.Add(key.ToLowerInvariant());
			}
		}
		arrayList.Sort();
		foreach (string item in arrayList)
		{
			StringBuilder stringBuilder2 = new StringBuilder(item);
			string value = ":";
			foreach (string headerValue in GetHeaderValues(request.Headers, item))
			{
				string value2 = headerValue.Replace("\r\n", string.Empty);
				stringBuilder2.Append(value);
				stringBuilder2.Append(value2);
				value = ",";
			}
			stringBuilder.Append(stringBuilder2.ToString());
			stringBuilder.Append("\n");
		}
		return stringBuilder.ToString();
	}

	public ArrayList GetHeaderValues(NameValueCollection headers, string headerName)
	{
		ArrayList arrayList = new ArrayList();
		string[] values = headers.GetValues(headerName);
		if (values != null)
		{
			string[] array = values;
			foreach (string text in array)
			{
				arrayList.Add(text.TrimStart(null));
			}
		}
		return arrayList;
	}

	public string GetCanonicalizedResource(Uri address, string accountName)
	{
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder("/");
		stringBuilder2.Append(accountName);
		stringBuilder2.Append(address.AbsolutePath);
		stringBuilder.Append(stringBuilder2.ToString());
		NameValueCollection nameValueCollection = new NameValueCollection();
		if (!IsTableStorage)
		{
			NameValueCollection nameValueCollection2 = HttpUtility.ParseQueryString(address.Query);
			foreach (string key in nameValueCollection2.Keys)
			{
				ArrayList arrayList = new ArrayList(nameValueCollection2.GetValues(key));
				arrayList.Sort();
				StringBuilder stringBuilder3 = new StringBuilder();
				foreach (object item in arrayList)
				{
					if (stringBuilder3.Length > 0)
					{
						stringBuilder3.Append(",");
					}
					stringBuilder3.Append(item.ToString());
				}
				nameValueCollection.Add((key == null) ? key : key.ToLowerInvariant(), stringBuilder3.ToString());
			}
		}
		ArrayList arrayList2 = new ArrayList(nameValueCollection.AllKeys);
		arrayList2.Sort();
		foreach (string item2 in arrayList2)
		{
			StringBuilder stringBuilder4 = new StringBuilder(string.Empty);
			stringBuilder4.Append(item2);
			stringBuilder4.Append(":");
			stringBuilder4.Append(nameValueCollection[item2]);
			stringBuilder.Append("\n");
			stringBuilder.Append(stringBuilder4.ToString());
		}
		return stringBuilder.ToString();
	}

	public static T Retry<T>(RetryDelegate<T> del)
	{
		return Retry(del, 3, 200);
	}

	public static T Retry<T>(RetryDelegate<T> del, int numberOfRetries, int msPause)
	{
		int num = 0;
		while (true)
		{
			try
			{
				num++;
				return del();
			}
			catch (Exception ex)
			{
				if (num > numberOfRetries)
				{
					throw ex;
				}
				if (msPause > 0)
				{
					Thread.Sleep(msPause);
				}
			}
		}
	}

	public static bool Retry(RetryDelegate del)
	{
		return Retry(del, 3, 200);
	}

	public static bool Retry(RetryDelegate del, int numberOfRetries, int msPause)
	{
		int num = 0;
		while (true)
		{
			try
			{
				num++;
				del();
				return true;
			}
			catch (Exception ex)
			{
				if (num > numberOfRetries)
				{
					throw ex;
				}
				if (msPause > 0)
				{
					Thread.Sleep(msPause);
				}
			}
		}
	}
}
