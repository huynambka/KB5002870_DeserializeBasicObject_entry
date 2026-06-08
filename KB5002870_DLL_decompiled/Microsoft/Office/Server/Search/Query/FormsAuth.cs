using System;
using System.IO;
using System.Net;
using System.Text;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Query;

internal class FormsAuth : CookieAuth
{
	public override string AuthenticationType => "FormsAuth";

	public new static string Name => "FormsAuth";

	protected override CookieCollection login(string challenge, HttpWebRequest orequest, ICredentials icredentials)
	{
		if (icredentials is FormsCredentials)
		{
			FormsCredentials formsCredentials = (FormsCredentials)icredentials;
			CookieCollection cookies = formsCredentials.Cookies;
			Uri formsPage = formsCredentials.FormsPage;
			string method = formsCredentials.Method;
			string text = string.Empty;
			int num = 0;
			foreach (string key in formsCredentials.Pairs.Keys)
			{
				if (num++ != 0)
				{
					text += "&";
				}
				object obj = text;
				text = string.Concat(obj, key, '=', SPHttpUtility.UrlKeyValueEncode(formsCredentials.Pairs[key]));
			}
			foreach (string key2 in formsCredentials.SecurePairs.Keys)
			{
				if (num++ != 0)
				{
					text += "&";
				}
				object obj2 = text;
				text = string.Concat(obj2, key2, '=', SPHttpUtility.UrlKeyValueEncode(SearchAdminUtils.SecureStringToString(formsCredentials.SecurePairs[key2])));
			}
			HttpWebRequest httpWebRequest;
			if (string.Compare(method, "POST", StringComparison.OrdinalIgnoreCase) == 0)
			{
				httpWebRequest = (HttpWebRequest)WebRequest.Create(formsPage);
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/x-www-form-urlencoded";
				UTF8Encoding uTF8Encoding = new UTF8Encoding();
				byte[] bytes = uTF8Encoding.GetBytes(text);
				Stream requestStream = httpWebRequest.GetRequestStream();
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Close();
			}
			else
			{
				string text2 = formsPage.ToString();
				bool flag = text2.Contains("?");
				httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(text2 + (flag ? "&" : "?") + text));
				httpWebRequest.Method = "GET";
			}
			httpWebRequest.CookieContainer = orequest.CookieContainer;
			if (httpWebRequest.CookieContainer == null)
			{
				httpWebRequest.CookieContainer = new CookieContainer();
			}
			HttpWebResponse httpWebResponse = null;
			try
			{
				httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			}
			catch (WebException ex)
			{
				if (httpWebResponse == null)
				{
					return httpWebRequest.CookieContainer.GetCookies(formsPage);
				}
				throw ex;
			}
			return httpWebRequest.CookieContainer.GetCookies(formsPage);
		}
		return null;
	}
}
